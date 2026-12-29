using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Image
    {
        Task<ResponseData<MRes_Image>> GetById(int id);
        Task<ResponseData<List<MRes_Image>>> GetListByListId(List<int> ids);
        Task<ResponseData<int>> DeleteImageOld(int? oldId, int? newId = 0);
        Task<ResponseData<int>> DeleteListImage(List<int> ids);
    }

    public class S_Image : IS_Image
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_Image(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<API_Transport_Management.Data.Entities.Image> Scoped() => _context.Images.Where(x => _currentUser.AccountType == EN_Account_Type.ADM || x.CreatedBy == _currentUser.AccountId || _context.Accounts.Any(a => a.Id == x.CreatedBy && a.SupplierId == _currentUser.SupplierId));
        private IQueryable<MRes_Image> Project() => Scoped()
            .AsNoTracking()
            .Where(x => x.Status != -1)
            .ProjectTo<MRes_Image>(_mapper.ConfigurationProvider);
        public async Task<ResponseData<MRes_Image>> GetById(int id)
        {
            var res = new ResponseData<MRes_Image>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Project()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy ảnh";
                    return res;
                }

                res.data = row;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Image>>> GetListByListId(List<int> ids)
        {
            var res = new ResponseData<List<MRes_Image>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (((ids == null) || (ids.Count <= 0)) || (ids.Count > 1000))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách ảnh không hợp lệ";
                    return res;
                }

                res.data = await Project()
                    .Where(x => ids.Contains(x.Id))
                    .ToListAsync();
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public Task<ResponseData<int>> DeleteImageOld(int? oldId, int? newId = 0)
        {
            if (oldId > 0 && oldId != newId)
                return DeleteListImage([oldId.Value]);

            return Task.FromResult(new ResponseData<int>(1, 200, "Thành công") { data = 0 });
        }

        public async Task<ResponseData<int>> DeleteListImage(List<int> ids)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                    return new(0, 400, accessError.Message);

                if (ids == null || ids.Count > 1000)
                    return new(0, 400, "Danh sách ảnh không hợp lệ");

                var data = await Scoped()
                    .Where(x => ids.Contains(x.Id) && !_context.AccountDetails.Any(d => d.ImageId == x.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (short)-1));

                res.data = data;
                res.result = 1;
                res.error.message = "Thành công";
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
