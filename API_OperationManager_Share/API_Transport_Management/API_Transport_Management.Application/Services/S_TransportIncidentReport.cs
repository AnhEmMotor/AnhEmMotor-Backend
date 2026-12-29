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
    public interface IS_TransportIncidentReport
    {
        Task<ResponseData<MRes_TransportIncidentReport>> Create(MReq_TransportIncidentReport request);
        Task<ResponseData<MRes_TransportIncidentReport>> Resolve(MReq_TransportIncidentReport_Resolve request);
        Task<ResponseData<MRes_TransportIncidentReport>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_TransportIncidentReport>>> GetListByFullParam(MReq_TransportIncidentReport_FullParam request);
    }

    public class S_TransportIncidentReport : IS_TransportIncidentReport
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;
        private readonly IS_Notification _s_Notification;

        public S_TransportIncidentReport(MainDbContext context, ICurrentUser currentUser, IMapper mapper, IS_Notification notification)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
            _s_Notification = notification;
        }

        private IQueryable<TransportIncidentReport> Scoped()
        {
            return _context.TransportIncidentReports
                .Where(x => x.Status != -1
                    && x.TransportVehicleTrip.Trip.Status != -1
                    && x.TransportVehicleTrip.Trip.BusinessUnit.Status != -1
                    && (_currentUser.AccountType == EN_Account_Type.ADM
                        || x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Báo sự cố xe đang chạy và lưu tọa độ GPS gần nhất của phân công.</summary>
        public async Task<ResponseData<MRes_TransportIncidentReport>> Create(MReq_TransportIncidentReport request)
        {
            var res = new ResponseData<MRes_TransportIncidentReport>();
            try
            {
                if (request == null
                    || request.TransportVehicleTripId <= 0
                    || string.IsNullOrWhiteSpace(request.Remark))
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn phân công xe và nhập nội dung sự cố.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var assignments = _context.TransportVehicleTrips
                    .Where(x => x.Id == request.TransportVehicleTripId
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                        && x.Trip.BusinessUnit.Status != -1
                        && x.Status == (short)EN_TransportVehicleTrip_Status.Active);
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var assignment = await assignments.Include(x => x.Trip).FirstOrDefaultAsync();
                    if (assignment == null)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (!assignment.StartedAt.HasValue
                        || assignment.EndedAt.HasValue
                        || (assignment.Trip.Status != (short)EN_Trip_Status.InTransit
                            && assignment.Trip.Status != (short)EN_Trip_Status.Incident))
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ báo sự cố cho phân công xe đang chạy, chưa kết thúc.";
                        return res;
                    }
                    if (await Scoped().AsNoTracking().AnyAsync(x => x.TransportVehicleTripId == assignment.Id
                        && x.Status == (short)EN_TransportIncidentReport_Status.Created))
                    {
                        res.error.code = 400;
                        res.error.message = "Phân công xe đang có báo cáo sự cố chưa xử lý.";
                        return res;
                    }

                    var lastGps = await _context.TransportVehicleTripLogs.AsNoTracking()
                        .Where(x => x.TransportVehicleTripId == assignment.Id)
                        .OrderByDescending(x => x.RecordedAt).ThenByDescending(x => x.Id)
                        .Select(x => new { x.Latitude, x.Longitude })
                        .FirstOrDefaultAsync();

                    var now = DateTime.Now;
                    var data = new TransportIncidentReport
                    {
                        TransportVehicleTripId = assignment.Id,
                        Code = request.Code?.Trim().ToUpperInvariant(),
                        OccurredAt = request.OccurredAt,
                        Latitude = lastGps?.Latitude,
                        Longitude = lastGps?.Longitude,
                        ImageUrl = request.ImageUrl,
                        Remark = request.Remark.Trim(),
                        Status = (short)EN_TransportIncidentReport_Status.Created,
                        CreatedAt = now,
                        CreatedBy = _currentUser.AccountId
                    };
                    _context.TransportIncidentReports.Add(data);
                    assignment.Trip.Status = (short)EN_Trip_Status.Incident;
                    assignment.Trip.UpdatedAt = now;
                    assignment.Trip.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();

                    res.data = await Scoped().AsNoTracking().Where(x => x.Id == data.Id)
                        .ProjectTo<MRes_TransportIncidentReport>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Sửa xong, đóng báo cáo và tiếp tục cùng phân công; giữ Incident nếu Trip còn sự cố khác.</summary>
        public async Task<ResponseData<MRes_TransportIncidentReport>> Resolve(MReq_TransportIncidentReport_Resolve request)
        {
            var res = new ResponseData<MRes_TransportIncidentReport>();
            try
            {
                if (request == null
                    || request.Id <= 0
                    || string.IsNullOrWhiteSpace(request.ResolutionRemark))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn báo cáo và nhập nội dung xử lý.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                var query = Scoped().Where(x => x.Id == request.Id
                    && x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == request.SupplierId);
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var data = await query.Include(x => x.TransportVehicleTrip).ThenInclude(x => x.Trip).FirstOrDefaultAsync();
                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (data.TransportVehicleTrip.Trip.Status == (short)EN_Trip_Status.Cancelled)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Trip đã hủy, không thể tiếp tục xe.";
                        return res;
                    }

                    if (data.Status != (short)EN_TransportIncidentReport_Status.Resolved)
                    {
                        var assignment = data.TransportVehicleTrip;
                        if (assignment.Status != (short)EN_TransportVehicleTrip_Status.Active
                            || !assignment.StartedAt.HasValue
                            || assignment.EndedAt.HasValue
                            || assignment.Trip.Status != (short)EN_Trip_Status.Incident)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Phân công xe hoặc Trip không còn đủ điều kiện tiếp tục sau sự cố.";
                            return res;
                        }
                        var now = DateTime.Now;
                        data.Status = (short)EN_TransportIncidentReport_Status.Resolved;
                        data.ResolutionRemark = request.ResolutionRemark.Trim();
                        data.UpdatedAt = now;
                        data.UpdatedBy = _currentUser.AccountId;
                        var hasOtherIncident = await Scoped().AsNoTracking().AnyAsync(x => x.Id != data.Id
                            && x.TransportVehicleTrip.TripId == assignment.TripId
                            && x.Status == (short)EN_TransportIncidentReport_Status.Created);
                        assignment.Trip.Status = hasOtherIncident ? (short)EN_Trip_Status.Incident : (short)EN_Trip_Status.InTransit;
                        assignment.Trip.UpdatedAt = now;
                        assignment.Trip.UpdatedBy = _currentUser.AccountId;

                        var vehiclePlate = await _context.TransportVehicles.AsNoTracking()
                            .Where(x => x.Id == assignment.TransportVehicleId)
                            .Select(x => x.LicensePlate).FirstAsync();
                        var recipientIds = new[] { assignment.DriverId, data.CreatedBy }.Distinct().ToList();
                        await _s_Notification.AddForBusiness(recipientIds.Select(accountId => new MReq_Notification_AccountId
                        {
                            AccountId = accountId,
                            Title = "Sự cố: Sự cố đã được xử lý",
                            Description = $"Sự cố của xe {vehiclePlate} đã được xử lý. Xe được phép tiếp tục.",
                            ActionUrl = $"/incident/detail?id={data.Id}&supplierId={request.SupplierId}"
                        }).ToList(), request.SupplierId);

                        await _context.SaveChangesAsync();
                    }

                    res.data = await query.AsNoTracking().ProjectTo<MRes_TransportIncidentReport>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.result = 0;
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

        public async Task<ResponseData<MRes_TransportIncidentReport>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TransportIncidentReport>();
            try
            {
                if (id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id
                    && x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == supplierId)
                    .ProjectTo<MRes_TransportIncidentReport>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        public async Task<ResponseData<List<MRes_TransportIncidentReport>>> GetListByFullParam(MReq_TransportIncidentReport_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportIncidentReport>>();
            try
            {
                if (request == null
                    || (request.FromDate.HasValue
                        && request.ToDate.HasValue
                        && request.FromDate > request.ToDate))
                {
                    res.error.code = 400;
                    res.error.message = "Dữ liệu lọc không hợp lệ; ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }
                var query = Scoped().AsNoTracking()
                    .Where(x => x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == request.SupplierId);
                if (request.TripId is > 0)
                    query = query.Where(x => x.TransportVehicleTrip.TripId == request.TripId.Value);
                if (request.TransportVehicleTripId is > 0)
                    query = query.Where(x => x.TransportVehicleTripId == request.TransportVehicleTripId.Value);
                if (request.FromDate.HasValue)
                {
                    var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.OccurredAt >= from);
                }
                if (request.ToDate.HasValue
                    && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var until = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.OccurredAt < until);
                }
                if (request.Id is > 0)
                    query = query.Where(x => x.Id == request.Id.Value);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(short.Parse).ToList();
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var text = request.SearchText.Trim();
                    query = query.Where(x => x.Code.Contains(text)
                        || x.Remark.Contains(text)
                        || x.ResolutionRemark.Contains(text));
                }
                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_TransportIncidentReport>(_mapper.ConfigurationProvider).ToListAsync();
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
