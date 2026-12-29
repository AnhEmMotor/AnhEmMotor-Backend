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
    public interface IS_VehicleBorrowing
    {
        Task<ResponseData<MRes_VehicleBorrowing>> Create(MReq_VehicleBorrowing request);
        Task<ResponseData<MRes_VehicleBorrowing>> Update(MReq_VehicleBorrowing request);
        Task<ResponseData<MRes_VehicleBorrowing>> UpdateExpectedAt(MReq_VehicleBorrowing_ExpectedAt request);
        Task<ResponseData<MRes_VehicleBorrowing>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_VehicleBorrowing>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_VehicleBorrowing>>> GetListByFullParam(MReq_VehicleBorrowing_FullParam request);
    }

    public class S_VehicleBorrowing : IS_VehicleBorrowing
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_VehicleBorrowing(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<VehicleBorrowing> Scoped()
        {
            return _context.VehicleBorrowings.Where(x => x.Status != -1
                && x.Lender.SupplierId == x.Borrower.SupplierId
                && (_currentUser.AccountType == EN_Account_Type.ADM || x.Lender.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo phiếu chờ duyệt, kiểm một phiếu mở mỗi xe và lịch mượn không chồng phân công.</summary>
        public async Task<ResponseData<MRes_VehicleBorrowing>> Create(MReq_VehicleBorrowing request)
        {
            var res = new ResponseData<MRes_VehicleBorrowing>();
            try
            {
                if (request == null || request.ExpectedAt <= request.BorrowedAt || request.BorrowerId == request.LenderId)
                {
                    res.error.code = 400;
                    res.error.message = "Đơn vị mượn/cho mượn phải khác nhau và hạn trả phải sau thời điểm bắt đầu mượn.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                var unitIds = new[] { request.BorrowerId, request.LenderId };
                if (await _context.BusinessUnits.AsNoTracking().CountAsync(x => unitIds.Contains(x.Id)
                    && x.SupplierId == request.SupplierId && x.Status != -1) != 2)
                {
                    res.error.code = 403;
                    res.error.message = "Đơn vị mượn/cho mượn không thuộc phạm vi Supplier được phép.";
                    return res;
                }
                var vehicle = await _context.TransportVehicles.AsNoTracking()
                    .Where(x => x.Id == request.TransportVehicleId && x.Status != -1
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)
                    .Select(x => new
                    {
                        x.BusinessUnitId,
                        HasOpenLoan = x.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                            || b.Status == (short)EN_VehicleBorrowing_Status.Approved),
                        HasHandover = x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending),
                        HasConflict = x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                            && t.Trip.Status != (short)EN_Trip_Status.Cancelled && t.Trip.Status != -1
                            && ((t.StartedAt.HasValue && !t.EndedAt.HasValue)
                                || (t.Trip.Status != (short)EN_Trip_Status.Completed
                                    && t.Trip.FromDate < request.ExpectedAt && t.Trip.ToDate > request.BorrowedAt)))
                    }).FirstOrDefaultAsync();
                if (vehicle == null || vehicle.BusinessUnitId != request.LenderId)
                {
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy xe thuộc đơn vị cho mượn trong Supplier.";
                    return res;
                }
                if (vehicle.HasOpenLoan || vehicle.HasHandover || vehicle.HasConflict)
                {
                    res.error.code = 400;
                    res.error.message = "Xe đã có phiếu mượn chưa kết thúc, chờ bàn giao hoặc có phân công xung đột khoảng mượn.";
                    return res;
                }

                var data = new VehicleBorrowing
                {
                    TransportVehicleId = request.TransportVehicleId,
                    BorrowerId = request.BorrowerId,
                    LenderId = request.LenderId,
                    BorrowedAt = request.BorrowedAt,
                    ExpectedAt = request.ExpectedAt,
                    Reason = request.Reason?.Trim(),
                    Status = (short)EN_VehicleBorrowing_Status.PendingApproval,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.VehicleBorrowings.Add(data);
                    await _context.SaveChangesAsync();
                    var response = await GetById(data.Id, request.SupplierId);
                    if (response.result != 1)
                    {
                        await transaction.RollbackAsync();
                        return response;
                    }
                    await transaction.CommitAsync();
                    res.data = response.data;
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
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Sửa toàn bộ nội dung khi chờ duyệt; phiếu đã duyệt chỉ được gia hạn hoặc trả.</summary>
        public async Task<ResponseData<MRes_VehicleBorrowing>> Update(MReq_VehicleBorrowing request)
        {
            var res = new ResponseData<MRes_VehicleBorrowing>();
            try
            {
                if (request == null || request.Id <= 0 || request.ExpectedAt <= request.BorrowedAt
                    || request.BorrowerId == request.LenderId)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id && x.Lender.SupplierId == request.SupplierId);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                if (data.Status != (short)EN_VehicleBorrowing_Status.PendingApproval)
                {
                    res.error.code = 400;
                    res.error.message = "Chỉ được sửa nội dung phiếu mượn đang chờ duyệt.";
                    return res;
                }
                var unitIds = new[] { request.BorrowerId, request.LenderId };
                if (await _context.BusinessUnits.AsNoTracking().CountAsync(x => unitIds.Contains(x.Id)
                    && x.SupplierId == request.SupplierId && x.Status != -1) != 2)
                {
                    res.error.code = 403;
                    res.error.message = "Đơn vị mượn/cho mượn không thuộc phạm vi Supplier được phép.";
                    return res;
                }
                var vehicle = await _context.TransportVehicles.AsNoTracking()
                    .Where(x => x.Id == request.TransportVehicleId && x.Status != -1
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)
                    .Select(x => new
                    {
                        x.BusinessUnitId,
                        HasOpenLoan = x.VehicleBorrowings.Any(b => b.Id != data.Id
                            && (b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval || b.Status == (short)EN_VehicleBorrowing_Status.Approved)),
                        HasHandover = x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending),
                        HasConflict = x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                            && t.Trip.Status != (short)EN_Trip_Status.Cancelled && t.Trip.Status != -1
                            && ((t.StartedAt.HasValue && !t.EndedAt.HasValue)
                                || (t.Trip.Status != (short)EN_Trip_Status.Completed
                                    && t.Trip.FromDate < request.ExpectedAt && t.Trip.ToDate > request.BorrowedAt)))
                    }).FirstOrDefaultAsync();
                if (vehicle == null || vehicle.BusinessUnitId != request.LenderId)
                {
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy xe thuộc đơn vị cho mượn trong Supplier.";
                    return res;
                }
                if (vehicle.HasOpenLoan || vehicle.HasHandover || vehicle.HasConflict)
                {
                    res.error.code = 400;
                    res.error.message = "Xe đã có phiếu mượn khác, chờ bàn giao hoặc có phân công xung đột khoảng mượn.";
                    return res;
                }
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    data.TransportVehicleId = request.TransportVehicleId;
                    data.BorrowerId = request.BorrowerId;
                    data.LenderId = request.LenderId;
                    data.BorrowedAt = request.BorrowedAt;
                    data.ExpectedAt = request.ExpectedAt;
                    data.Reason = request.Reason?.Trim();
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();
                    var response = await GetById(data.Id, request.SupplierId);
                    if (response.result != 1)
                    {
                        await transaction.RollbackAsync();
                        return response;
                    }
                    await transaction.CommitAsync();
                    res.data = response.data;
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
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Tăng ExpectedAt của phiếu đã duyệt; kiểm lịch đặt trước trong phần thời gian gia hạn.</summary>
        public async Task<ResponseData<MRes_VehicleBorrowing>> UpdateExpectedAt(MReq_VehicleBorrowing_ExpectedAt request)
        {
            var res = new ResponseData<MRes_VehicleBorrowing>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id && x.Lender.SupplierId == request.SupplierId);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                if (data.Status != (short)EN_VehicleBorrowing_Status.Approved || data.ReturnedAt.HasValue
                    || request.ExpectedAt <= data.ExpectedAt)
                {
                    res.error.code = 400;
                    res.error.message = "Chỉ được tăng hạn trả của phiếu đã duyệt và chưa trả xe.";
                    return res;
                }
                var hasConflict = await _context.TransportVehicleTrips.AsNoTracking()
                    .AnyAsync(x => x.TransportVehicleId == data.TransportVehicleId
                        && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                        && x.Trip.Status != (short)EN_Trip_Status.Completed
                        && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1
                        && x.Trip.FromDate < request.ExpectedAt && x.Trip.ToDate > data.ExpectedAt);
                if (hasConflict)
                {
                    res.error.code = 400;
                    res.error.message = "Xe có phân công chồng khoảng thời gian gia hạn.";
                    return res;
                }
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    data.ExpectedAt = request.ExpectedAt;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();
                    var response = await GetById(data.Id, request.SupplierId);
                    if (response.result != 1)
                    {
                        await transaction.RollbackAsync();
                        return response;
                    }
                    await transaction.CommitAsync();
                    res.data = response.data;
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
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Chờ duyệt sang duyệt/hủy; đã duyệt sang đã trả khi xe không còn phân công chưa hoàn tất.</summary>
        public async Task<ResponseData<MRes_VehicleBorrowing>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_VehicleBorrowing>();
            try
            {
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == id && x.Lender.SupplierId == supplierId);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                var canApprove = data.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                    && status == (short)EN_VehicleBorrowing_Status.Approved;
                var canCancel = data.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                    && status == (short)EN_VehicleBorrowing_Status.Cancelled;
                var canReturn = data.Status == (short)EN_VehicleBorrowing_Status.Approved && !data.ReturnedAt.HasValue
                    && status == (short)EN_VehicleBorrowing_Status.Returned;
                if (!canApprove && !canCancel && !canReturn)
                {
                    res.error.code = 400;
                    res.error.message = "Phiếu chỉ được chờ duyệt sang duyệt/hủy, hoặc đã duyệt sang đã trả.";
                    return res;
                }
                if (canApprove)
                {
                    if (!await _context.BusinessUnits.AsNoTracking()
                        .AnyAsync(x => x.Id == data.BorrowerId && x.SupplierId == supplierId && x.Status != -1))
                    {
                        res.error.code = 400;
                        res.error.message = "Đơn vị mượn đã bị xóa hoặc không còn thuộc Supplier; sửa phiếu hoặc hủy trước khi tiếp tục.";
                        return res;
                    }

                    var vehicle = await _context.TransportVehicles.AsNoTracking()
                        .Where(x => x.Id == data.TransportVehicleId && x.Status != -1
                            && x.BusinessUnit.SupplierId == supplierId && x.BusinessUnit.Status != -1)
                        .Select(x => new
                        {
                            x.BusinessUnitId,
                            HasOpenLoan = x.VehicleBorrowings.Any(b => b.Id != data.Id
                                && (b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval || b.Status == (short)EN_VehicleBorrowing_Status.Approved)),
                            HasHandover = x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending),
                            HasConflict = x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && t.Trip.Status != (short)EN_Trip_Status.Cancelled && t.Trip.Status != -1
                                && ((t.StartedAt.HasValue && !t.EndedAt.HasValue)
                                    || (t.Trip.Status != (short)EN_Trip_Status.Completed
                                        && t.Trip.FromDate < data.ExpectedAt && t.Trip.ToDate > data.BorrowedAt)))
                        }).FirstOrDefaultAsync();
                    if (vehicle == null || vehicle.BusinessUnitId != data.LenderId)
                    {
                        res.error.code = 400;
                        res.error.message = "Xe không còn thuộc đơn vị cho mượn trong Supplier.";
                        return res;
                    }
                    if (vehicle.HasOpenLoan || vehicle.HasHandover || vehicle.HasConflict)
                    {
                        res.error.code = 400;
                        res.error.message = "Không thể duyệt: xe có phiếu mượn khác, chờ bàn giao hoặc lịch phân công xung đột.";
                        return res;
                    }
                }
                var now = DateTime.Now;
                if (canReturn)
                {
                    if (now < data.BorrowedAt)
                    {
                        res.error.code = 400;
                        res.error.message = "Thời điểm trả thực tế không được trước thời điểm bắt đầu mượn.";
                        return res;
                    }
                    var hasAssignment = await _context.TransportVehicleTrips.AsNoTracking()
                        .AnyAsync(x => x.TransportVehicleId == data.TransportVehicleId
                            && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                            && x.Trip.Status != (short)EN_Trip_Status.Completed
                            && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1);
                    if (hasAssignment)
                    {
                        res.error.code = 400;
                        res.error.message = "Xe còn chuyến chưa hoàn thành hoặc chuyến sắp chạy. Vui lòng hoàn thành chuyến, hủy chuyến hoặc đổi xe trước khi trả.";
                        return res;
                    }
                }
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    data.Status = status;
                    data.UpdatedAt = now;
                    data.UpdatedBy = _currentUser.AccountId;
                    if (canReturn)
                        data.ReturnedAt = now;
                    await _context.SaveChangesAsync();
                    var response = await GetById(data.Id, supplierId);
                    if (response.result != 1)
                    {
                        await transaction.RollbackAsync();
                        return response;
                    }
                    await transaction.CommitAsync();
                    res.data = response.data;
                    res.result = 1;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    res.error.message = "Cập nhật trạng thái phiếu thất bại, vui lòng kiểm tra số liệu trước khi thao tác.";
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Đọc phiếu, kể cả sau khi trả/hủy; scope dựa trên hai đơn vị lưu trong phiếu.</summary>
        public async Task<ResponseData<MRes_VehicleBorrowing>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_VehicleBorrowing>();
            try
            {
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id && x.Lender.SupplierId == supplierId)
                    .ProjectTo<MRes_VehicleBorrowing>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Lấy toàn bộ phiếu của đơn vị mượn/cho mượn FE chọn, lọc ngày theo BorrowedAt.</summary>
        public async Task<ResponseData<List<MRes_VehicleBorrowing>>> GetListByFullParam(MReq_VehicleBorrowing_FullParam request)
        {
            var res = new ResponseData<List<MRes_VehicleBorrowing>>();
            try
            {
                if (request == null || (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate))
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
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
                var query = Scoped().AsNoTracking().Where(x => x.Lender.SupplierId == request.SupplierId
                    && (unitIds.Contains(x.LenderId) || unitIds.Contains(x.BorrowerId)));
                if (request.FromDate.HasValue)
                {
                    var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.BorrowedAt >= from);
                }
                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var to = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.BorrowedAt < to);
                }
                if (request.Id is > 0) query = query.Where(x => x.Id == request.Id.Value);
                if (request.TransportVehicleId is > 0) query = query.Where(x => x.TransportVehicleId == request.TransportVehicleId.Value);
                if (request.BorrowerId is > 0 && request.LenderId is > 0)
                    query = query.Where(x => x.BorrowerId == request.BorrowerId.Value || x.LenderId == request.LenderId.Value);
                else if (request.BorrowerId is > 0)
                    query = query.Where(x => x.BorrowerId == request.BorrowerId.Value);
                else if (request.LenderId is > 0)
                    query = query.Where(x => x.LenderId == request.LenderId.Value);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus.Split(',').Select(short.Parse).Distinct().ToList();
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    foreach (var text in request.SearchText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Distinct())
                    {
                        query = query.Where(x => x.Reason.Contains(text) || x.TransportVehicle.Code.Contains(text)
                            || x.TransportVehicle.LicensePlate.Contains(text)
                            || x.Borrower.Name.Contains(text) || x.Lender.Name.Contains(text));
                    }
                }
                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_VehicleBorrowing>(_mapper.ConfigurationProvider).ToListAsync();
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }
    }
}
