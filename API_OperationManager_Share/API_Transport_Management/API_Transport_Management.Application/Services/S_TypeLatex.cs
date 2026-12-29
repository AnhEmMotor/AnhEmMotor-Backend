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
    public interface IS_TypeLatex
    {
        Task<ResponseData<MRes_TypeLatex>> Update(MReq_TypeLatex request);
        Task<ResponseData<MRes_TypeLatex>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_TypeLatex>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_TypeLatex>>> GetListByFullParam(MReq_TypeLatex_FullParam request);
    }

    public class S_TypeLatex : IS_TypeLatex
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_TypeLatex(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<TypeLatex> Scoped()
        {
            return _context.TypeLatexes.Where(x => x.Supplier.Status != -1
                && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Đổi tên/trạng thái; SupplierId xác định phạm vi, không chuyển quyền sở hữu.</summary>
        public async Task<ResponseData<MRes_TypeLatex>> Update(MReq_TypeLatex request)
        {
            var res = new ResponseData<MRes_TypeLatex>();
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Name))
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng nhập tên loại mủ.";
                    return res;
                }
                request.Name = request.Name.Trim();
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == request.Id
                    && x.SupplierId == request.SupplierId && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                if (await Scoped().AsNoTracking().AnyAsync(x => x.Id != data.Id
                    && x.SupplierId == request.SupplierId && x.Status != -1 && x.Name == request.Name))
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.NAME_ALREADY_EXIST;
                    return res;
                }

                data.Name = request.Name;
                data.Status = request.Status;
                await _context.SaveChangesAsync();
                res.data = await Scoped().AsNoTracking()
                    .Where(x => x.Id == data.Id && x.SupplierId == request.SupplierId)
                    .ProjectTo<MRes_TypeLatex>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Đổi trạng thái hoặc xóa mềm; giữ bản ghi và các liên kết phiếu cân đã sử dụng.</summary>
        public async Task<ResponseData<MRes_TypeLatex>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_TypeLatex>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var data = await Scoped().FirstOrDefaultAsync(x => x.Id == id
                    && x.SupplierId == supplierId && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                data.Status = status;
                await _context.SaveChangesAsync();
                // Cho phép trả lại bản ghi vừa xóa mềm trong kết quả thao tác.
                res.data = await Scoped().AsNoTracking().Where(x => x.Id == id && x.SupplierId == supplierId)
                    .ProjectTo<MRes_TypeLatex>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Lấy danh mục chưa xóa trong Supplier được phép.</summary>
        public async Task<ResponseData<MRes_TypeLatex>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TypeLatex>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                res.data = await Scoped().AsNoTracking()
                    .Where(x => x.Id == id && x.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_TypeLatex>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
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

        /// <summary>Lọc tại DB theo Supplier, Id, trạng thái và tên; trả toàn bộ kết quả.</summary>
        public async Task<ResponseData<List<MRes_TypeLatex>>> GetListByFullParam(MReq_TypeLatex_FullParam request)
        {
            var res = new ResponseData<List<MRes_TypeLatex>>();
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
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var query = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId && x.Status != -1);
                if (request.Id is > 0)
                {
                    query = query.Where(x => x.Id == request.Id.Value);
                }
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
                    .ProjectTo<MRes_TypeLatex>(_mapper.ConfigurationProvider).ToListAsync();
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
