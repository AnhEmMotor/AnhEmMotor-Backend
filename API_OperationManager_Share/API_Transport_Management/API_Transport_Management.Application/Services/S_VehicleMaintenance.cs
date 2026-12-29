using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_VehicleMaintenance
    {
        Task<ResponseData<MRes_VehicleMaintenance>> Create(MReq_VehicleMaintenance request);
        Task<ResponseData<MRes_VehicleMaintenance>> Update(MReq_VehicleMaintenance request);
        Task<ResponseData<MRes_VehicleMaintenance>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_VehicleMaintenance>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_VehicleMaintenance>>> GetListByFullParam(MReq_VehicleMaintenance_FullParam request);
    }

    public class S_VehicleMaintenance : IS_VehicleMaintenance
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_VehicleMaintenance(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<VehicleMaintenance> Scoped()
        {
            return _context.VehicleMaintenances.Where(x => x.TransportVehicle.Status != -1
                && x.TransportVehicle.BusinessUnit.Status != -1
                && x.TransportVehicle.BusinessUnit.Supplier.Status != -1
                && (_currentUser.AccountType == EN_Account_Type.ADM
                    || x.TransportVehicle.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo cấu hình active cho xe–hạng mục cùng Supplier; hạng mục phải hoạt động, cặp chưa xóa phải duy nhất.</summary>
        public async Task<ResponseData<MRes_VehicleMaintenance>> Create(MReq_VehicleMaintenance request)
        {
            var res = new ResponseData<MRes_VehicleMaintenance>();
            try
            {
                if (request == null || request.IntervalKm <= 0 || request.LastMaintenanceOdo < 0 || request.RemindBeforeKm < 0)
                {
                    res.error.code = 400;
                    res.error.message = "Chu kỳ bảo dưỡng phải lớn hơn 0; ODO bảo dưỡng và ngưỡng báo trước không được âm.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                var data = new VehicleMaintenance
                {
                    TransportVehicleId = request.TransportVehicleId,
                    MaintenanceCategoryId = request.MaintenanceCategoryId,
                    IntervalKm = request.IntervalKm,
                    LastMaintenanceOdo = request.LastMaintenanceOdo,
                    RemindBeforeKm = request.RemindBeforeKm,
                    Remark = request.Remark?.Trim(),
                    Status = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };
                if (!await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.Id == request.TransportVehicleId
                    && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1 && x.Status != -1
                    && _context.MaintenanceCategories.Any(c => c.Id == request.MaintenanceCategoryId
                        && c.SupplierId == request.SupplierId && c.Status == 1)))
                {
                    res.error.code = 400;
                    res.error.message = "Xe phải thuộc Supplier đang chọn và hạng mục phải đang hoạt động trong cùng Supplier.";
                    return res;
                }
                if (await _context.VehicleMaintenances.AsNoTracking().AnyAsync(x => x.TransportVehicleId == request.TransportVehicleId
                    && x.MaintenanceCategoryId == request.MaintenanceCategoryId && x.Status != -1))
                {
                    res.error.code = 400;
                    res.error.message = "Xe đã có cấu hình chưa xóa cho hạng mục này. Vui lòng sửa cấu hình hiện có.";
                    return res;
                }
                _context.VehicleMaintenances.Add(data);
                if (await _context.SaveChangesAsync() == 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_CREATE;
                    return res;
                }
                res = await GetById(data.Id, request.SupplierId);
                if (res.result == 1)
                {
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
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

        /// <summary>Sửa cấu hình/chuyển kỳ bằng ODO bảo dưỡng mới; giữ được hạng mục cũ đã khóa/xóa, không thay ODO xe.</summary>
        public async Task<ResponseData<MRes_VehicleMaintenance>> Update(MReq_VehicleMaintenance request)
        {
            var res = new ResponseData<MRes_VehicleMaintenance>();
            try
            {
                if (request == null || request.Id <= 0 || request.IntervalKm <= 0 || request.LastMaintenanceOdo < 0 || request.RemindBeforeKm < 0)
                {
                    res.error.code = 400;
                    res.error.message = "Cần ID cấu hình hợp lệ, chu kỳ lớn hơn 0; ODO bảo dưỡng và ngưỡng báo trước không được âm.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id
                    && x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                var changedPair = data.TransportVehicleId != request.TransportVehicleId
                    || data.MaintenanceCategoryId != request.MaintenanceCategoryId;
                if (!await _context.TransportVehicles.AsNoTracking().AnyAsync(x => x.Id == request.TransportVehicleId
                    && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1 && x.Status != -1
                    && _context.MaintenanceCategories.Any(c => c.Id == request.MaintenanceCategoryId
                        && c.SupplierId == request.SupplierId && (!changedPair || c.Status == 1))))
                {
                    res.error.code = 400;
                    res.error.message = "Xe và hạng mục phải cùng Supplier; khi đổi xe/hạng mục phải chọn hạng mục đang hoạt động.";
                    return res;
                }
                if (await _context.VehicleMaintenances.AsNoTracking().AnyAsync(x => x.Id != data.Id
                    && x.TransportVehicleId == request.TransportVehicleId
                    && x.MaintenanceCategoryId == request.MaintenanceCategoryId && x.Status != -1))
                {
                    res.error.code = 400;
                    res.error.message = "Xe đã có cấu hình chưa xóa cho hạng mục này. Vui lòng sửa cấu hình hiện có.";
                    return res;
                }
                data.TransportVehicleId = request.TransportVehicleId;
                data.MaintenanceCategoryId = request.MaintenanceCategoryId;
                data.IntervalKm = request.IntervalKm;
                data.LastMaintenanceOdo = request.LastMaintenanceOdo;
                data.RemindBeforeKm = request.RemindBeforeKm;
                data.Remark = request.Remark?.Trim();
                data.Status = request.Status;
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                // Không loại status -1 để vẫn trả được cấu hình vừa được xóa mềm qua Update.
                res.data = await Scoped().AsNoTracking().Where(x => x.Id == request.Id
                    && x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId)
                    .ProjectTo<MRes_VehicleMaintenance>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                if (res.data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                res.result = 1;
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

        /// <summary>Khóa/mở hoặc xóa mềm cấu hình chưa xóa trong Supplier; giữ xe và liên kết hạng mục.</summary>
        public async Task<ResponseData<MRes_VehicleMaintenance>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_VehicleMaintenance>();
            try
            {
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                    return denied;

                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == id
                    && x.TransportVehicle.BusinessUnit.SupplierId == supplierId && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                data.Status = status;
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();

                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id
                    && x.TransportVehicle.BusinessUnit.SupplierId == supplierId)
                    .ProjectTo<MRes_VehicleMaintenance>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                if (res.data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                res.result = 1;
                res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Đọc cấu hình chưa xóa cùng hạng mục, kể cả hạng mục đã khóa/xóa; tính mốc theo ODO hiện tại.</summary>
        public async Task<ResponseData<MRes_VehicleMaintenance>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_VehicleMaintenance>();
            try
            {
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                    return denied;

                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id
                    && x.TransportVehicle.BusinessUnit.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_VehicleMaintenance>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Lọc tại DB theo Supplier/BU/xe/hạng mục/Id/status/từ khóa, trả tất cả cấu hình phù hợp.</summary>
        public async Task<ResponseData<List<MRes_VehicleMaintenance>>> GetListByFullParam(MReq_VehicleMaintenance_FullParam request)
        {
            var res = new ResponseData<List<MRes_VehicleMaintenance>>();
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
                    return denied;

                var query = Scoped().AsNoTracking().Where(x => x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId);
                if (request.BusinessUnitId is > 0)
                    query = query.Where(x => x.TransportVehicle.BusinessUnitId == request.BusinessUnitId.Value);
                if (request.TransportVehicleId is > 0)
                    query = query.Where(x => x.TransportVehicleId == request.TransportVehicleId.Value);
                if (request.MaintenanceCategoryId is > 0)
                    query = query.Where(x => x.MaintenanceCategoryId == request.MaintenanceCategoryId.Value);
                query = query.Where(x => x.Status != -1);
                if (request.Id is > 0)
                    query = query.Where(x => x.Id == request.Id.Value);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus.Split(',').Select(short.Parse).Distinct().ToList();
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var text = request.SearchText.Trim();
                    query = query.Where(x => x.MaintenanceCategory.Name.Contains(text)
                        || (x.TransportVehicle.LicensePlate != null && x.TransportVehicle.LicensePlate.Contains(text))
                        || (x.TransportVehicle.Code != null && x.TransportVehicle.Code.Contains(text)));
                }
                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_VehicleMaintenance>(_mapper.ConfigurationProvider).ToListAsync();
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
