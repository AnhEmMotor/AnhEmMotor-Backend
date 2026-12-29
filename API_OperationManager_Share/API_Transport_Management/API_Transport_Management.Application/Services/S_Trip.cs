using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using API_Transport_Management.Application.ServiceExternal;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Trip
    {
        Task<ResponseData<MRes_Trip>> Create(MReq_Trip request);

        Task<ResponseData<MRes_Trip>> CreateDirect(MReq_Trip_CreateDirect request);

        Task<ResponseData<MRes_Trip>> Update(MReq_Trip_Update request);

        Task<ResponseData<int>> Cancel(int id, int supplierId);
        Task<ResponseData<int>> CancelByIncident(MReq_Trip_CancelByIncident request);

        Task<ResponseData<MRes_Trip>> GetById(int id, int supplierId);

        Task<ResponseData<List<MRes_Trip>>> GetListByFullParam(MReq_Trip_FullParam request);
    }

    public class S_Trip : IS_Trip
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;
        private readonly IS_IntegrationOutbox _s_IntegrationOutbox;
        private readonly ISE_Integration _integrationSender;
        private readonly IS_Notification _s_Notification;

        public S_Trip(MainDbContext context, ICurrentUser currentUser, IMapper mapper,
            IS_IntegrationOutbox integrationOutbox, ISE_Integration integrationSender, IS_Notification notification)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
            _s_IntegrationOutbox = integrationOutbox;
            _integrationSender = integrationSender;
            _s_Notification = notification;
        }

        private IQueryable<Trip> Scoped(bool includeHistory = false)
        {
            return _context.Trips
                .Where(x => (x.BusinessUnit.Status != -1 || (includeHistory
                        && (x.Status == (short)EN_Trip_Status.Completed || x.Status == (short)EN_Trip_Status.Cancelled)))
                    && (_currentUser.AccountType == EN_Account_Type.ADM || x.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo Trip, ghép Request, phân công xe/tài xế và lưu lộ trình trong một transaction.</summary>
        public Task<ResponseData<MRes_Trip>> Create(MReq_Trip request)
        {
            return CreateCore(request, false);
        }

        /// <summary>Tạo Trip trực tiếp và đúng một Request ngầm; không nhận Request có sẵn hoặc cờ nguồn từ FE.</summary>
        public Task<ResponseData<MRes_Trip>> CreateDirect(MReq_Trip_CreateDirect request)
        {
            return CreateCore(request, true);
        }

        /// <summary>Tạo Trip trong transaction; chỉ chuyến chở mủ bật đồng bộ chờ ACK trước commit.</summary>
        private async Task<ResponseData<MRes_Trip>> CreateCore(MReq_Trip_CreateBase request, bool isDirect)
        {
            var res = new ResponseData<MRes_Trip>();
            Guid? integrationEventId = null;

            try
            {
                if (request == null || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate >= request.ToDate)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Vui lòng nhập lịch chuyến hợp lệ; giờ kết thúc phải sau giờ bắt đầu.";

                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);

                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;

                    return res;
                }

                var supplier = await _context.Suppliers.AsNoTracking()
                    .Where(x => x.Id == request.SupplierId)
                    .Select(x => new { x.SyncEnabled, x.SyncBaseUrl, x.SyncUsername, x.SyncPassword })
                    .FirstOrDefaultAsync();
                if (supplier == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                // 1. Đọc các danh sách FE truyền qua query; chỉ kiểm điều kiện nghiệp vụ cần thiết.
                var directRequest = isDirect ? (MReq_Trip_CreateDirect)request : null;
                List<int> requestIds = [];
                List<MReq_Trip_Vehicle> vehicles = [];
                List<MReq_Trip_Location> locations = [];

                if (!isDirect && request is MReq_Trip tripRequest
                    && !string.IsNullOrWhiteSpace(tripRequest.TransportRequestIds))
                    requestIds = JsonConvert.DeserializeObject<List<int>>(tripRequest.TransportRequestIds) ?? [];

                if (!string.IsNullOrWhiteSpace(request.TransportVehicleTrips))
                    vehicles = JsonConvert.DeserializeObject<List<MReq_Trip_Vehicle>>(request.TransportVehicleTrips) ?? [];

                if (!string.IsNullOrWhiteSpace(request.TransportTripLocations))
                    locations = JsonConvert.DeserializeObject<List<MReq_Trip_Location>>(request.TransportTripLocations) ?? [];

                if ((!isDirect && requestIds.Count == 0) || vehicles.Count == 0 || locations.Count == 0
                    || vehicles.Any(x => x == null) || locations.Any(x => x == null))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trip phải có Request, xe/tài xế và lộ trình; danh sách không được chứa dòng trống.";

                    return res; 
                }

                var vehicleIds = vehicles.Select(x => x.TransportVehicleId).ToList();
                var driverIds = vehicles.Select(x => x.DriverId).ToList();

                if (requestIds.Distinct().Count() != requestIds.Count
                    || vehicleIds.Distinct().Count() != vehicleIds.Count
                    || driverIds.Distinct().Count() != driverIds.Count
                    || locations.Select(x => x.Sort).Distinct().Count() != locations.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không được trùng Request, xe, tài xế hoặc thứ tự điểm trong cùng Trip.";

                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    if (await _context.VehicleHandovers.AsNoTracking()
                        .AnyAsync(x => vehicleIds.Contains(x.TransportVehicleId)
                            && x.Status == (short)EN_VehicleHandover_Status.Pending))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Xe đang chờ nhận bàn giao, không được phân công Trip.";
                        return res;
                    }

                    // 2. Scope đơn vị, mã và các Request; lấy Type từ dữ liệu Request.
                    if (!await _context.BusinessUnits.AsNoTracking().AnyAsync(x => x.Id == request.BusinessUnitId
                        && x.SupplierId == request.SupplierId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 403;
                        res.error.message = MessageErrorConstants.ACCESS_DENIED;

                        return res;
                    }

                    List<TransportRequest> requests = [];

                    if (!isDirect)
                    {
                        requests = await _context.TransportRequests
                            .Where(x => requestIds.Contains(x.Id) && x.BusinessUnit.SupplierId == request.SupplierId
                                && x.BusinessUnit.Status != -1 && x.Status == (short)EN_TransportRequest_Status.PendingDispatch)
                            .ToListAsync();

                        if (requests.Count != requestIds.Count)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Request phải cùng Supplier và đang chờ điều phối.";

                            return res;
                        }

                        if (requests.Any(x => !x.ToDate.HasValue || request.FromDate > x.FromDate || request.ToDate < x.ToDate)
                            || await _context.TransportRequestTrips.AsNoTracking().AnyAsync(x => requestIds.Contains(x.TransportRequestId)
                                && x.Status == (short)EN_TransportRequestTrip_Status.Active))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Request phải được lịch Trip bao trùm và chưa có phân công hiệu lực.";

                            return res;
                        }
                    }

                    var tripType = isDirect ? directRequest.Type
                        : requests.All(x => x.Type == requests[0].Type) ? requests[0].Type : (int)EN_Trip_Type.Other;
                    // Chỉ chuyến chở mủ đồng bộ; các loại khác dùng mã nội bộ.
                    MReq_Integration_Connection connection = null;
                    if (supplier.SyncEnabled && tripType == (int)EN_Trip_Type.LatexTransport)
                    {
                        if (string.IsNullOrWhiteSpace(supplier.SyncBaseUrl)
                            || string.IsNullOrWhiteSpace(supplier.SyncUsername) || string.IsNullOrWhiteSpace(supplier.SyncPassword))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Supplier chưa cấu hình đủ kết nối đồng bộ.";
                            return res;
                        }
                        connection = new MReq_Integration_Connection
                        {
                            SupplierId = request.SupplierId,
                            BaseUrl = supplier.SyncBaseUrl,
                            Username = supplier.SyncUsername,
                            ProtectedPassword = supplier.SyncPassword
                        };
                    }

                    var code = connection == null ? request.Code?.Trim().ToUpperInvariant() : $"SYNC-{Guid.NewGuid():N}";
                    if (string.IsNullOrWhiteSpace(code))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Vui lòng nhập mã chuyến khi tạo nội bộ.";
                        return res;
                    }

                    if (connection == null && await _context.Trips.AsNoTracking().AnyAsync(x => x.BusinessUnit.SupplierId == request.SupplierId
                        && x.Code == code && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.CODE_ALREADY_EXIST;

                        return res;
                    }

                    // 3. Kiểm lộ trình: được lặp địa điểm, nhưng phải đủ điểm Request và đúng Supplier.
                    var locationIds = locations.Select(x => x.TransportLocationId).Distinct().ToList();
                    var allowedLocationIds = await _context.TransportLocations.AsNoTracking()
                        .Where(x => locationIds.Contains(x.Id) && x.Status != -1 && x.BusinessUnit.Status != -1
                            && x.BusinessUnit.SupplierId == request.SupplierId)
                        .Select(x => x.Id).ToListAsync();
                    var requiredLocationIds = isDirect ? locationIds : await _context.TransportRequests.AsNoTracking()
                        .Where(x => requestIds.Contains(x.Id))
                        .SelectMany(x => x.TransportLocations).Select(x => x.Id).Distinct().ToListAsync();
                    var selectedLocationIds = locationIds.ToHashSet();

                    if (allowedLocationIds.Count != locationIds.Count || requiredLocationIds.Count == 0
                        || requiredLocationIds.Any(x => !selectedLocationIds.Contains(x)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Lộ trình phải thuộc Supplier và bao phủ đủ các địa điểm của Request.";

                        return res;
                    }

                    // 4. Xe/tài xế cùng Supplier; tài xế IsDriver, không ràng buộc chung đơn vị.
                    var allowedVehiclesById = await _context.TransportVehicles.AsNoTracking()
                        .Where(x => vehicleIds.Contains(x.Id) && x.Status != -1 && x.BusinessUnit.Status != -1
                            && x.BusinessUnit.SupplierId == request.SupplierId)
                        .Select(x => new { x.Id, x.BusinessUnitId, x.LicensePlate })
                        .ToDictionaryAsync(x => x.Id);
                    var allowedDriverIds = await _context.Accounts.AsNoTracking()
                        .Where(x => driverIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status != -1 && x.IsDriver)
                        .Select(x => x.Id).ToListAsync();

                    if (allowedVehiclesById.Count != vehicleIds.Count || allowedDriverIds.Count != driverIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 403;
                        res.error.message = "Xe/tài xế không thuộc Supplier hoặc tài khoản không phải tài xế.";

                        return res;
                    }

                    var fromDate = request.FromDate.Value;
                    var toDate = request.ToDate.Value;

                    // Phiếu mượn là ngữ cảnh sử dụng xe, không ràng buộc đơn vị điều phối của Trip.
                    var requestedBorrowingIds = vehicles.Where(x => x.VehicleBorrowingId is > 0)
                        .Select(x => x.VehicleBorrowingId.Value).Distinct().ToList();
                    var borrowings = await _context.VehicleBorrowings.AsNoTracking()
                        .Where(x => vehicleIds.Contains(x.TransportVehicleId)
                            && x.Lender.SupplierId == request.SupplierId && x.Borrower.SupplierId == request.SupplierId
                            && ((x.Status == (short)EN_VehicleBorrowing_Status.Approved && x.ReturnedAt == null)
                                || requestedBorrowingIds.Contains(x.Id)))
                        .Select(x => new
                        {
                            x.Id,
                            x.TransportVehicleId,
                            x.Status,
                            x.ReturnedAt,
                            x.BorrowedAt,
                            x.ExpectedAt,
                            IsOwner = x.TransportVehicle.BusinessUnitId == x.LenderId
                        }).ToListAsync();
                    var borrowingsById = borrowings.ToDictionary(x => x.Id);
                    var unavailableHomeVehicleIds = borrowings
                        .Where(x => x.Status == (short)EN_VehicleBorrowing_Status.Approved && x.ReturnedAt == null
                            && x.BorrowedAt < toDate)
                        .Select(x => x.TransportVehicleId).ToHashSet();
                    foreach (var item in vehicles)
                    {
                        if (item.VehicleBorrowingId is > 0)
                        {
                            if (!borrowingsById.TryGetValue(item.VehicleBorrowingId.Value, out var borrowing)
                                || borrowing.TransportVehicleId != item.TransportVehicleId || !borrowing.IsOwner
                                || borrowing.Status != (short)EN_VehicleBorrowing_Status.Approved || borrowing.ReturnedAt.HasValue
                                || fromDate < borrowing.BorrowedAt || toDate > borrowing.ExpectedAt)
                            {
                                res.result = 0;
                                res.error.code = 400;
                                res.error.message = "Phiếu mượn không còn hiệu lực, không đúng xe hoặc lịch Trip nằm ngoài hạn mượn.";
                                return res;
                            }
                        }
                        else if (unavailableHomeVehicleIds.Contains(item.TransportVehicleId))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Lịch Trip phải kết thúc trước hoặc đúng thời điểm bắt đầu cho mượn khi dùng xe nhà.";
                            return res;
                        }
                    }

                    if (await _context.TransportVehicleTrips.AsNoTracking().AnyAsync(x => x.Status == (short)EN_TransportVehicleTrip_Status.Active
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                        && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1
                        && (vehicleIds.Contains(x.TransportVehicleId) || driverIds.Contains(x.DriverId))
                        && ((x.StartedAt.HasValue && !x.EndedAt.HasValue)
                            || (x.Trip.Status != (short)EN_Trip_Status.Completed && x.Trip.FromDate < toDate && x.Trip.ToDate > fromDate))))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Xe hoặc tài xế đang chạy chuyến chưa kết thúc hoặc đã có lịch bị chồng.";

                        return res;
                    }

                    // 5. Lưu toàn bộ bảng sau khi kiểm tra điều kiện nghiệp vụ.
                    var now = DateTime.Now;
                    var data = new Trip
                    {
                        BusinessUnitId = request.BusinessUnitId,
                        Code = code,
                        Type = tripType,
                        IsDirect = isDirect,
                        Distance = request.Distance,
                        FromDate = fromDate,
                        ToDate = toDate,
                        Status = (short)EN_Trip_Status.Created,
                        CreatedAt = now,
                        CreatedBy = _currentUser.AccountId
                    };

                    if (isDirect)
                    {
                        var requestLocations = allowedLocationIds.Select(id => new TransportLocation { Id = id }).ToList();
                        _context.AttachRange(requestLocations);

                        var implicitRequest = new TransportRequest
                        {
                            BusinessUnitId = request.BusinessUnitId,
                            FromDate = fromDate,
                            ToDate = toDate,
                            Type = directRequest.Type,
                            Remark = directRequest.Remark?.Trim(),
                            Status = (short)EN_TransportRequest_Status.Dispatched,
                            CreatedAt = now,
                            CreatedBy = _currentUser.AccountId,
                            TransportLocations = requestLocations,
                            WeightWater = directRequest.WeightWater,
                            WeightImpurity = directRequest.WeightImpurity
                        };

                        data.TransportRequestTrips.Add(new TransportRequestTrip
                        {
                            TransportRequest = implicitRequest,
                            Status = (short)EN_TransportRequestTrip_Status.Active
                        });
                    }

                    foreach (var item in requests)
                    {
                        item.Status = (short)EN_TransportRequest_Status.Dispatched;
                        item.UpdatedAt = now;
                        item.UpdatedBy = _currentUser.AccountId;

                        data.TransportRequestTrips.Add(new TransportRequestTrip
                        {
                            TransportRequestId = item.Id,
                            Status = (short)EN_TransportRequestTrip_Status.Active
                        });         
                    }

                    foreach (var item in vehicles)
                        data.TransportVehicleTrips.Add(new TransportVehicleTrip
                        {   
                            TransportVehicleId = item.TransportVehicleId,
                            BusinessUnitId = allowedVehiclesById[item.TransportVehicleId].BusinessUnitId,
                            DriverId = item.DriverId,
                            Status = (short)EN_TransportVehicleTrip_Status.Active
                        });

                    foreach (var item in locations)
                        data.TransportTripLocations.Add(new TransportTripLocation
                        {
                            TransportLocationId = item.TransportLocationId,
                            Sort = item.Sort
                        });

                    _context.Trips.Add(data);

                    await _context.SaveChangesAsync();

                    // Cần ID Trip do DB sinh để mở đúng chuyến từ thông báo; vẫn lưu trong cùng transaction.
                    var notificationCount = await _s_Notification.AddForBusiness(vehicles.Select(x => new MReq_Notification_AccountId
                    {
                        AccountId = x.DriverId,
                        Title = "Chuyến: Có phân công mới",
                        Description = $"Bạn được phân công lái xe {allowedVehiclesById[x.TransportVehicleId].LicensePlate}.",
                        ActionUrl = $"/trip/detail?id={data.Id}&supplierId={request.SupplierId}"
                    }).ToList(), request.SupplierId);
                    if (notificationCount > 0)
                    {
                        await _context.SaveChangesAsync();
                    }

                    var response = await Scoped().AsNoTracking().AsSplitQuery()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

                    if (response == null)
                    {
                        await transaction.RollbackAsync();
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;

                        return res;
                    }

                    if (connection != null)
                    {
                        var payload = await Scoped().AsNoTracking().AsSplitQuery().Where(x => x.Id == data.Id)
                            .ProjectTo<MRes_Integration_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                        if (payload == null)
                        {
                            await transaction.RollbackAsync();
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                            return res;
                        }

                        // Mã tạm chỉ lưu nội bộ trong transaction; bên nhận tự cấp mã chính thức.
                        payload.Code = "";

                        // Bên nhận tự kiểm tra khả năng ánh xạ; lỗi nhận phải rollback cả thao tác tạo tại DV.
                        var eventId = Guid.NewGuid();
                        var sent = await _integrationSender.Send(connection, new MReq_Integration_Event
                        {
                            EventId = eventId,
                            EntityId = data.Id,
                            OccurredAt = data.CreatedAt,
                            EntityType = nameof(Trip),
                            EventType = "Created",
                            PayloadVersion = 1,
                            Data = payload
                        });
                        if (sent.result != 1)
                        {
                            await transaction.RollbackAsync();
                            res.result = sent.result;
                            res.error = sent.error;
                            return res;
                        }

                        var ack = sent.data;
                        if (ack == null || ack.EventId != eventId
                            || !int.TryParse(ack.ExternalId, out var externalId) || externalId <= 0
                            || string.IsNullOrWhiteSpace(ack.ExternalType) || string.IsNullOrWhiteSpace(ack.Code))
                        {
                            await transaction.RollbackAsync();
                            res.result = 0;
                            res.error.code = 502;
                            res.error.message = "Hệ thống nhận chưa trả đủ ID, loại bản ghi và mã chuyến theo contract.";
                            return res;
                        }

                        code = ack.Code.Trim();
                        if (await _context.Trips.AsNoTracking().AnyAsync(x => x.Id != data.Id
                            && x.BusinessUnit.SupplierId == request.SupplierId && x.Code == code && x.Status != -1))
                        {
                            await transaction.RollbackAsync();
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = MessageErrorConstants.CODE_ALREADY_EXIST;
                            return res;
                        }

                        data.Code = code;
                        data.ExternalId = externalId;
                        data.ExternalType = ack.ExternalType.Trim();
                        // Chỉ lưu lịch sử Created đã được đích xác nhận, cùng transaction với liên kết Trip.
                        _context.IntegrationOutboxes.Add(new IntegrationOutbox
                        {
                            EventId = eventId,
                            SupplierId = request.SupplierId,
                            EntityType = nameof(Trip),
                            EntityId = data.Id,
                            EventType = "Created",
                            Payload = JsonConvert.SerializeObject(payload),
                            PayloadVersion = 1,
                            Status = (short)EN_IntegrationOutbox_Status.Sent,
                            AttemptCount = 1,
                            CreatedAt = data.CreatedAt,
                            SentAt = DateTime.Now
                        });
                        await _context.SaveChangesAsync();
                        response.Code = data.Code;
                        response.ExternalId = data.ExternalId;
                        response.ExternalType = data.ExternalType;
                        integrationEventId = eventId;
                    }
                    await transaction.CommitAsync();

                    res.data = response;
                    res.result = 1;
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                    if (integrationEventId.HasValue)
                        res.data2nd = new
                        {
                            EventId = integrationEventId.Value,
                            Result = 1,
                            Message = "Đã đồng bộ Trip thành công."
                        };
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

        /// <summary>Chỉ sửa lịch, xe/tài xế và Sort khi Created; giữ Request, các lượt điểm và lịch sử phân công.</summary>
        public async Task<ResponseData<MRes_Trip>> Update(MReq_Trip_Update request)
        {
            var res = new ResponseData<MRes_Trip>();
            Guid? integrationEventId = null;
            var syncEnabled = false;

            try
            {
                if (request == null || request.Id <= 0 || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate >= request.ToDate)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;

                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);

                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;

                    return res;
                }

                List<MReq_Trip_Vehicle> vehicles = [];
                List<MReq_Trip_LocationSort> locations = [];

                if (!string.IsNullOrWhiteSpace(request.TransportVehicleTrips))
                    vehicles = JsonConvert.DeserializeObject<List<MReq_Trip_Vehicle>>(request.TransportVehicleTrips) ?? [];

                if (!string.IsNullOrWhiteSpace(request.TransportTripLocations))
                    locations = JsonConvert.DeserializeObject<List<MReq_Trip_LocationSort>>(request.TransportTripLocations) ?? [];

                if (vehicles.Count == 0 || locations.Count == 0 || vehicles.Any(x => x == null) || locations.Any(x => x == null))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Phải truyền đầy đủ xe/tài xế và thứ tự các lượt điểm sau cập nhật.";

                    return res;
                }

                var vehicleIds = vehicles.Select(x => x.TransportVehicleId).ToList();
                var driverIds = vehicles.Select(x => x.DriverId).ToList();

                if (vehicleIds.Distinct().Count() != vehicleIds.Count || driverIds.Distinct().Count() != driverIds.Count
                    || locations.Select(x => x.Id).Distinct().Count() != locations.Count
                    || locations.Select(x => x.Sort).Distinct().Count() != locations.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không được trùng xe, tài xế, ID lượt điểm hoặc Sort.";

                    return res;
                }

                syncEnabled = await _context.Suppliers.AsNoTracking()
                    .Where(x => x.Id == request.SupplierId).Select(x => x.SyncEnabled).FirstOrDefaultAsync();
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    if (await _context.VehicleHandovers.AsNoTracking()
                        .AnyAsync(x => vehicleIds.Contains(x.TransportVehicleId)
                            && x.Status == (short)EN_VehicleHandover_Status.Pending))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Xe đang chờ nhận bàn giao, không được phân công Trip.";
                        return res;
                    }

                    var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id && x.BusinessUnit.SupplierId == request.SupplierId);

                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;

                        return res;
                    }

                    var assignments = await _context.TransportVehicleTrips
                        .Where(x => x.TripId == data.Id && x.Status == (short)EN_TransportVehicleTrip_Status.Active).ToListAsync();

                    if (data.Status != (short)EN_Trip_Status.Created || assignments.Count == 0
                        || assignments.Any(x => x.StartedAt.HasValue || x.EndedAt.HasValue))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Chỉ được sửa Trip mới tạo, chưa có xe di chuyển.";

                        return res;
                    }

                    // 1. Trip thường bao trùm lịch Request; Trip trực tiếp đồng bộ lịch Request ngầm khi lưu.
                    TransportRequest implicitRequest = null;

                    if (data.IsDirect)
                    {
                        var implicitRequests = await _context.TransportRequestTrips
                            .Where(x => x.TripId == data.Id && x.Status == (short)EN_TransportRequestTrip_Status.Active)
                            .Select(x => x.TransportRequest).ToListAsync();

                        if (implicitRequests.Count != 1
                            || implicitRequests[0].BusinessUnitId != data.BusinessUnitId
                            || implicitRequests[0].Type != data.Type
                            || implicitRequests[0].Status != (short)EN_TransportRequest_Status.Dispatched)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Trip trực tiếp phải có đúng một Request ngầm cùng đơn vị, loại và đang được điều phối.";

                            return res;
                        }

                        implicitRequest = implicitRequests[0];
                    }
                    else
                    {
                        var requestSchedules = await _context.TransportRequestTrips.AsNoTracking()
                            .Where(x => x.TripId == data.Id && x.Status == (short)EN_TransportRequestTrip_Status.Active)
                            .Select(x => new { x.TransportRequestId, x.TransportRequest.FromDate, x.TransportRequest.ToDate }).ToListAsync();

                        if (requestSchedules.Count == 0
                            || requestSchedules.Any(x => !x.ToDate.HasValue
                            || request.FromDate > x.FromDate || request.ToDate < x.ToDate))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Lịch Trip phải bao trùm toàn bộ Request đã ghép.";

                            return res;
                        }
                    }

                    var route = await _context.TransportTripLocations.Where(x => x.TripId == data.Id).ToListAsync();
                    var sortsById = locations.ToDictionary(x => x.Id, x => x.Sort);

                    if (route.Count == 0 || route.Count != locations.Count || route.Any(x => !sortsById.ContainsKey(x.Id)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Chỉ được đổi Sort của đầy đủ các lượt điểm hiện có, không thêm/xóa/đổi điểm.";

                        return res;
                    }

                    // 2. Kiểm xe/tài xế cùng Supplier theo tập, không ràng buộc chung đơn vị.
                    var allowedVehiclesById = await _context.TransportVehicles.AsNoTracking()
                        .Where(x => vehicleIds.Contains(x.Id) && x.Status != -1 && x.BusinessUnit.Status != -1
                            && x.BusinessUnit.SupplierId == request.SupplierId)
                        .Select(x => new { x.Id, x.BusinessUnitId, x.LicensePlate })
                        .ToDictionaryAsync(x => x.Id);
                    var allowedDriverIds = await _context.Accounts.AsNoTracking()
                        .Where(x => driverIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status != -1 && x.IsDriver)
                        .Select(x => x.Id).ToListAsync();

                    if (allowedVehiclesById.Count != vehicleIds.Count || allowedDriverIds.Count != driverIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 403;
                        res.error.message = "Xe/tài xế không thuộc Supplier hoặc tài khoản không phải tài xế.";

                        return res;
                    }

                    var from = request.FromDate.Value;
                    var to = request.ToDate.Value;

                    // Phiếu mượn là ngữ cảnh sử dụng xe, không ràng buộc đơn vị điều phối của Trip.
                    var requestedBorrowingIds = vehicles.Where(x => x.VehicleBorrowingId is > 0)
                        .Select(x => x.VehicleBorrowingId.Value).Distinct().ToList();
                    var borrowings = await _context.VehicleBorrowings.AsNoTracking()
                        .Where(x => vehicleIds.Contains(x.TransportVehicleId)
                            && x.Lender.SupplierId == request.SupplierId && x.Borrower.SupplierId == request.SupplierId
                            && ((x.Status == (short)EN_VehicleBorrowing_Status.Approved && x.ReturnedAt == null)
                                || requestedBorrowingIds.Contains(x.Id)))
                        .Select(x => new
                        {
                            x.Id,
                            x.TransportVehicleId,
                            x.Status,
                            x.ReturnedAt,
                            x.BorrowedAt,
                            x.ExpectedAt,
                            IsOwner = x.TransportVehicle.BusinessUnitId == x.LenderId
                        }).ToListAsync();
                    var borrowingsById = borrowings.ToDictionary(x => x.Id);
                    var unavailableHomeVehicleIds = borrowings
                        .Where(x => x.Status == (short)EN_VehicleBorrowing_Status.Approved && x.ReturnedAt == null
                            && x.BorrowedAt < to)
                        .Select(x => x.TransportVehicleId).ToHashSet();
                    foreach (var item in vehicles)
                    {
                        if (item.VehicleBorrowingId is > 0)
                        {
                            if (!borrowingsById.TryGetValue(item.VehicleBorrowingId.Value, out var borrowing)
                                || borrowing.TransportVehicleId != item.TransportVehicleId || !borrowing.IsOwner
                                || borrowing.Status != (short)EN_VehicleBorrowing_Status.Approved || borrowing.ReturnedAt.HasValue
                                || from < borrowing.BorrowedAt || to > borrowing.ExpectedAt)
                            {
                                res.result = 0;
                                res.error.code = 400;
                                res.error.message = "Phiếu mượn không còn hiệu lực, không đúng xe hoặc lịch Trip nằm ngoài hạn mượn.";
                                return res;
                            }
                        }
                        else if (unavailableHomeVehicleIds.Contains(item.TransportVehicleId))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Lịch Trip phải kết thúc trước hoặc đúng thời điểm bắt đầu cho mượn khi dùng xe nhà.";
                            return res;
                        }
                    }

                    if (await _context.TransportVehicleTrips.AsNoTracking().AnyAsync(x => x.TripId != data.Id
                        && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                        && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1
                        && (vehicleIds.Contains(x.TransportVehicleId) || driverIds.Contains(x.DriverId))
                        && ((x.StartedAt.HasValue && !x.EndedAt.HasValue)
                            || (x.Trip.Status != (short)EN_Trip_Status.Completed && x.Trip.FromDate < to && x.Trip.ToDate > from))))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Xe hoặc tài xế đang chạy chuyến chưa kết thúc hoặc đã có lịch bị chồng.";

                        return res;
                    }

                    // 3. Giữ ID/đơn vị chủ xe của cặp không đổi; chỉ chụp đơn vị cho phân công mới.
                    var selectedPairs = vehicles.Select(x => (x.TransportVehicleId, x.DriverId)).ToHashSet();
                    var existingPairs = assignments.Select(x => (x.TransportVehicleId, x.DriverId)).ToHashSet();
                    var removedAssignments = assignments.Where(x => !selectedPairs.Contains((x.TransportVehicleId, x.DriverId))).ToList();
                    var scheduleChanged = data.FromDate != from || data.ToDate != to;
                    var routeChanged = !route.OrderBy(x => x.Sort).Select(x => x.Id)
                        .SequenceEqual(locations.OrderBy(x => x.Sort).Select(x => x.Id));
                    var actionUrl = $"/trip/detail?id={data.Id}&supplierId={request.SupplierId}";
                    List<MReq_Notification_AccountId> notifications = [];

                    if (removedAssignments.Count > 0)
                    {
                        var removedVehicleIds = removedAssignments.Select(x => x.TransportVehicleId).Distinct().ToList();
                        var removedVehiclePlates = await _context.TransportVehicles.AsNoTracking()
                            .Where(x => removedVehicleIds.Contains(x.Id))
                            .Select(x => new { x.Id, x.LicensePlate }).ToDictionaryAsync(x => x.Id, x => x.LicensePlate);
                        notifications.AddRange(removedAssignments.Select(x => new MReq_Notification_AccountId
                        {
                            AccountId = x.DriverId,
                            Title = "Chuyến: Đã gỡ phân công",
                            Description = $"Phân công lái xe {removedVehiclePlates[x.TransportVehicleId]} của bạn đã được gỡ.",
                            ActionUrl = actionUrl
                        }));
                    }

                    foreach (var item in assignments)
                        if (!selectedPairs.Contains((item.TransportVehicleId, item.DriverId)))
                            item.Status = (short)EN_TransportVehicleTrip_Status.Cancelled;

                    List<TransportVehicleTrip> additions = [];

                    foreach (var item in vehicles)
                        if (!existingPairs.Contains((item.TransportVehicleId, item.DriverId)))
                            additions.Add(new TransportVehicleTrip
                            {
                                TripId = data.Id,
                                TransportVehicleId = item.TransportVehicleId,
                                BusinessUnitId = allowedVehiclesById[item.TransportVehicleId].BusinessUnitId,
                                DriverId = item.DriverId,
                                Status = (short)EN_TransportVehicleTrip_Status.Active
                            });

                    _context.TransportVehicleTrips.AddRange(additions);

                    notifications.AddRange(additions.Select(x => new MReq_Notification_AccountId
                    {
                        AccountId = x.DriverId,
                        Title = "Chuyến: Có phân công mới",
                        Description = $"Bạn được phân công lái xe {allowedVehiclesById[x.TransportVehicleId].LicensePlate}.",
                        ActionUrl = actionUrl
                    }));
                    if (scheduleChanged || routeChanged)
                    {
                        notifications.AddRange(assignments.Where(x => selectedPairs.Contains((x.TransportVehicleId, x.DriverId)))
                            .Select(x => new MReq_Notification_AccountId
                            {
                                AccountId = x.DriverId,
                                Title = "Chuyến: Lịch/lộ trình đã thay đổi",
                                Description = $"Chuyến có xe {allowedVehiclesById[x.TransportVehicleId].LicensePlate} đã thay đổi lịch hoặc lộ trình.",
                                ActionUrl = actionUrl
                            }));
                    }

                    await _s_Notification.AddForBusiness(notifications, request.SupplierId);

                    foreach (var item in route)
                        item.Sort = sortsById[item.Id];

                    var now = DateTime.Now;
                    data.FromDate = from;
                    data.ToDate = to;
                    data.UpdatedAt = now;
                    data.UpdatedBy = _currentUser.AccountId;

                    if (implicitRequest != null)
                    {
                        implicitRequest.FromDate = from;
                        implicitRequest.ToDate = to;
                        implicitRequest.UpdatedAt = now;
                        implicitRequest.UpdatedBy = _currentUser.AccountId;
                    }

                    await _context.SaveChangesAsync();

                    var response = await Scoped().AsNoTracking().AsSplitQuery()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

                    if (response == null)
                    {
                        await transaction.RollbackAsync();
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;

                        return res;
                    }

                    if (data.Type == (int)EN_Trip_Type.LatexTransport)
                    {
                        // Ghi snapshot Updated trong cùng transaction với thay đổi nghiệp vụ.
                        var payload = await Scoped().AsNoTracking().AsSplitQuery()
                            .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                            .ProjectTo<MRes_Integration_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                        if (payload == null)
                        {
                            await transaction.RollbackAsync();
                            res.data = null;
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                            return res;
                        }

                        var queued = _s_IntegrationOutbox.Create(new MReq_IntegrationOutbox_Create
                        {
                            SupplierId = request.SupplierId,
                            EntityId = data.Id,
                            EntityType = nameof(Trip),
                            EventType = "Updated",
                            JsonData = JsonConvert.SerializeObject(payload)
                        });
                        if (queued.result != 1)
                        {
                            await transaction.RollbackAsync();
                            res.data = null;
                            res.result = queued.result;
                            res.error = queued.error;
                            return res;
                        }
                        integrationEventId = queued.data;
                        await _context.SaveChangesAsync();
                    }

                    await transaction.CommitAsync();

                    res.data = response;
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

            // Chuyến đã được cập nhật và transaction đã kết thúc; lỗi gọi API đồng bộ không hoàn tác cập nhật chuyến.
            if (res.result == 1 && integrationEventId.HasValue)
            {
                if (!syncEnabled)
                {
                    res.data2nd = new
                    {
                        EventId = integrationEventId.Value,
                        Result = 0,
                        Status = (short)EN_IntegrationOutbox_Status.Pending,
                        Message = "Đã giữ sự kiện chờ gửi; Supplier đang tắt đồng bộ."
                    };

                    return res;
                }

                try
                {
                    var outbox = _context.IntegrationOutboxes.Local
                        .FirstOrDefault(x => x.EventId == integrationEventId.Value && x.SupplierId == request.SupplierId);
                    if (outbox == null || outbox.Id <= 0)
                        throw new InvalidOperationException("Không tìm thấy sự kiện đồng bộ vừa tạo.");

                    var sent = await _s_IntegrationOutbox.SendPending(new MReq_IntegrationOutbox_SendPending
                    {
                        SupplierId = request.SupplierId,
                        SequenceIds = outbox.Id.ToString()
                    });

                    res.data2nd = new
                    {
                        EventId = integrationEventId.Value,
                        Result = sent.result,
                        Status = sent.data?.Results.FirstOrDefault()?.Status,
                        Message = sent.error.message
                    };
                }
                catch
                {
                    res.data2nd = new
                    {
                        EventId = integrationEventId.Value,
                        Result = -1,
                        Message = "Trip đã cập nhật; sự kiện đồng bộ được giữ để gửi lại."
                    };
                }
            }
            return res;
        }

        /// <summary>Hủy Trip chưa chạy, giữ lịch sử và lưu Outbox hủy phiếu đích; gửi sau commit.</summary>
        public async Task<ResponseData<int>> Cancel(int id, int supplierId)
        {
            var res = new ResponseData<int>();
            Guid? integrationEventId = null;
            var syncEnabled = false;

            try
            {
                if (id <= 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;

                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, supplierId);

                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;

                    return res;
                }

                syncEnabled = await _context.Suppliers.AsNoTracking()
                    .Where(x => x.Id == supplierId).Select(x => x.SyncEnabled).FirstOrDefaultAsync();

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var data = await Scoped().FirstOrDefaultAsync(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId);

                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;

                        return res;
                    }

                    var assignments = await _context.TransportVehicleTrips
                        .Where(x => x.TripId == id && x.Status == (short)EN_TransportVehicleTrip_Status.Active).ToListAsync();

                    if (data.Status != (short)EN_Trip_Status.Created || assignments.Count == 0
                        || assignments.Any(x => x.StartedAt.HasValue || x.EndedAt.HasValue))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Chỉ được hủy Trip mới tạo, chưa có xe di chuyển.";

                        return res;
                    }

                    var links = await _context.TransportRequestTrips
                        .Where(x => x.TripId == id && x.Status == (short)EN_TransportRequestTrip_Status.Active).ToListAsync();

                    if (links.Count == 0 || (data.IsDirect && links.Count != 1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không có phân công Request còn hiệu lực để hủy.";

                        return res;
                    }

                    var requestIds = links.Select(x => x.TransportRequestId).Distinct().ToList();
                    var requests = await _context.TransportRequests
                        .Where(x => requestIds.Contains(x.Id) && x.BusinessUnit.SupplierId == supplierId
                            && x.Status == (short)EN_TransportRequest_Status.Dispatched).ToListAsync();

                    if (requests.Count != requestIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Request liên quan không thuộc Supplier hoặc không còn ở trạng thái đã điều phối.";

                        return res;
                    }

                    var now = DateTime.Now;
                    data.Status = (short)EN_Trip_Status.Cancelled;
                    data.UpdatedAt = now;
                    data.UpdatedBy = _currentUser.AccountId;

                    foreach (var item in links)
                        item.Status = (short)EN_TransportRequestTrip_Status.Cancelled;

                    foreach (var item in assignments)
                        item.Status = (short)EN_TransportVehicleTrip_Status.Cancelled;

                    foreach (var item in requests)
                    {
                        item.Status = data.IsDirect
                            ? (short)EN_TransportRequest_Status.Cancelled
                            : (short)EN_TransportRequest_Status.PendingDispatch;
                        item.UpdatedAt = now;
                        item.UpdatedBy = _currentUser.AccountId;
                    }

                    var recipientIds = assignments.Select(x => x.DriverId).Append(data.CreatedBy).Distinct().ToList();
                    await _s_Notification.AddForBusiness(recipientIds.Select(accountId => new MReq_Notification_AccountId
                    {
                        AccountId = accountId,
                        Title = "Chuyến: Chuyến đã bị hủy",
                        Description = "Chuyến đã bị hủy. Xem chi tiết để biết thêm thông tin.",
                        ActionUrl = $"/trip/detail?id={data.Id}&supplierId={supplierId}"
                    }).ToList(), supplierId);

                    if (data.Type == (int)EN_Trip_Type.LatexTransport)
                    {
                        var queued = _s_IntegrationOutbox.Create(new MReq_IntegrationOutbox_Create
                        {
                            SupplierId = supplierId,
                            EntityId = data.Id,
                            EntityType = nameof(Trip),
                            EventType = "Cancelled",
                            JsonData = JsonConvert.SerializeObject(new { data.Id, data.ExternalId, data.ExternalType })
                        });
                        if (queued.result != 1)
                        {
                            await transaction.RollbackAsync();
                            res.result = queued.result;
                            res.error = queued.error;
                            return res;
                        }
                        integrationEventId = queued.data;
                    }

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    res.data = data.Id;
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

            // DV đã hủy và lưu sự kiện; lỗi gửi sang đích được giữ trong Outbox để gửi lại.
            if (res.result == 1 && integrationEventId.HasValue)
            {
                if (!syncEnabled)
                {
                    res.data2nd = new
                    {
                        EventId = integrationEventId.Value,
                        Result = 0,
                        Status = (short)EN_IntegrationOutbox_Status.Pending,
                        Message = "Đã giữ sự kiện chờ gửi; Supplier đang tắt đồng bộ."
                    };
                    return res;
                }

                try
                {
                    var outbox = _context.IntegrationOutboxes.Local
                        .FirstOrDefault(x => x.EventId == integrationEventId.Value && x.SupplierId == supplierId);
                    if (outbox == null || outbox.Id <= 0)
                        throw new InvalidOperationException("Không tìm thấy sự kiện đồng bộ vừa tạo.");

                    var sent = await _s_IntegrationOutbox.SendPending(new MReq_IntegrationOutbox_SendPending
                    {
                        SupplierId = supplierId,
                        SequenceIds = outbox.Id.ToString()
                    });
                    res.data2nd = new
                    {
                        EventId = integrationEventId.Value,
                        Result = sent.result,
                        Status = sent.data?.Results.FirstOrDefault()?.Status,
                        Message = sent.error.message
                    };
                }
                catch
                {
                    res.data2nd = new
                    {
                        EventId = integrationEventId.Value,
                        Result = -1,
                        Message = "Trip đã hủy; sự kiện đồng bộ được giữ để gửi lại."
                    };
                }
            }
            return res;
        }

        /// <summary>Hủy Trip đang sự cố, nhả mọi xe và đóng báo cáo mở; CUS phải quản lý đơn vị điều phối.</summary>
        public async Task<ResponseData<int>> CancelByIncident(MReq_Trip_CancelByIncident request)
        {
            var res = new ResponseData<int>();
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.ResolutionRemark))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn Trip và nhập lý do hủy do sự cố.";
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

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id
                        && x.BusinessUnit.SupplierId == request.SupplierId);
                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (_currentUser.AccountType != EN_Account_Type.ADM
                        && !await _context.AccountBusinessUnitManagements.AsNoTracking().AnyAsync(x => x.BusinessUnitId == data.BusinessUnitId
                            && x.AccountBusinessUnit.AccountId == _currentUser.AccountId
                            && x.AccountBusinessUnit.BusinessUnit.SupplierId == request.SupplierId
                            && x.AccountBusinessUnit.BusinessUnit.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 403;
                        res.error.message = "Chỉ ADM hoặc tài khoản quản lý đơn vị điều phối được hủy Trip do sự cố.";
                        return res;
                    }
                    if (data.Status == (short)EN_Trip_Status.Cancelled
                        && await _context.TransportIncidentReports.AsNoTracking().AnyAsync(x => x.TransportVehicleTrip.TripId == data.Id
                            && x.Status == (short)EN_TransportIncidentReport_Status.Resolved))
                    {
                        await transaction.CommitAsync();
                        res.data = data.Id;
                        res.result = 1;
                        res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                        return res;
                    }
                    if (data.Status != (short)EN_Trip_Status.Incident)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Chỉ được hủy do sự cố khi Trip đang Incident.";
                        return res;
                    }

                    var assignments = await _context.TransportVehicleTrips
                        .Where(x => x.TripId == data.Id && x.Status == (short)EN_TransportVehicleTrip_Status.Active).ToListAsync();
                    var links = await _context.TransportRequestTrips
                        .Where(x => x.TripId == data.Id && x.Status == (short)EN_TransportRequestTrip_Status.Active).ToListAsync();
                    if (assignments.Count == 0 || links.Count == 0 || (data.IsDirect && links.Count != 1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Trip thiếu phân công xe hoặc Request còn hiệu lực.";
                        return res;
                    }
                    var requestIds = links.Select(x => x.TransportRequestId).Distinct().ToList();
                    var requests = await _context.TransportRequests.Where(x => requestIds.Contains(x.Id)
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1
                        && (x.Status == (short)EN_TransportRequest_Status.Dispatched
                            || x.Status == (short)EN_TransportRequest_Status.InProgress
                            || x.Status == (short)EN_TransportRequest_Status.Completed)).ToListAsync();
                    var reports = await _context.TransportIncidentReports.Where(x => x.TransportVehicleTrip.TripId == data.Id
                        && x.Status == (short)EN_TransportIncidentReport_Status.Created).ToListAsync();
                    if (requests.Count != requestIds.Count || reports.Count == 0)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Request không còn đủ điều kiện hoặc Trip không có báo cáo sự cố đang mở.";
                        return res;
                    }

                    var now = DateTime.Now;
                    data.Status = (short)EN_Trip_Status.Cancelled;
                    data.UpdatedAt = now;
                    data.UpdatedBy = _currentUser.AccountId;
                    foreach (var item in assignments)
                    {
                        item.Status = (short)EN_TransportVehicleTrip_Status.Cancelled;
                        if (item.StartedAt.HasValue && !item.EndedAt.HasValue)
                            item.EndedAt = now;
                    }
                    foreach (var item in links)
                        item.Status = (short)EN_TransportRequestTrip_Status.Cancelled;
                    foreach (var item in requests)
                    {
                        if (!data.IsDirect && item.Status == (short)EN_TransportRequest_Status.Completed)
                            continue;
                        item.Status = data.IsDirect ? (short)EN_TransportRequest_Status.Cancelled : (short)EN_TransportRequest_Status.PendingDispatch;
                        item.UpdatedAt = now;
                        item.UpdatedBy = _currentUser.AccountId;
                    }
                    foreach (var item in reports)
                    {
                        item.Status = (short)EN_TransportIncidentReport_Status.Resolved;
                        item.ResolutionRemark = request.ResolutionRemark.Trim();
                        item.UpdatedAt = now;
                        item.UpdatedBy = _currentUser.AccountId;
                    }

                    var incidentAssignmentId = reports.OrderBy(x => x.Id).First().TransportVehicleTripId;
                    var incidentVehiclePlate = await _context.TransportVehicleTrips.AsNoTracking()
                        .Where(x => x.Id == incidentAssignmentId)
                        .Select(x => x.TransportVehicle.LicensePlate).FirstAsync();
                    var recipientIds = assignments.Select(x => x.DriverId).Append(data.CreatedBy).Distinct().ToList();
                    await _s_Notification.AddForBusiness(recipientIds.Select(accountId => new MReq_Notification_AccountId
                    {
                        AccountId = accountId,
                        Title = "Sự cố: Chuyến đã bị hủy",
                        Description = $"Chuyến có xe {incidentVehiclePlate} đã bị hủy do sự cố.",
                        ActionUrl = $"/trip/detail?id={data.Id}&supplierId={request.SupplierId}"
                    }).ToList(), request.SupplierId);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = data.Id;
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

        /// <summary>Lấy Trip trong Supplier được phép, gồm phân công còn hiệu lực, phiếu cân từng phân công và toàn bộ lộ trình.</summary>
        public async Task<ResponseData<MRes_Trip>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_Trip>();

            try
            {
                if (id <= 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;

                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, supplierId);

                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;

                    return res;
                }

                // Đơn vị đã xóa vẫn được hiển thị trong chuyến đã kết thúc.
                var data = await Scoped(includeHistory: true).AsNoTracking().AsSplitQuery()
                    .Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_Trip>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();

                if (data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;

                    return res;
                }

                var assignmentIds = data.TransportVehicleTripObjs.Select(x => x.Id).ToList();

                if (assignmentIds.Count > 0)
                {
                    var weightTickets = await _context.WeightTickets
                        .AsNoTracking()
                        .AsSplitQuery()
                        .Where(x => x.SupplierId == supplierId
                            && x.TransportVehicleTrip.TripId == id
                            && assignmentIds.Contains(x.TransportVehicleTripId)
                            && x.Status != -1)
                        .OrderByDescending(x => x.WeighingDate)
                        .ThenByDescending(x => x.Id)
                        .ProjectTo<MRes_WeightTicket>(_mapper.ConfigurationProvider)
                        .ToListAsync();

                    var ticketsByAssignment = weightTickets.ToLookup(x => x.TransportVehicleTripId);

                    foreach (var assignment in data.TransportVehicleTripObjs)
                    {
                        assignment.WeightTicketObjs = ticketsByAssignment[assignment.Id].ToList();
                    }
                }

                res.data = data;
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

        /// <summary>Lọc Supplier, đơn vị điều chuyến và lịch giao với khoảng ngày; trả toàn bộ sau lọc.</summary>
        public async Task<ResponseData<List<MRes_Trip>>> GetListByFullParam(MReq_Trip_FullParam request)
        {
            var res = new ResponseData<List<MRes_Trip>>();

            try
            {
                if (request == null || (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate))
                {
                    res.error.code = 400;
                    res.error.message = "Dữ liệu lọc không hợp lệ; ngày bắt đầu không được sau ngày kết thúc.";

                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);

                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;

                    return res;
                }

                List<int> businessUnitIds = [];

                if (!string.IsNullOrWhiteSpace(request.BusinessUnitIds))
                    businessUnitIds = JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];

                if (businessUnitIds.Count == 0)
                {
                    res.result = 1;
                    res.data = [];

                    return res;
                }

                var query = Scoped(includeHistory: true).AsNoTracking().AsSplitQuery()
                    .Where(x => x.BusinessUnit.SupplierId == request.SupplierId && businessUnitIds.Contains(x.BusinessUnitId));

                if (request.FromDate.HasValue)
                {
                    var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.ToDate > from);
                }

                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var until = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.FromDate < until);
                }
                query = query.Where(x => x.Status != -1);

                if (request.Id is > 0)
                    query = query.Where(x => x.Id == request.Id.Value);

                if (request.DriverId is > 0)
                    query = query.Where(x => x.TransportVehicleTrips
                        .Any(v => v.DriverId == request.DriverId.Value && v.Status == 1));

                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(short.Parse).ToList();
                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (request.Type.HasValue)
                    query = query.Where(x => x.Type == request.Type.Value);

                if (!string.IsNullOrWhiteSpace(request.Code))
                {
                    var code = request.Code.Trim().ToUpperInvariant();
                    query = query.Where(x => x.Code == code);
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    foreach (var text in request.SearchText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Distinct())
                    {
                        query = query.Where(x => x.Code.Contains(text) || x.BusinessUnit.Name.Contains(text)
                            || x.TransportVehicleTrips.Any(v => v.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && (v.TransportVehicle.Code.Contains(text) || v.TransportVehicle.LicensePlate.Contains(text)
                                    || v.Driver.LastName.Contains(text) || v.Driver.FirstName.Contains(text)
                                    || v.Driver.Phone.Contains(text)))
                            || x.TransportTripLocations.Any(l => l.TransportLocation.Name.Contains(text)));
                    }
                }

                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_Trip>(_mapper.ConfigurationProvider).ToListAsync();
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
