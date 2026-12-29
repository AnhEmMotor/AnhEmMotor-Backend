using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportVehicleTripLog
    {
        Task<ResponseData<MRes_TransportVehicleTripLog>> Create(MReq_TransportVehicleTripLog request);
        Task<ResponseData<MRes_TransportVehicleTripLog>> ProcessPendingGps(MReq_TransportVehicleTripLog_ProcessPendingGps request);
        Task<ResponseData<List<MRes_TransportVehicleTripLog>>> GetListByFullParam(MReq_TransportVehicleTripLog_FullParam request);
    }

    public class S_TransportVehicleTripLog : IS_TransportVehicleTripLog
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_TransportVehicleTripLog(MainDbContext context, ICurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        private IQueryable<TransportVehicleTrip> Scoped()
        {
            return _context.TransportVehicleTrips
                .Where(x => x.Status == (short)EN_TransportVehicleTrip_Status.Active
                    && x.Trip.BusinessUnit.Status != -1
                    && (_currentUser.AccountType == EN_Account_Type.ADM
                        || x.Trip.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Chỉ lưu mẫu GPS chờ xử lý; không xác nhận lượt ghé hoặc hoàn thành xe/Request/Trip.</summary>
        public async Task<ResponseData<MRes_TransportVehicleTripLog>> Create(MReq_TransportVehicleTripLog request)
        {
            var res = new ResponseData<MRes_TransportVehicleTripLog>();
            try
            {
                if (request == null
                    || request.TransportVehicleTripId <= 0)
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
                    .Where(x => x.Id == request.TransportVehicleTripId
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId)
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
                    // Cùng thứ tự khóa Trip với xử lý pending/Start/Complete trước khi kiểm tra nhận mẫu.
                    var tripExists = await _context.Trips
                        .Where(x => x.Id == tripId.Value
                            && x.BusinessUnit.SupplierId == request.SupplierId
                            && x.BusinessUnit.Status != -1
                            && (x.Status == (short)EN_Trip_Status.InTransit
                                || x.Status == (short)EN_Trip_Status.Incident))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, x => x.Status));
                    var assignment = await Scoped().AsNoTracking()
                        .Select(x => new { x.Id, x.TripId, x.TransportVehicleId, x.DriverId, x.StartedAt, x.EndedAt,
                            SupplierId = x.Trip.BusinessUnit.SupplierId, TripStatus = x.Trip.Status,
                            HasOpenIncident = x.TransportIncidentReports.Any(i => i.Status == (short)EN_TransportIncidentReport_Status.Created) })
                        .FirstOrDefaultAsync(x => x.Id == request.TransportVehicleTripId
                            && x.SupplierId == request.SupplierId);
                    if (tripExists == 0
                        || assignment == null
                        || !assignment.StartedAt.HasValue
                        || assignment.EndedAt.HasValue
                        || request.RecordedAt < assignment.StartedAt.Value)
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ nhận GPS từ lúc Start của phân công xe đang thực hiện, chưa kết thúc.";
                        return res;
                    }

                    if (assignment.HasOpenIncident)
                    {
                        res.error.code = 400;
                        res.error.message = "Phân công xe đang tạm dừng GPS do sự cố chưa xử lý.";
                        return res;
                    }

                    var data = new TransportVehicleTripLog
                    {
                        TransportVehicleTripId = assignment.Id,
                        RecordedAt = request.RecordedAt,
                        Latitude = request.Latitude,
                        Longitude = request.Longitude,
                        IsProcessed = false
                    };
                    _context.TransportVehicleTripLogs.Add(data);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    res.data = new MRes_TransportVehicleTripLog
                    {
                        Id = data.Id,
                        TransportVehicleTripId = assignment.Id,
                        TripId = assignment.TripId,
                        TransportVehicleId = assignment.TransportVehicleId,
                        DriverId = assignment.DriverId,
                        RecordedAt = data.RecordedAt,
                        Latitude = data.Latitude,
                        Longitude = data.Longitude,
                        StartedAt = assignment.StartedAt,
                        EndedAt = assignment.EndedAt,
                        TripStatus = assignment.TripStatus
                    };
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

        /// <summary>Ghi nhận lượt đến/rời điểm theo GPS; không bắt đầu hoặc hoàn thành xe/Request/Trip.</summary>
        public async Task<ResponseData<MRes_TransportVehicleTripLog>> ProcessPendingGps(MReq_TransportVehicleTripLog_ProcessPendingGps request)
        {
            var res = new ResponseData<MRes_TransportVehicleTripLog>();
            try
            {
                if (request == null
                    || request.TransportVehicleTripId <= 0)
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
                    .Where(x => x.Id == request.TransportVehicleTripId
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId)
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
                    // Cùng thứ tự khóa Trip với Create/Start/Complete; đọc cờ sau khóa để không xử lý trùng.
                    var tripExists = await _context.Trips
                        .Where(x => x.Id == tripId.Value
                            && x.BusinessUnit.SupplierId == request.SupplierId
                            && x.BusinessUnit.Status != -1
                            && (x.Status == (short)EN_Trip_Status.InTransit
                                || x.Status == (short)EN_Trip_Status.Incident
                                || x.Status == (short)EN_Trip_Status.Completed))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, x => x.Status));
                    var assignment = await Scoped().Include(x => x.Trip)
                        .FirstOrDefaultAsync(x => x.Id == request.TransportVehicleTripId
                            && x.Trip.BusinessUnit.SupplierId == request.SupplierId);
                    if (tripExists == 0
                        || assignment == null
                        || !assignment.StartedAt.HasValue)
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ xử lý GPS của phân công xe đã Start trong Trip đang thực hiện hoặc đã hoàn thành.";
                        return res;
                    }

                    var incident = await _context.TransportIncidentReports.AsNoTracking()
                        .Where(x => x.TransportVehicleTripId == assignment.Id)
                        .GroupBy(x => x.TransportVehicleTripId)
                        .Select(g => new
                        {
                            HasOpenIncident = g.Any(x => x.Status == (short)EN_TransportIncidentReport_Status.Created),
                            ResumedAt = g.Where(x => x.Status == (short)EN_TransportIncidentReport_Status.Resolved)
                                .Max(x => x.UpdatedAt)
                        }).FirstOrDefaultAsync();
                    if (incident != null
                        && incident.HasOpenIncident)
                    {
                        res.error.code = 400;
                        res.error.message = "Phân công xe đang tạm dừng xử lý GPS do sự cố chưa xử lý.";
                        return res;
                    }
                    var samplesFrom = assignment.StartedAt.Value;
                    if (incident?.ResumedAt > samplesFrom)
                        samplesFrom = incident.ResumedAt.Value;
                    var processedLogs = _context.TransportVehicleTripLogs.AsNoTracking()
                        .Where(x => x.TransportVehicleTripId == assignment.Id
                            && x.IsProcessed
                            && x.RecordedAt >= samplesFrom);
                    var lastTimes = processedLogs.Select(x => x.RecordedAt).Distinct()
                        .OrderByDescending(x => x).Take(2);
                    var sampleIds = processedLogs.Where(x => lastTimes.Contains(x.RecordedAt))
                        .GroupBy(x => x.RecordedAt).Select(g => g.Min(x => x.Id));
                    var samples = await processedLogs.Where(x => sampleIds.Contains(x.Id))
                        .OrderBy(x => x.RecordedAt)
                        .Select(x => new { x.Id, x.RecordedAt, x.Latitude, x.Longitude }).ToListAsync();

                    const int batchSize = 1000;
                    var pendingQuery = _context.TransportVehicleTripLogs
                        .Where(x => x.TransportVehicleTripId == assignment.Id
                            && !x.IsProcessed);
                    // Mẫu cũ giữ nguyên; lô và HasMore chỉ xét đợt chạy mới sau lần tiếp tục gần nhất.
                    if (incident?.ResumedAt != null)
                        pendingQuery = pendingQuery.Where(x => x.RecordedAt >= samplesFrom);
                    // Mẫu đến trễ giữ cờ false; không cho trở thành mẫu nối trong lần xử lý sau.
                    if (samples.Count > 0)
                    {
                        var lastRecordedAt = samples[^1].RecordedAt;
                        pendingQuery = pendingQuery.Where(x => x.RecordedAt > lastRecordedAt);
                    }
                    var pending = await pendingQuery.OrderBy(x => x.RecordedAt).ThenBy(x => x.Id)
                        .Take(batchSize + 1).ToListAsync();
                    if (pending.Count == 0
                        || assignment.EndedAt.HasValue)
                    {
                        res.data2nd = new { ProcessedCount = 0, HasMore = pending.Count > 0, assignment.EndedAt, TripStatus = assignment.Trip.Status };
                        if (pending.Count > 0)
                        {
                            res.error.code = 400;
                            res.error.message = "Phân công xe đã kết thúc; giữ các mẫu GPS đang chờ để xử lý ngoại lệ sau.";
                            return res;
                        }
                        await transaction.CommitAsync();
                        res.result = 1;
                        return res;
                    }

                    // 1. Lộ trình và lượt ghé chỉ thuộc một phân công/Trip; không tải lịch sử GPS.
                    var route = await _context.TransportTripLocations.AsNoTracking()
                        .Where(x => x.TripId == assignment.TripId).OrderBy(x => x.Sort)
                        .Select(x => new
                        {
                            x.Id,
                            x.TransportLocationId,
                            x.TransportLocation.Latitude,
                            x.TransportLocation.Longitude,
                            x.TransportLocation.RadiusMeters,
                            x.TransportLocation.BusinessUnit.SupplierId,
                            UnitStatus = x.TransportLocation.BusinessUnit.Status
                        }).ToListAsync();
                    if (route.Count == 0
                        || route.Any(x => x.SupplierId != request.SupplierId
                            || x.UnitStatus == -1))
                    {
                        res.error.code = 400;
                        res.error.message = "Thiếu lộ trình hoặc địa điểm không thuộc Supplier được phép sử dụng.";
                        return res;
                    }

                    var visits = await _context.TransportVehicleTripLocations
                        .Where(x => x.TransportVehicleTripId == assignment.Id
                            && x.Status == (short)EN_TransportVehicleTripLocation_Status.Arrived)
                        .OrderByDescending(x => x.Id).ToListAsync();
                    var visitsByLocation = visits.GroupBy(x => x.TransportTripLocationId)
                        .ToDictionary(x => x.Key, x => x.First());
                    var nextIndex = 0;
                    while (nextIndex < route.Count
                        && visitsByLocation.ContainsKey(route[nextIndex].Id))
                        nextIndex++;

                    // 2. Duyệt đủ mẫu trong lô, chỉ nối hai mẫu trước; không query/SaveChanges trong vòng lặp.
                    var processedCount = 0;
                    TransportVehicleTripLog last = null;
                    foreach (var log in pending.Take(batchSize))
                    {
                        log.IsProcessed = true;
                        processedCount++;
                        last = log;
                        if (log.RecordedAt < samplesFrom
                            || (samples.Count > 0 && log.RecordedAt <= samples[^1].RecordedAt))
                            continue;

                        samples.Add(new { log.Id, log.RecordedAt, log.Latitude, log.Longitude });
                        if (samples.Count > 3)
                            samples.RemoveAt(0);
                        var confirmed = samples.Count == 3
                            && samples[0].RecordedAt < samples[1].RecordedAt
                            && samples[1].RecordedAt < samples[2].RecordedAt;
                        var arrived = false;
                        if (confirmed)
                        {
                            var previousVisit = nextIndex > 0 ? visitsByLocation[route[nextIndex - 1].Id] : null;
                            var startIndex = nextIndex > 0 ? nextIndex - 1 : 0;
                            var endIndex = Math.Min(nextIndex, route.Count - 1);
                            for (var i = startIndex; i <= endIndex; i++)
                            {
                                var point = route[i];
                                var insideCount = 0;
                                foreach (var sample in samples)
                                {
                                    // Khoảng cách Haversine theo mét; bán kính lấy từ cấu hình địa điểm.
                                    var latitude = point.Latitude * Math.PI / 180;
                                    var sampleLatitude = sample.Latitude * Math.PI / 180;
                                    var deltaLatitude = sampleLatitude - latitude;
                                    var deltaLongitude = (sample.Longitude - point.Longitude) * Math.PI / 180;
                                    var haversine = Math.Pow(Math.Sin(deltaLatitude / 2), 2)
                                        + Math.Cos(latitude) * Math.Cos(sampleLatitude) * Math.Pow(Math.Sin(deltaLongitude / 2), 2);
                                    var distance = 6371000 * 2 * Math.Asin(Math.Sqrt(Math.Clamp(haversine, 0, 1)));
                                    if (distance <= point.RadiusMeters)
                                        insideCount++;
                                }

                                if (i < nextIndex
                                    && previousVisit != null
                                    && !previousVisit.OutTime.HasValue
                                    && previousVisit.InTime.HasValue
                                    && samples[0].RecordedAt > previousVisit.InTime.Value
                                    && insideCount == 0)
                                    previousVisit.OutTime = log.RecordedAt;

                                if (i == nextIndex
                                    && insideCount == 3
                                    && (previousVisit == null
                                        || (previousVisit.OutTime.HasValue
                                            && previousVisit.InTime.HasValue
                                            && samples[0].RecordedAt > previousVisit.InTime.Value)))
                                {
                                    var visit = new TransportVehicleTripLocation
                                    {
                                        TransportVehicleTripId = assignment.Id,
                                        TransportTripLocationId = point.Id,
                                        InTime = log.RecordedAt,
                                        Status = (short)EN_TransportVehicleTripLocation_Status.Arrived
                                    };
                                    _context.TransportVehicleTripLocations.Add(visit);
                                    visitsByLocation.Add(point.Id, visit);
                                    arrived = true;
                                }
                            }
                        }
                        if (arrived)
                            nextIndex++;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    res.data = new MRes_TransportVehicleTripLog
                    {
                        Id = last.Id,
                        TransportVehicleTripId = assignment.Id,
                        TripId = assignment.TripId,
                        TransportVehicleId = assignment.TransportVehicleId,
                        DriverId = assignment.DriverId,
                        RecordedAt = last.RecordedAt,
                        Latitude = last.Latitude,
                        Longitude = last.Longitude,
                        StartedAt = assignment.StartedAt,
                        EndedAt = assignment.EndedAt,
                        TripStatus = assignment.Trip.Status
                    };
                    res.data2nd = new { ProcessedCount = processedCount, HasMore = pending.Count > processedCount,
                        assignment.EndedAt, TripStatus = assignment.Trip.Status };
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

        /// <summary>Trả lịch sử GPS theo thời gian, gồm cả phân công đã hoàn thành hoặc hủy do sự cố.</summary>
        public async Task<ResponseData<List<MRes_TransportVehicleTripLog>>> GetListByFullParam(MReq_TransportVehicleTripLog_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportVehicleTripLog>>();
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

                List<int> assignmentIds = [];
                if (!string.IsNullOrWhiteSpace(request.TransportVehicleTripIds))
                    assignmentIds = JsonConvert.DeserializeObject<List<int>>(request.TransportVehicleTripIds) ?? [];
                if (assignmentIds.Count == 0)
                {
                    res.result = 1;
                    res.data = [];
                    return res;
                }

                var assignments = _context.TransportVehicleTrips.AsNoTracking()
                    .Where(x => x.Status != -1
                        && x.Trip.Status != -1
                        && x.Trip.BusinessUnit.Status != -1
                        && (_currentUser.AccountType == EN_Account_Type.ADM
                            || x.Trip.BusinessUnit.SupplierId == _currentUser.SupplierId)
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                        && assignmentIds.Contains(x.Id));
                var query = from assignment in assignments
                            join log in _context.TransportVehicleTripLogs.AsNoTracking()
                                on assignment.Id equals log.TransportVehicleTripId
                            orderby assignment.Id, log.RecordedAt, log.Id
                            select new MRes_TransportVehicleTripLog
                            {
                                Id = log.Id,
                                TransportVehicleTripId = assignment.Id,
                                TripId = assignment.TripId,
                                TransportVehicleId = assignment.TransportVehicleId,
                                DriverId = assignment.DriverId,
                                RecordedAt = log.RecordedAt,
                                Latitude = log.Latitude,
                                Longitude = log.Longitude,
                                StartedAt = assignment.StartedAt,
                                EndedAt = assignment.EndedAt,
                                TripStatus = assignment.Trip.Status
                            };
                res.data = await query.ToListAsync();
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
