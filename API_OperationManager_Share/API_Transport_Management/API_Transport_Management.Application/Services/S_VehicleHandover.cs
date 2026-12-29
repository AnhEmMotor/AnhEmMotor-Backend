using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_VehicleHandover
    {
        Task<ResponseData<MRes_VehicleHandover>> Create(MReq_VehicleHandover request);
        Task<ResponseData<MRes_VehicleHandover>> Update(MReq_VehicleHandover request);
        Task<ResponseData<MRes_VehicleHandover>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_VehicleHandover>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_VehicleHandover>>> GetListByFullParam(MReq_VehicleHandover_FullParam request);
    }

    public class S_VehicleHandover : IS_VehicleHandover
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_VehicleHandover(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<VehicleHandover> Scoped()
        {
            return _context.VehicleHandovers
                .Where(x => x.Status != -1
                    && x.HandoverUnit.SupplierId == x.ReceivedUnit.SupplierId
                    && (_currentUser.AccountType == EN_Account_Type.ADM
                        || x.HandoverUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo phiếu chờ nhận cho xe trống; xe bị chặn phân công/cập nhật đến khi hoàn tất hoặc hủy.</summary>
        public async Task<ResponseData<MRes_VehicleHandover>> Create(MReq_VehicleHandover request)
        {
            var res = new ResponseData<MRes_VehicleHandover>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                // 1. FE chọn đơn vị/tài xế; BE chỉ giữ phạm vi Supplier.

                var unitIds = new[] { request.HandoverUnitId, request.ReceivedUnitId }.Distinct().ToList();
                var allowedUnitCount = await _context.BusinessUnits.AsNoTracking()
                    .CountAsync(x => unitIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status != -1);
                if (allowedUnitCount != unitIds.Count)
                {
                    res.error.code = 400;
                    res.error.message = "Đơn vị giao và nhận phải thuộc cùng Supplier.";
                    return res;
                }

                var driverIds = new[] { request.HandoverDriverId, request.ReceivedDriverId }.Distinct().ToList();
                var allowedDriverCount = await _context.Accounts.AsNoTracking()
                    .CountAsync(x => driverIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status != -1);
                if (allowedDriverCount != driverIds.Count)
                {
                    res.error.code = 403;
                    res.error.message = "Tài xế giao/nhận không thuộc phạm vi Supplier được phép.";
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 2. Kiểm tra xe trống và chưa có phiếu bàn giao chờ nhận.
                    var vehicleState = await _context.TransportVehicles.AsNoTracking()
                        .Where(x => x.Id == request.TransportVehicleId && x.Status != -1
                            && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)
                        .Select(x => new
                        {
                            x.BusinessUnitId,
                            HasPending = x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending),
                            HasTrip = x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && t.Trip.Status != (short)EN_Trip_Status.Completed
                                && t.Trip.Status != (short)EN_Trip_Status.Cancelled && t.Trip.Status != -1),
                            HasBorrowing = x.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null)
                        })
                        .FirstOrDefaultAsync();
                    if (vehicleState == null)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (vehicleState.BusinessUnitId != request.HandoverUnitId)
                    {
                        res.error.code = 400;
                        res.error.message = "Đơn vị giao không còn là đơn vị đang quản lý xe.";
                        return res;
                    }
                    if (vehicleState.HasPending || vehicleState.HasTrip || vehicleState.HasBorrowing)
                    {
                        res.error.code = 400;
                        res.error.message = "Xe còn phân công Trip, đang được mượn hoặc đã có phiếu bàn giao chờ nhận.";
                        return res;
                    }

                    var data = new VehicleHandover
                    {
                        TransportVehicleId = request.TransportVehicleId,
                        HandoverUnitId = request.HandoverUnitId,
                        ReceivedUnitId = request.ReceivedUnitId,
                        HandoverDriverId = request.HandoverDriverId,
                        ReceivedDriverId = request.ReceivedDriverId,
                        Reason = request.Reason?.Trim(),
                        Remark = request.Remark?.Trim(),
                        ImageUrl = request.ImageUrl?.Trim(),
                        Status = (short)EN_VehicleHandover_Status.Pending,
                        CreatedAt = DateTime.Now,
                        CreatedBy = _currentUser.AccountId
                    };
                    _context.VehicleHandovers.Add(data);
                    await _context.SaveChangesAsync();

                    // 3. Lấy response trước commit để lỗi cũng rollback phiếu chờ.

                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id && x.HandoverUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_VehicleHandover>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Sửa phiếu còn chờ; nếu đổi xe thì kiểm lại xe mới và giải phóng xe cũ sau commit.</summary>
        public async Task<ResponseData<MRes_VehicleHandover>> Update(MReq_VehicleHandover request)
        {
            var res = new ResponseData<MRes_VehicleHandover>();
            try
            {
                if (request == null || request.Id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var unitIds = new[] { request.HandoverUnitId, request.ReceivedUnitId }.Distinct().ToList();
                var allowedUnitCount = await _context.BusinessUnits.AsNoTracking()
                    .CountAsync(x => unitIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status != -1);
                if (allowedUnitCount != unitIds.Count)
                {
                    res.error.code = 400;
                    res.error.message = "Đơn vị giao và nhận phải thuộc cùng Supplier.";
                    return res;
                }

                var driverIds = new[] { request.HandoverDriverId, request.ReceivedDriverId }.Distinct().ToList();
                var allowedDriverCount = await _context.Accounts.AsNoTracking()
                    .CountAsync(x => driverIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status != -1);
                if (allowedDriverCount != driverIds.Count)
                {
                    res.error.code = 403;
                    res.error.message = "Tài xế giao/nhận không thuộc phạm vi Supplier được phép.";
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var data = await Scoped()
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.HandoverUnit.SupplierId == request.SupplierId);
                    if (data == null)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (data.Status != (short)EN_VehicleHandover_Status.Pending)
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ được cập nhật phiếu bàn giao đang chờ nhận.";
                        return res;
                    }

                    var vehicleState = await _context.TransportVehicles.AsNoTracking()
                        .Where(x => x.Id == request.TransportVehicleId && x.Status != -1
                            && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)
                        .Select(x => new
                        {
                            x.BusinessUnitId,
                            HasPending = x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending && h.Id != data.Id),
                            HasTrip = x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && t.Trip.Status != (short)EN_Trip_Status.Completed
                                && t.Trip.Status != (short)EN_Trip_Status.Cancelled && t.Trip.Status != -1),
                            HasBorrowing = x.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null)
                        })
                        .FirstOrDefaultAsync();
                    if (vehicleState == null)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (vehicleState.BusinessUnitId != request.HandoverUnitId)
                    {
                        res.error.code = 400;
                        res.error.message = "Đơn vị giao không còn là đơn vị đang quản lý xe.";
                        return res;
                    }
                    if (vehicleState.HasPending || vehicleState.HasTrip || vehicleState.HasBorrowing)
                    {
                        res.error.code = 400;
                        res.error.message = "Xe còn phân công Trip, đang được mượn hoặc đã có phiếu bàn giao chờ nhận.";
                        return res;
                    }

                    data.TransportVehicleId = request.TransportVehicleId;
                    data.HandoverUnitId = request.HandoverUnitId;
                    data.ReceivedUnitId = request.ReceivedUnitId;
                    data.HandoverDriverId = request.HandoverDriverId;
                    data.ReceivedDriverId = request.ReceivedDriverId;
                    data.Reason = request.Reason?.Trim();
                    data.Remark = request.Remark?.Trim();
                    data.ImageUrl = request.ImageUrl?.Trim();
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();

                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id && x.HandoverUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_VehicleHandover>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Hoàn tất đổi đơn vị/tài xế cùng transaction; hủy chỉ giải phóng xe, không đổi thông tin xe.</summary>
        public async Task<ResponseData<MRes_VehicleHandover>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_VehicleHandover>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (status != (short)EN_VehicleHandover_Status.Completed
                    && status != (short)EN_VehicleHandover_Status.Cancelled)
                {
                    res.error.code = 400;
                    res.error.message = "Phiếu chỉ được chuyển từ chờ nhận sang hoàn tất hoặc đã hủy.";
                    return res;
                }
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var data = await Scoped()
                        .FirstOrDefaultAsync(x => x.Id == id && x.HandoverUnit.SupplierId == supplierId);
                    if (data == null)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (data.Status != (short)EN_VehicleHandover_Status.Pending)
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ được xử lý phiếu bàn giao đang chờ nhận.";
                        return res;
                    }

                    var now = DateTime.Now;
                    if (status == (short)EN_VehicleHandover_Status.Completed)
                    {
                        var validReceiver = await _context.VehicleHandovers.AsNoTracking()
                            .AnyAsync(x => x.Id == data.Id
                                && x.ReceivedUnit.SupplierId == supplierId && x.ReceivedUnit.Status != -1
                                && x.ReceivedDriver.SupplierId == supplierId && x.ReceivedDriver.Status != -1);
                        if (!validReceiver)
                        {
                            res.error.code = 400;
                            res.error.message = "Đơn vị hoặc tài xế nhận đã bị xóa hoặc không còn thuộc Supplier; sửa phiếu hoặc hủy trước khi tiếp tục.";
                            return res;
                        }

                        var vehicle = await _context.TransportVehicles
                            .FirstOrDefaultAsync(x => x.Id == data.TransportVehicleId && x.Status != -1
                                && x.BusinessUnit.SupplierId == supplierId);
                        if (vehicle == null)
                        {
                            res.error.code = 400;
                            res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                            return res;
                        }
                        var isBusy = await _context.TransportVehicles.AsNoTracking()
                            .Where(x => x.Id == vehicle.Id)
                            .AnyAsync(x => x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                    && t.Trip.Status != (short)EN_Trip_Status.Completed
                                    && t.Trip.Status != (short)EN_Trip_Status.Cancelled && t.Trip.Status != -1)
                                || x.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null)
                                || x.VehicleHandovers.Any(h => h.Id != data.Id && h.Status == (short)EN_VehicleHandover_Status.Pending));
                        if (vehicle.BusinessUnitId != data.HandoverUnitId || isBusy)
                        {
                            res.error.code = 400;
                            res.error.message = "Xe đã đổi đơn vị, còn phân công Trip, đang mượn hoặc có phiếu bàn giao khác.";
                            return res;
                        }

                        // Chỉ chuyển tài xế mặc định; giữ nguyên tài xế thực tế trên các Trip đã phân công.
                        await _context.TransportVehicles
                            .Where(x => x.Id != vehicle.Id && x.DriverId == data.ReceivedDriverId
                                && x.BusinessUnit.SupplierId == supplierId)
                            .ExecuteUpdateAsync(x => x.SetProperty(v => v.DriverId, (int?)null)
                                .SetProperty(v => v.UpdatedAt, now)
                                .SetProperty(v => v.UpdatedBy, (int?)_currentUser.AccountId));

                        vehicle.BusinessUnitId = data.ReceivedUnitId;
                        vehicle.DriverId = data.ReceivedDriverId;
                        vehicle.UpdatedAt = now;
                        vehicle.UpdatedBy = _currentUser.AccountId;
                    }

                    data.Status = status;
                    data.UpdatedAt = now;
                    data.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();

                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == id && x.HandoverUnit.SupplierId == supplierId)
                        .ProjectTo<MRes_VehicleHandover>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Đọc lịch sử phiếu trong Supplier, không phụ thuộc đơn vị hiện tại của xe.</summary>
        public async Task<ResponseData<MRes_VehicleHandover>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_VehicleHandover>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                res.data = await Scoped().AsNoTracking()
                    .Where(x => x.Id == id && x.HandoverUnit.SupplierId == supplierId)
                    .ProjectTo<MRes_VehicleHandover>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (res.data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Lọc theo đơn vị giao hoặc nhận, ngày tạo và trạng thái; trả toàn bộ kết quả.</summary>
        public async Task<ResponseData<List<MRes_VehicleHandover>>> GetListByFullParam(MReq_VehicleHandover_FullParam request)
        {
            var res = new ResponseData<List<MRes_VehicleHandover>>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var unitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? []
                    : JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                if (unitIds.Count == 0)
                {
                    res.data = [];
                    res.result = 1;
                    return res;
                }
                var query = Scoped().AsNoTracking()
                    .Where(x => x.HandoverUnit.SupplierId == request.SupplierId
                        && (unitIds.Contains(x.HandoverUnitId) || unitIds.Contains(x.ReceivedUnitId)));
                if (request.TransportVehicleId is > 0)
                    query = query.Where(x => x.TransportVehicleId == request.TransportVehicleId.Value);
                if (request.HandoverDriverId is > 0)
                    query = query.Where(x => x.HandoverDriverId == request.HandoverDriverId.Value);
                if (request.ReceivedDriverId is > 0)
                    query = query.Where(x => x.ReceivedDriverId == request.ReceivedDriverId.Value);
                if (request.FromDate.HasValue)
                {
                    var fromDate = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.CreatedAt >= fromDate);
                }
                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var toDateExclusive = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.CreatedAt < toDateExclusive);
                }
                if (request.Id is > 0)
                    query = query.Where(x => x.Id == request.Id.Value);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus.Split(',').Select(short.Parse).Distinct().ToList();
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    foreach (var text in request.SearchText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Distinct())
                    {
                        query = query.Where(x => x.Reason.Contains(text) || x.Remark.Contains(text)
                            || x.TransportVehicle.Code.Contains(text) || x.TransportVehicle.LicensePlate.Contains(text)
                            || x.HandoverUnit.Name.Contains(text) || x.ReceivedUnit.Name.Contains(text)
                            || x.HandoverDriver.LastName.Contains(text) || x.HandoverDriver.FirstName.Contains(text)
                            || x.HandoverDriver.Phone.Contains(text) || x.ReceivedDriver.LastName.Contains(text)
                            || x.ReceivedDriver.FirstName.Contains(text) || x.ReceivedDriver.Phone.Contains(text));
                    }
                }
                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_VehicleHandover>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }
    }
}

