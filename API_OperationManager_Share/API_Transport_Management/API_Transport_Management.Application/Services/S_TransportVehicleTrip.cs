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
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportVehicleTrip
    {
        Task<ResponseData<MRes_Trip>> Start(MReq_TransportVehicleTrip_Start request);
        Task<ResponseData<MRes_Trip>> Complete(MReq_TransportVehicleTrip_Complete request);
    }

    public class S_TransportVehicleTrip : IS_TransportVehicleTrip
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_TransportVehicleTrip(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<TransportVehicleTrip> Scoped()
        {
            return _context.TransportVehicleTrips
                .Where(x => x.Status == (short)EN_TransportVehicleTrip_Status.Active
                    && x.Trip.BusinessUnit.Status != -1
                    && (_currentUser.AccountType == EN_Account_Type.ADM
                        || x.Trip.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Ghi ODO đầu và bắt đầu thủ công; xe đầu tiên chuyển Trip/Request sang đang thực hiện.</summary>
        public async Task<ResponseData<MRes_Trip>> Start(MReq_TransportVehicleTrip_Start request)
        {
            var res = new ResponseData<MRes_Trip>();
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

                var tripId = await Scoped().AsNoTracking()
                    .Where(x => x.Id == request.Id && x.Trip.BusinessUnit.SupplierId == request.SupplierId)
                    .Select(x => (int?)x.TripId).FirstOrDefaultAsync();
                if (!tripId.HasValue)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Cập nhật chính Trip trước khi đọc trạng thái, tuần tự hóa các thao tác cùng chuyến.
                    var tripExists = await _context.Trips
                        .Where(x => x.Id == tripId.Value && x.BusinessUnit.SupplierId == request.SupplierId
                            && x.BusinessUnit.Status != -1
                            && (x.Status == (short)EN_Trip_Status.Created || x.Status == (short)EN_Trip_Status.InTransit
                                || x.Status == (short)EN_Trip_Status.Incident || x.Status == (short)EN_Trip_Status.Completed))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, x => x.Status));
                    var data = await Scoped().Include(x => x.Trip)
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.Trip.BusinessUnit.SupplierId == request.SupplierId);
                    if (tripExists == 0 || data == null)
                    {
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy phân công còn hiệu lực hoặc Trip không cho phép bắt đầu.";
                        return res;
                    }

                    if (await _context.TransportIncidentReports.AsNoTracking().AnyAsync(x => x.TransportVehicleTripId == data.Id
                        && x.Status == (short)EN_TransportIncidentReport_Status.Created))
                    {
                        res.error.code = 400;
                        res.error.message = "Phân công xe đang tạm dừng do sự cố chưa xử lý.";
                        return res;
                    }

                    if (!data.StartedAt.HasValue)
                    {
                        if (data.EndedAt.HasValue || data.Trip.Status == (short)EN_Trip_Status.Completed)
                        {
                            res.error.code = 400;
                            res.error.message = "Không thể bắt đầu xe đã kết thúc hoặc Trip đã hoàn thành.";
                            return res;
                        }

                        var odometer = await _context.TransportVehicles.AsNoTracking()
                            .Where(x => x.Id == data.TransportVehicleId)
                            .Select(x => x.Odometer ?? 0).FirstOrDefaultAsync();
                        if (!request.StartOdo.HasValue || request.StartOdo.Value < Math.Max(0, odometer))
                        {
                            res.error.code = 400;
                            res.error.message = "ODO đầu không được âm hoặc thấp hơn ODO đã xác nhận của xe.";
                            return res;
                        }

                        // Kiểm lại lúc xuất phát vì xe/tài xế của chuyến trước có thể về muộn.
                        if (await _context.TransportVehicleTrips.AsNoTracking().AnyAsync(x => x.Id != data.Id
                            && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                            && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                            && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1
                            && (x.TransportVehicleId == data.TransportVehicleId || x.DriverId == data.DriverId)
                            && x.StartedAt.HasValue && !x.EndedAt.HasValue))
                        {
                            res.error.code = 400;
                            res.error.message = "Xe hoặc tài xế đang chạy chuyến khác chưa kết thúc.";
                            return res;
                        }

                        var requests = await _context.TransportRequestTrips
                            .Where(x => x.TripId == data.TripId && x.Status == (short)EN_TransportRequestTrip_Status.Active)
                            .Select(x => new
                            {
                                Request = x.TransportRequest,
                                x.TransportRequest.BusinessUnit.SupplierId,
                                UnitStatus = x.TransportRequest.BusinessUnit.Status
                            }).ToListAsync();
                        if (requests.Count == 0 || requests.Any(x => x.SupplierId != request.SupplierId || x.UnitStatus == -1
                            || (x.Request.Status != (short)EN_TransportRequest_Status.Dispatched
                                && x.Request.Status != (short)EN_TransportRequest_Status.InProgress
                                && x.Request.Status != (short)EN_TransportRequest_Status.Completed)))
                        {
                            res.error.code = 400;
                            res.error.message = "Request liên quan không thuộc Supplier hoặc không còn đủ điều kiện thực hiện.";
                            return res;
                        }

                        var now = DateTime.Now;
                        data.StartOdo = request.StartOdo.Value;
                        data.StartedAt = now;
                        if (data.Trip.Status != (short)EN_Trip_Status.Incident)
                            data.Trip.Status = (short)EN_Trip_Status.InTransit;
                        data.Trip.UpdatedAt = now;
                        data.Trip.UpdatedBy = _currentUser.AccountId;
                        foreach (var item in requests)
                        {
                            if (item.Request.Status != (short)EN_TransportRequest_Status.Dispatched)
                                continue;
                            item.Request.Status = (short)EN_TransportRequest_Status.InProgress;
                            item.Request.UpdatedAt = now;
                            item.Request.UpdatedBy = _currentUser.AccountId;
                        }
                        await _context.SaveChangesAsync();
                    }

                    res.data = await _context.Trips.AsNoTracking().AsSplitQuery()
                        .Where(x => x.Id == data.TripId)
                        .ProjectTo<MRes_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Ghi ODO cuối và hoàn thành thủ công; mọi xe kết thúc thì hoàn thành Trip/Request.</summary>
        public async Task<ResponseData<MRes_Trip>> Complete(MReq_TransportVehicleTrip_Complete request)
        {
            var res = new ResponseData<MRes_Trip>();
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

                var tripId = await Scoped().AsNoTracking()
                    .Where(x => x.Id == request.Id && x.Trip.BusinessUnit.SupplierId == request.SupplierId)
                    .Select(x => (int?)x.TripId).FirstOrDefaultAsync();
                if (!tripId.HasValue)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Cùng thứ tự cập nhật Trip như Start để không bỏ sót hai xe kết thúc đồng thời.
                    var tripExists = await _context.Trips
                        .Where(x => x.Id == tripId.Value && x.BusinessUnit.SupplierId == request.SupplierId
                            && x.BusinessUnit.Status != -1
                            && (x.Status == (short)EN_Trip_Status.InTransit || x.Status == (short)EN_Trip_Status.Incident
                                || x.Status == (short)EN_Trip_Status.Completed))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, x => x.Status));
                    var data = await Scoped().Include(x => x.Trip)
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.Trip.BusinessUnit.SupplierId == request.SupplierId);
                    if (tripExists == 0 || data == null || !data.StartedAt.HasValue)
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ được kết thúc phân công còn hiệu lực đã bắt đầu trong Trip đang thực hiện.";
                        return res;
                    }

                    if (await _context.TransportIncidentReports.AsNoTracking().AnyAsync(x => x.TransportVehicleTripId == data.Id
                        && x.Status == (short)EN_TransportIncidentReport_Status.Created))
                    {
                        res.error.code = 400;
                        res.error.message = "Không thể Complete phân công xe đang có sự cố chưa xử lý.";
                        return res;
                    }

                    if (!data.EndedAt.HasValue)
                    {
                        if (data.Trip.Status != (short)EN_Trip_Status.InTransit && data.Trip.Status != (short)EN_Trip_Status.Incident)
                        {
                            res.error.code = 400;
                            res.error.message = "Chỉ được kết thúc xe trong Trip đang thực hiện.";
                            return res;
                        }

                        var startOdo = data.StartOdo ?? request.StartOdo;
                        if (!startOdo.HasValue || startOdo.Value < 0
                            || !request.EndOdo.HasValue || request.EndOdo.Value < startOdo.Value)
                        {
                            res.error.code = 400;
                            res.error.message = "Phải có ODO đầu không âm và ODO cuối không thấp hơn ODO đầu.";
                            return res;
                        }

                        var allCompleted = !await _context.TransportVehicleTrips.AsNoTracking()
                            .AnyAsync(x => x.TripId == data.TripId && x.Id != data.Id
                                && x.Status == (short)EN_TransportVehicleTrip_Status.Active && !x.EndedAt.HasValue);
                        var now = DateTime.Now;

                        // Cập nhật có điều kiện để ODO đã xác nhận không bị ghi lùi giữa các chuyến.
                        var minimumOdo = data.StartOdo.HasValue ? request.EndOdo.Value : startOdo.Value;
                        var updatedVehicle = await _context.TransportVehicles
                            .Where(x => x.Id == data.TransportVehicleId && (x.Odometer ?? 0) <= minimumOdo)
                            .ExecuteUpdateAsync(s => s
                                .SetProperty(x => x.Odometer, request.EndOdo.Value)
                                .SetProperty(x => x.UpdatedAt, now)
                                .SetProperty(x => x.UpdatedBy, _currentUser.AccountId));
                        if (updatedVehicle == 0)
                        {
                            res.error.code = 400;
                            res.error.message = "ODO nhập không được thấp hơn ODO đã xác nhận hiện tại của xe.";
                            return res;
                        }

                        if (allCompleted && !await _context.TransportIncidentReports.AsNoTracking()
                            .AnyAsync(x => x.TransportVehicleTrip.TripId == data.TripId
                                && x.Status == (short)EN_TransportIncidentReport_Status.Created))
                        {
                            var requests = await _context.TransportRequestTrips
                                .Where(x => x.TripId == data.TripId && x.Status == (short)EN_TransportRequestTrip_Status.Active)
                                .Select(x => new
                                {
                                    Request = x.TransportRequest,
                                    x.TransportRequest.BusinessUnit.SupplierId,
                                    UnitStatus = x.TransportRequest.BusinessUnit.Status
                                }).ToListAsync();
                            if (requests.Count == 0 || requests.Any(x => x.SupplierId != request.SupplierId || x.UnitStatus == -1
                                || (x.Request.Status != (short)EN_TransportRequest_Status.InProgress
                                    && x.Request.Status != (short)EN_TransportRequest_Status.Completed)))
                            {
                                res.error.code = 400;
                                res.error.message = "Request liên quan không thuộc Supplier hoặc không còn đang thực hiện.";
                                return res;
                            }

                            data.Trip.Status = (short)EN_Trip_Status.Completed;
                            foreach (var item in requests)
                            {
                                if (item.Request.Status == (short)EN_TransportRequest_Status.Completed)
                                    continue;
                                item.Request.Status = (short)EN_TransportRequest_Status.Completed;
                                item.Request.UpdatedAt = now;
                                item.Request.UpdatedBy = _currentUser.AccountId;
                            }
                        }

                        data.StartOdo = startOdo.Value;
                        data.EndOdo = request.EndOdo.Value;
                        data.EndedAt = now;
                        data.Trip.UpdatedAt = now;
                        data.Trip.UpdatedBy = _currentUser.AccountId;
                        await _context.SaveChangesAsync();
                    }

                    res.data = await _context.Trips.AsNoTracking().AsSplitQuery()
                        .Where(x => x.Id == data.TripId)
                        .ProjectTo<MRes_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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
    }
}
