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
    public interface IS_MaintenanceCategory
    {
        Task<ResponseData<MRes_MaintenanceCategory>> Create(MReq_MaintenanceCategory request);
        Task<ResponseData<MRes_MaintenanceCategory>> Update(MReq_MaintenanceCategory request);
        Task<ResponseData<MRes_MaintenanceCategory>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_MaintenanceCategory>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_MaintenanceCategory>>> GetListByFullParam(MReq_MaintenanceCategory_FullParam request);
    }

    public class S_MaintenanceCategory : IS_MaintenanceCategory
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_MaintenanceCategory(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<MaintenanceCategory> Scoped()
        {
            return _context.MaintenanceCategories.Where(x => x.Supplier.Status != -1
                && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo hạng mục active, tên duy nhất trong Supplier; audit lấy từ JWT/server.</summary>
        public async Task<ResponseData<MRes_MaintenanceCategory>> Create(MReq_MaintenanceCategory request)
        {
            var res = new ResponseData<MRes_MaintenanceCategory>();
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Name))
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng nhập tên hạng mục bảo dưỡng.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                var name = request.Name.Trim();
                if (await Scoped().AsNoTracking().AnyAsync(x => x.SupplierId == request.SupplierId
                    && x.Status != -1 && x.Name == name))
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.NAME_ALREADY_EXIST;
                    return res;
                }
                var data = new MaintenanceCategory
                {
                    SupplierId = request.SupplierId,
                    Name = name,
                    Remark = request.Remark?.Trim(),
                    Status = 1,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };
                _context.MaintenanceCategories.Add(data);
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

        /// <summary>Sửa tên/ghi chú/trạng thái; giữ Supplier và audit tạo.</summary>
        public async Task<ResponseData<MRes_MaintenanceCategory>> Update(MReq_MaintenanceCategory request)
        {
            var res = new ResponseData<MRes_MaintenanceCategory>();
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng cung cấp ID và tên hạng mục bảo dưỡng.";
                    return res;
                }
                var denied = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id
                    && x.SupplierId == request.SupplierId && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                var name = request.Name.Trim();
                if (await Scoped().AsNoTracking().AnyAsync(x => x.SupplierId == request.SupplierId
                    && x.Id != data.Id && x.Status != -1 && x.Name == name))
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.NAME_ALREADY_EXIST;
                    return res;
                }
                data.Name = name;
                data.Remark = request.Remark?.Trim();
                data.Status = request.Status;
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();

                // Update có thể xóa mềm; trả lại chính bản ghi vừa sửa trong kết quả thao tác.
                res.data = await Scoped().AsNoTracking().Where(x => x.Id == data.Id && x.SupplierId == request.SupplierId)
                    .ProjectTo<MRes_MaintenanceCategory>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Khóa/mở hoặc xóa mềm hạng mục; giữ bản ghi và các liên kết cấu hình xe.</summary>
        public async Task<ResponseData<MRes_MaintenanceCategory>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_MaintenanceCategory>();
            try
            {
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                    return denied;

                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == id && x.SupplierId == supplierId && x.Status != -1);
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

                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id && x.SupplierId == supplierId)
                    .ProjectTo<MRes_MaintenanceCategory>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Lấy một hạng mục chưa xóa trong Supplier được phép.</summary>
        public async Task<ResponseData<MRes_MaintenanceCategory>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_MaintenanceCategory>();
            try
            {
                var denied = await CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                    return denied;

                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id && x.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_MaintenanceCategory>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Lọc tại DB theo Supplier, Id, trạng thái và tên; không phân trang.</summary>
        public async Task<ResponseData<List<MRes_MaintenanceCategory>>> GetListByFullParam(MReq_MaintenanceCategory_FullParam request)
        {
            var res = new ResponseData<List<MRes_MaintenanceCategory>>();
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

                var query = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId && x.Status != -1);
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
                    query = query.Where(x => x.Name.Contains(text));
                }
                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_MaintenanceCategory>(_mapper.ConfigurationProvider).ToListAsync();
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
