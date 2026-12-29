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
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportVehicle
    {
        Task<ResponseData<MRes_TransportVehicle>> Create(MReq_TransportVehicle request);
        Task<ResponseData<MRes_TransportVehicle>> Update(MReq_TransportVehicle request);
        Task<ResponseData<MRes_TransportVehicle>> UpdateInspection(MReq_TransportVehicle_Inspection request);
        Task<ResponseData<MRes_TransportVehicle>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_TransportVehicle>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_TransportVehicle>>> GetListByFullParam(MReq_TransportVehicle_FullParam request);
    }

    public class S_TransportVehicle : IS_TransportVehicle
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;
        private readonly IS_IntegrationOutbox _s_IntegrationOutbox;
        private readonly ILogger<S_TransportVehicle> _logger;

        public S_TransportVehicle(MainDbContext context, ICurrentUser currentUser, IMapper mapper,
            IS_IntegrationOutbox integrationOutbox, ILogger<S_TransportVehicle> logger)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
            _s_IntegrationOutbox = integrationOutbox;
            _logger = logger;
        }

        private IQueryable<TransportVehicle> Scoped()
        {
            return _context.TransportVehicles
                .Where(x => x.BusinessUnit.Status != -1
                    && (_currentUser.AccountType == EN_Account_Type.ADM || x.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo xe hoạt động; mã và biển số có thể trống, nếu nhập phải không trùng trong Supplier.</summary>
        public async Task<ResponseData<MRes_TransportVehicle>> Create(MReq_TransportVehicle request)
        {
            var res = new ResponseData<MRes_TransportVehicle>();
            Guid? integrationEventId = null;
            var syncEnabled = false;
            try
            {
                if (request == null)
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

                request.Code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
                request.LicensePlate = string.IsNullOrWhiteSpace(request.LicensePlate) ? null : request.LicensePlate.Trim().ToUpperInvariant();

                if (!await _context.BusinessUnits.AsNoTracking().AnyAsync(x => x.Id == request.BusinessUnitId
                    && x.SupplierId == request.SupplierId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }

                if (request.DriverId.HasValue && !await _context.Accounts.AsNoTracking().AnyAsync(x => x.Id == request.DriverId.Value
                    && x.SupplierId == request.SupplierId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = "Tài xế không thuộc phạm vi Supplier được phép sử dụng.";
                    return res;
                }

                if (request.Code != null && await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.BusinessUnit.SupplierId == request.SupplierId
                    && x.Status != -1 && x.Code == request.Code))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.CODE_ALREADY_EXIST;
                    return res;
                }

                if (request.LicensePlate != null && await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.BusinessUnit.SupplierId == request.SupplierId
                    && x.Status != -1 && x.LicensePlate == request.LicensePlate))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Biển số xe đã tồn tại trong Supplier.";
                    return res;
                }

                var data = new TransportVehicle
                {
                    BusinessUnitId = request.BusinessUnitId,
                    DriverId = request.DriverId,
                    Code = request.Code,
                    LicensePlate = request.LicensePlate,
                    Type = request.Type,
                    TypeCar = request.TypeCar?.Trim(),
                    VehicleTonnage = request.VehicleTonnage,
                    VehicleWeight = request.VehicleWeight,
                    Odometer = request.Odometer,
                    FuelConsumption = request.FuelConsumption,
                    ImageUrl = request.ImageUrl?.Trim(),
                    ImageList = request.ImageList,
                    Remark = request.Remark?.Trim(),
                    Sort = request.Sort,
                    Status = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };
                syncEnabled = await _context.Suppliers.AsNoTracking()
                    .Where(x => x.Id == request.SupplierId).Select(x => x.SyncEnabled).FirstOrDefaultAsync();
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.TransportVehicles.Add(data);
                    await _context.SaveChangesAsync();

                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_TransportVehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    // Luôn ghi sự kiện, kể cả khi Supplier đang tắt đồng bộ, để có thể gửi bù sau khi bật lại.
                    var payload = await Scoped().AsNoTracking().Where(x => x.Id == data.Id)
                        .ProjectTo<MRes_Integration_Vehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (payload == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    var queued = _s_IntegrationOutbox.Create(new MReq_IntegrationOutbox_Create
                    {
                        SupplierId = request.SupplierId,
                        EntityId = data.Id,
                        EntityType = nameof(TransportVehicle),
                        JsonData = JsonConvert.SerializeObject(payload)
                    });
                    if (queued.result != 1)
                    {
                        await transaction.RollbackAsync();
                        res.result = queued.result;
                        res.error = queued.error;
                        return res;
                    }
                    integrationEventId = queued.data;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }

                res.result = 1;
                res.error.code = 201;
                res.error.message = MessageErrorConstants.CREATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            // Xe đã được lưu và transaction đã kết thúc; lỗi gọi API đồng bộ không làm mất xe đã tạo.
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
                        Message = "Xe đã lưu; sự kiện đồng bộ được giữ để gửi lại."
                    };
                }
            }
            return res;
        }

        /// <summary>Cập nhật thông tin xe, giữ ODO; cho gán tài xế khi chưa có hoặc gỡ về null, đổi đơn vị/đổi trực tiếp tài xế phải qua bàn giao.</summary>
        public async Task<ResponseData<MRes_TransportVehicle>> Update(MReq_TransportVehicle request)
        {
            var res = new ResponseData<MRes_TransportVehicle>();
            Guid? integrationEventId = null;
            var syncEnabled = false;
            try
            {
                if (request == null || request.Id <= 0)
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

                syncEnabled = await _context.Suppliers.AsNoTracking()
                    .Where(x => x.Id == request.SupplierId).Select(x => x.SyncEnabled).FirstOrDefaultAsync();
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    if (await _context.VehicleHandovers.AsNoTracking()
                        .AnyAsync(x => x.TransportVehicleId == request.Id
                            && x.HandoverUnit.SupplierId == request.SupplierId
                            && x.Status == (short)EN_VehicleHandover_Status.Pending))
                    {
                        res.error.code = 400;
                        res.error.message = "Xe đang chờ nhận bàn giao, không được cập nhật hoặc đổi trạng thái.";
                        return res;
                    }

                    request.Code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
                    request.LicensePlate = string.IsNullOrWhiteSpace(request.LicensePlate) ? null : request.LicensePlate.Trim().ToUpperInvariant();

                    var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1);
                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    if (data.BusinessUnitId != request.BusinessUnitId)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Chỉ được thay đổi đơn vị quản lý xe qua nghiệp vụ bàn giao.";
                        return res;
                    }

                    var previousDriverId = data.DriverId;
                    var driverChanged = previousDriverId != request.DriverId;
                    if (driverChanged && previousDriverId.HasValue && request.DriverId.HasValue)
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ được đổi trực tiếp tài xế mặc định sang người khác qua nghiệp vụ bàn giao.";
                        return res;
                    }

                    if (driverChanged && request.DriverId.HasValue)
                    {
                        if (!await _context.Accounts.AsNoTracking().AnyAsync(x => x.Id == request.DriverId.Value
                            && x.SupplierId == request.SupplierId && x.Status == 1 && x.IsDriver == true))
                        {
                            res.error.code = 403;
                            res.error.message = "Tài xế phải đang hoạt động và thuộc Supplier được phép sử dụng.";
                            return res;
                        }
                        if (await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.Id != data.Id
                            && x.DriverId == request.DriverId.Value && x.BusinessUnit.SupplierId == request.SupplierId))
                        {
                            res.error.code = 400;
                            res.error.message = "Tài xế đang là mặc định của xe khác. Vui lòng bàn giao hoặc gỡ phân công cũ trước.";
                            return res;
                        }
                    }

                    if (request.Status == -1 && await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id).AnyAsync(x =>
                            x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && t.Trip.Status != -1 && t.Trip.Status != (short)EN_Trip_Status.Completed
                                && t.Trip.Status != (short)EN_Trip_Status.Cancelled)
                            || x.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                                || (b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null))
                            || x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)))
                    {
                        res.error.code = 400;
                        res.error.message = "Không được xóa xe còn phân công Trip chưa kết thúc, phiếu mượn chưa đóng hoặc bàn giao chờ nhận.";
                        return res;
                    }

                    if (request.Status == 0 && data.Status != request.Status
                        && await _context.TransportVehicleTrips.AsNoTracking().AnyAsync(x => x.TransportVehicleId == data.Id
                            && x.Status == (short)EN_TransportVehicleTrip_Status.Active && x.EndedAt == null
                            && x.Trip.Status != -1 && x.Trip.Status != (short)EN_Trip_Status.Completed
                            && x.Trip.Status != (short)EN_Trip_Status.Cancelled))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không được khóa xe đang có phân công hiệu lực.";
                        return res;
                    }

                    if (request.Code != null && await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.Id != data.Id
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1 && x.Code == request.Code))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.CODE_ALREADY_EXIST;
                        return res;
                    }

                    if (request.LicensePlate != null && await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.Id != data.Id
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1 && x.LicensePlate == request.LicensePlate))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Biển số xe đã tồn tại trong Supplier.";
                        return res;
                    }

                    if (driverChanged)
                    {
                        var changed = await Scoped().Where(x => x.Id == data.Id && x.Status != -1
                            && x.BusinessUnit.SupplierId == request.SupplierId && x.DriverId == previousDriverId
                            && !x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending))
                            .ExecuteUpdateAsync(x => x.SetProperty(v => v.DriverId, request.DriverId));
                        if (changed != 1)
                        {
                            res.error.code = 409;
                            res.error.message = "Thông tin xe đã thay đổi hoặc xe đang chờ bàn giao. Vui lòng tải lại dữ liệu.";
                            return res;
                        }
                        var driverProperty = _context.Entry(data).Property(x => x.DriverId);
                        driverProperty.CurrentValue = request.DriverId;
                        driverProperty.OriginalValue = request.DriverId;
                        driverProperty.IsModified = false;
                    }

                    data.Code = request.Code;
                    data.LicensePlate = request.LicensePlate;
                    data.Type = request.Type;
                    data.TypeCar = request.TypeCar?.Trim();
                    data.VehicleTonnage = request.VehicleTonnage;
                    data.VehicleWeight = request.VehicleWeight;
                    data.FuelConsumption = request.FuelConsumption;
                    data.ImageUrl = request.ImageUrl?.Trim();
                    data.ImageList = request.ImageList;
                    data.Remark = request.Remark?.Trim();
                    data.Sort = request.Sort;
                    data.Status = request.Status;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();

                    // Không lọc Status ở response thao tác để trả được cả bản ghi vừa xóa mềm.
                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_TransportVehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    // Ghi snapshot Updated trong cùng transaction với thay đổi nghiệp vụ.
                    var payload = await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_Integration_Vehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (payload == null)
                    {
                        await transaction.RollbackAsync();
                        res.data = null;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    var queued = _s_IntegrationOutbox.Create(new MReq_IntegrationOutbox_Create
                    {
                        SupplierId = request.SupplierId,
                        EntityId = data.Id,
                        EntityType = nameof(TransportVehicle),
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

                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = request.Status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
                    if (driverChanged)
                        _logger.LogInformation("Update default driver: VehicleId={VehicleId}, SupplierId={SupplierId}, PreviousDriverId={PreviousDriverId}, DriverId={DriverId}, ActorId={ActorId}",
                            data.Id, request.SupplierId, previousDriverId, request.DriverId, _currentUser.AccountId);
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
            // Xe đã được cập nhật và transaction đã kết thúc; lỗi gọi API đồng bộ không hoàn tác cập nhật xe.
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
                        Message = "Xe đã cập nhật; sự kiện đồng bộ được giữ để gửi lại."
                    };
                }
            }
            return res;
        }

        /// <summary>Đổi trạng thái; chỉ xóa mềm khi xe không còn nghiệp vụ chưa kết thúc.</summary>
        public async Task<ResponseData<MRes_TransportVehicle>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_TransportVehicle>();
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
                    if (await _context.VehicleHandovers.AsNoTracking()
                        .AnyAsync(x => x.TransportVehicleId == id
                            && x.HandoverUnit.SupplierId == supplierId
                            && x.Status == (short)EN_VehicleHandover_Status.Pending))
                    {
                        res.error.code = 400;
                        res.error.message = "Xe đang chờ nhận bàn giao, không được cập nhật hoặc đổi trạng thái.";
                        return res;
                    }

                    var data = await Scoped().FirstOrDefaultAsync(x => x.Id == id
                        && x.BusinessUnit.SupplierId == supplierId && x.Status != -1);
                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    if (status == -1 && await Scoped().AsNoTracking()
                        .Where(x => x.Id == id).AnyAsync(x =>
                            x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && t.Trip.Status != -1 && t.Trip.Status != (short)EN_Trip_Status.Completed
                                && t.Trip.Status != (short)EN_Trip_Status.Cancelled)
                            || x.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                                || (b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null))
                            || x.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)))
                    {
                        res.error.code = 400;
                        res.error.message = "Không được xóa xe còn phân công Trip chưa kết thúc, phiếu mượn chưa đóng hoặc bàn giao chờ nhận.";
                        return res;
                    }

                    if (status == 0 && data.Status != status
                        && await _context.TransportVehicleTrips.AsNoTracking().AnyAsync(x => x.TransportVehicleId == id
                            && x.Status == (short)EN_TransportVehicleTrip_Status.Active && x.EndedAt == null
                            && x.Trip.Status != -1 && x.Trip.Status != (short)EN_Trip_Status.Completed
                            && x.Trip.Status != (short)EN_Trip_Status.Cancelled))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không được khóa xe đang có phân công hiệu lực.";
                        return res;
                    }

                    var statusChanged = data.Status != status;
                    if (statusChanged)
                    {
                        data.Status = status;
                        data.UpdatedAt = DateTime.Now;
                        data.UpdatedBy = _currentUser.AccountId;
                        await _context.SaveChangesAsync();
                    }

                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId)
                        .ProjectTo<MRes_TransportVehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    // Ghi snapshot Updated trong cùng transaction với thay đổi nghiệp vụ.
                    if (statusChanged)
                    {
                        var payload = await Scoped().AsNoTracking()
                            .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == supplierId)
                            .ProjectTo<MRes_Integration_Vehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                        if (payload == null)
                        {
                            await transaction.RollbackAsync();
                            res.data = null;
                            res.error.code = 400;
                            res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                            return res;
                        }

                        var queued = _s_IntegrationOutbox.Create(new MReq_IntegrationOutbox_Create
                        {
                            SupplierId = supplierId,
                            EntityId = data.Id,
                            EntityType = nameof(TransportVehicle),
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
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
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
            // Xe đã được cập nhật và transaction đã kết thúc; lỗi gọi API đồng bộ không hoàn tác cập nhật xe.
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
                        Message = "Xe đã cập nhật; sự kiện đồng bộ được giữ để gửi lại."
                    };
                }
            }
            return res;
        }

        /// <summary>Cập nhật trọn bộ đăng kiểm trên xe chưa xóa; một lần lưu, audit server, không đổi ODO/phân công xe.</summary>
        public async Task<ResponseData<MRes_TransportVehicle>> UpdateInspection(MReq_TransportVehicle_Inspection request)
        {
            var res = new ResponseData<MRes_TransportVehicle>();
            try
            {
                if (request == null || request.Id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                if (request.InspectionDate.HasValue && request.InspectionExpiryDate.HasValue
                    && request.InspectionDate.Value > request.InspectionExpiryDate.Value)
                {
                    res.error.code = 400;
                    res.error.message = "Ngày đăng kiểm không được sau ngày hết hạn.";
                    return res;
                }
                if (request.InspectionRemindBeforeDays is < 0)
                {
                    res.error.code = 400;
                    res.error.message = "Số ngày nhắc trước đăng kiểm không được âm.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id
                    && x.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                data.InspectionDate = request.InspectionDate;
                data.InspectionExpiryDate = request.InspectionExpiryDate;
                data.InspectionRemindBeforeDays = request.InspectionRemindBeforeDays;
                data.InspectionImageUrl = string.IsNullOrWhiteSpace(request.InspectionImageUrl) ? null : request.InspectionImageUrl.Trim();
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();

                res = await GetById(data.Id, request.SupplierId);
                if (res.result == 1)
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Lấy xe chưa xóa mềm cùng thông tin/hạn đăng kiểm trong Supplier được phép; tài xế mặc định có thể chưa phân công.</summary>
        public async Task<ResponseData<MRes_TransportVehicle>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TransportVehicle>();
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

                res.data = await Scoped().AsNoTracking()
                    .Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_TransportVehicle>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                if (res.data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var today = DateOnly.FromDateTime(DateTime.Today);
                res.data.InspectionRemainingDays = res.data.InspectionExpiryDate?.DayNumber - today.DayNumber;
                res.data.InspectionIsDue = res.data.InspectionRemainingDays.HasValue
                    ? res.data.InspectionRemainingDays.Value <= 0 : null;
                res.data.InspectionIsNearDue = res.data.InspectionRemainingDays.HasValue && res.data.InspectionRemindBeforeDays.HasValue
                    ? res.data.InspectionRemainingDays.Value > 0
                        && res.data.InspectionRemainingDays.Value <= res.data.InspectionRemindBeforeDays.Value : null;

                res.result = 1;
                res.error.code = 200;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Lọc xe, hạn đăng kiểm tại DB và xác định lịch bận theo khoảng điều xe riêng; không phân trang.</summary>
        public async Task<ResponseData<List<MRes_TransportVehicle>>> GetListByFullParam(MReq_TransportVehicle_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportVehicle>>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                if (request.FromDate.HasValue != request.ToDate.HasValue)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Vui lòng truyền đủ thời gian bắt đầu và kết thúc để kiểm tra xe rảnh.";
                    return res;
                }

                if (request.FromDate.HasValue && request.FromDate.Value >= request.ToDate.Value)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Thời gian bắt đầu phải trước thời gian kết thúc.";
                    return res;
                }

                if (request.FromInspectionExpiryDate.HasValue && request.ToInspectionExpiryDate.HasValue
                    && request.FromInspectionExpiryDate.Value > request.ToInspectionExpiryDate.Value)
                {
                    res.error.code = 400;
                    res.error.message = "Ngày bắt đầu lọc hạn đăng kiểm không được sau ngày kết thúc.";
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

                var businessUnitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? []
                    : JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                if (businessUnitIds.Count == 0)
                {
                    res.result = 1;
                    res.error.code = 200;
                    res.data = [];
                    return res;
                }

                var approvedBorrowings = _context.VehicleBorrowings.AsNoTracking()
                    .Where(x => x.Status == (short)EN_VehicleBorrowing_Status.Approved && x.ReturnedAt == null
                        && x.Lender.SupplierId == request.SupplierId && x.Borrower.SupplierId == request.SupplierId);
                var borrowedVehicleIds = approvedBorrowings.Where(x => businessUnitIds.Contains(x.BorrowerId)
                        && x.TransportVehicle.BusinessUnitId == x.LenderId)
                    .Select(x => x.TransportVehicleId);
                var query = Scoped().AsNoTracking().Where(x => x.BusinessUnit.SupplierId == request.SupplierId);
                if (request.IsBorrowed == 1)
                    query = query.Where(x => borrowedVehicleIds.Contains(x.Id));
                else if (request.IsBorrowed == 0)
                    query = query.Where(x => businessUnitIds.Contains(x.BusinessUnitId));
                else
                    query = query.Where(x => businessUnitIds.Contains(x.BusinessUnitId) || borrowedVehicleIds.Contains(x.Id));
                if (request.FromInspectionExpiryDate.HasValue)
                    query = query.Where(x => x.InspectionExpiryDate >= request.FromInspectionExpiryDate.Value);
                if (request.ToInspectionExpiryDate.HasValue)
                    query = query.Where(x => x.InspectionExpiryDate <= request.ToInspectionExpiryDate.Value);
                if (request.Id is > 0)
                {
                    query = query.Where(x => x.Id == request.Id.Value);
                }

                if (request.DriverId is > 0)
                {
                    query = query.Where(x => x.DriverId == request.DriverId.Value);
                }

                query = query.Where(x => x.Status != -1);

                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statusFilter = request.SequenceStatus;
                    var statuses = JsonConvert.DeserializeObject<List<short>>(
                        statusFilter.TrimStart().StartsWith('[') ? statusFilter : $"[{statusFilter}]") ?? [];
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (request.Type.HasValue)
                {
                    query = query.Where(x => x.Type == request.Type.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.Code))
                {
                    var code = request.Code.Trim().ToUpperInvariant();
                    query = query.Where(x => x.Code == code);
                }

                if (!string.IsNullOrWhiteSpace(request.LicensePlate))
                {
                    var licensePlate = request.LicensePlate.Trim().ToUpperInvariant();
                    query = query.Where(x => x.LicensePlate == licensePlate);
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    foreach (var text in request.SearchText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Distinct())
                    {
                        query = query.Where(x => x.Code.Contains(text) || x.LicensePlate.Contains(text)
                            || x.TypeCar.Contains(text) || x.Remark.Contains(text) || x.BusinessUnit.Name.Contains(text)
                            || (x.Driver != null && x.Driver.SupplierId == request.SupplierId && (x.Driver.LastName.Contains(text)
                                || x.Driver.FirstName.Contains(text) || x.Driver.Phone.Contains(text))));
                    }
                }

                res.data = await query.OrderBy(x => x.Sort).ThenByDescending(x => x.Id)
                    .ProjectTo<MRes_TransportVehicle>(_mapper.ConfigurationProvider).ToListAsync();
                if (res.data.Count == 0)
                {
                    res.result = 1;
                    return res;
                }
                var loans = await approvedBorrowings.Where(x => query.Select(v => v.Id).Contains(x.TransportVehicleId))
                    .Select(x => new
                    {
                        x.Id,
                        x.TransportVehicleId,
                        x.BorrowerId,
                        x.BorrowedAt,
                        x.ExpectedAt,
                        IsOwner = x.TransportVehicle.BusinessUnitId == x.LenderId
                    })
                    .OrderByDescending(x => x.Id).ToListAsync();
                var loansByVehicle = loans.GroupBy(x => x.TransportVehicleId).ToDictionary(x => x.Key, x => x.First());
                var unitIds = businessUnitIds.ToHashSet();
                var availabilityFrom = request.FromDate ?? DateTime.Now;
                var availabilityTo = request.ToDate ?? availabilityFrom;
                var today = DateOnly.FromDateTime(DateTime.Today);
                foreach (var vehicle in res.data)
                {
                    vehicle.InspectionRemainingDays = vehicle.InspectionExpiryDate?.DayNumber - today.DayNumber;
                    vehicle.InspectionIsDue = vehicle.InspectionRemainingDays.HasValue
                        ? vehicle.InspectionRemainingDays.Value <= 0 : null;
                    vehicle.InspectionIsNearDue = vehicle.InspectionRemainingDays.HasValue && vehicle.InspectionRemindBeforeDays.HasValue
                        ? vehicle.InspectionRemainingDays.Value > 0
                            && vehicle.InspectionRemainingDays.Value <= vehicle.InspectionRemindBeforeDays.Value : null;

                    if (!loansByVehicle.TryGetValue(vehicle.Id, out var loan))
                        continue;
                    var canUseHome = request.IsBorrowed != 1 && unitIds.Contains(vehicle.BusinessUnitId)
                        && (request.FromDate.HasValue ? availabilityTo <= loan.BorrowedAt : availabilityFrom < loan.BorrowedAt);
                    if (request.IsBorrowed != 0 && loan.IsOwner && unitIds.Contains(loan.BorrowerId) && !canUseHome)
                    {
                        vehicle.VehicleBorrowingId = loan.Id;
                        vehicle.BorrowedAt = loan.BorrowedAt;
                        vehicle.ExpectedAt = loan.ExpectedAt;
                    }
                }
                var pendingVehicleIds = new HashSet<int>();
                if (res.data.Count > 0)
                {
                    var pendingIds = await _context.VehicleHandovers.AsNoTracking()
                        .Where(x => x.Status == (short)EN_VehicleHandover_Status.Pending
                            && query.Select(v => v.Id).Contains(x.TransportVehicleId))
                        .Select(x => x.TransportVehicleId).Distinct().ToListAsync();
                    pendingVehicleIds.UnionWith(pendingIds);
                }

                if (request.FromDate.HasValue && res.data.Count > 0)
                {
                    var fromDate = request.FromDate.Value;
                    var toDate = request.ToDate.Value;
                    // Gom lịch bận của tập xe đã lọc; truy vấn con tránh truyền danh sách ID lớn.
                    var busyTrips = await _context.TransportVehicleTrips.AsNoTracking()
                        .Where(x => query.Select(v => v.Id).Contains(x.TransportVehicleId)
                            && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                            && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                            && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1
                            && ((x.StartedAt.HasValue && !x.EndedAt.HasValue)
                                || (x.Trip.Status != (short)EN_Trip_Status.Completed
                                    && x.Trip.FromDate < toDate && x.Trip.ToDate > fromDate)))
                        .Select(x => new
                        {
                            x.TransportVehicleId,
                            x.TripId,
                            x.Trip.Code,
                            x.Trip.FromDate,
                            x.Trip.ToDate,
                            x.Trip.Status
                        })
                        .Distinct()
                        .OrderBy(x => x.FromDate).ThenBy(x => x.TripId)
                        .ToListAsync();

                    var tripsByVehicle = busyTrips.ToLookup(x => x.TransportVehicleId, x => new MRes_TransportVehicle_Trip
                    {
                        Id = x.TripId,
                        Code = x.Code,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        Status = x.Status
                    });
                    foreach (var vehicle in res.data)
                    {
                        vehicle.TripObjs = tripsByVehicle[vehicle.Id].ToList();
                        vehicle.IsAvailable = vehicle.TripObjs.Count == 0 && !pendingVehicleIds.Contains(vehicle.Id)
                            && (!loansByVehicle.TryGetValue(vehicle.Id, out var loan)
                                || (!vehicle.VehicleBorrowingId.HasValue && availabilityTo <= loan.BorrowedAt)
                                || (vehicle.VehicleBorrowingId.HasValue && availabilityFrom >= loan.BorrowedAt && availabilityTo <= loan.ExpectedAt));
                    }
                }
                else
                {
                    // Không truyền khoảng thời gian: không kiểm lịch Trip, vẫn kiểm bàn giao chờ và hạn mượn.
                    foreach (var vehicle in res.data)
                    {
                        vehicle.IsAvailable = !pendingVehicleIds.Contains(vehicle.Id)
                            && (!loansByVehicle.TryGetValue(vehicle.Id, out var loan)
                                || (!vehicle.VehicleBorrowingId.HasValue && availabilityFrom < loan.BorrowedAt)
                                || (vehicle.VehicleBorrowingId.HasValue && availabilityFrom >= loan.BorrowedAt && availabilityTo <= loan.ExpectedAt));
                    }
                }
                res.result = 1;
                res.error.code = 200;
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
