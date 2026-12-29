using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Connection
    {
        Task<ResponseData<MRes_Connection>> Create(MReq_Connection request);
        Task<ResponseData<int>> Delete(string id);
        Task<ResponseData<int>> DeleteAll();
        Task<ResponseData<int>> DeleteByAccountId(int accountId);
        Task<ResponseData<int>> DeleteByExceptAccountId(int accountId);
        Task<ResponseData<int>> DeleteBySequenceAccountId(string sequenceAccountId);
        Task<ResponseData<MRes_Connection>> GetById(string id);
        Task<ResponseData<List<MRes_Connection>>> GetListByPaging(MReq_ConnectionPaging request);
        Task<ResponseData<List<MRes_Connection>>> GetListByAccountId(int? accountId);
        Task<ResponseData<List<MRes_Connection>>> GetListBySequenceAccountId(string sequenceAccountId);
    }

    public class S_Connection : IS_Connection
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_Connection(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<Connection> Scoped() => _context.Connections.Where(x => _context.Accounts.Any(a => a.Id == x.AccountId && (a.SupplierId == _currentUser.SupplierId || a.Id == _currentUser.AccountId)));

        public async Task<ResponseData<MRes_Connection>> Create(MReq_Connection request)
        {
            var res = new ResponseData<MRes_Connection>();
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
                if (((request == null) || (string.IsNullOrWhiteSpace(request.Id))) || (request.Id.Length > 30))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                if (request.AccountId != _currentUser.AccountId)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Tài khoản kết nối phải là tài khoản đăng nhập";
                    return res;
                }

                if (request.AccountId <= 0)
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountExists = await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.Id == request.AccountId
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (!accountExists)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");
                if (await _context.Connections.AsNoTracking()
                    .AnyAsync(x => x.Id == request.Id))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Kết nối đã tồn tại";
                    return res;
                }

                var row = new Connection
                {
                    Id = request.Id.Trim(),
                    AccountId = _currentUser.AccountId,
                    CreatedAt = DateTime.Now
                };
                _context.Connections.Add(row);
                await _context.SaveChangesAsync();
                res.data = _mapper.Map<MRes_Connection>(row);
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

        public async Task<ResponseData<int>> Delete(string id)
        {
            var res = new ResponseData<int>();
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
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id && (x.AccountId == _currentUser.AccountId || _currentUser.AccountType == EN_Account_Type.ADM));
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                _context.Connections.Remove(row);
                res.data = await _context.SaveChangesAsync();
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

        public async Task<ResponseData<int>> DeleteAll()
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                res.data = await Scoped()
                    .ExecuteDeleteAsync();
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

        public async Task<ResponseData<int>> DeleteByAccountId(int accountId)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (accountId <= 0)
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountExists = await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.Id == accountId
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (!accountExists)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");
                res.data = await Scoped()
                    .Where(x => x.AccountId == accountId)
                    .ExecuteDeleteAsync();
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

        public async Task<ResponseData<int>> DeleteByExceptAccountId(int accountId)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (accountId <= 0)
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountExists = await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.Id == accountId
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (!accountExists)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");
                res.data = await Scoped()
                    .Where(x => x.AccountId != accountId)
                    .ExecuteDeleteAsync();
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

        public async Task<ResponseData<int>> DeleteBySequenceAccountId(string sequenceAccountId)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                List<int> ids;
                try
                {
                    ids = JsonConvert.DeserializeObject<List<int>>(
                        string.IsNullOrWhiteSpace(sequenceAccountId) ? "[]" :
                        sequenceAccountId.TrimStart().StartsWith('[') ? sequenceAccountId : $"[{sequenceAccountId}]") ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }

                if (ids.Count == 0 || ids.Any(x => x <= 0))
                    return new(0, 400, "Danh sách ID không hợp lệ");

                if (ids.Distinct().Count() != ids.Count)
                    return new(0, 400, "Danh sách ID bị trùng lặp");

                if (ids.Count > 1000)
                    return new(0, 400, "Mỗi lô tối đa 1.000 bản ghi");
                var accountIds = ids.Distinct().ToArray();
                if (accountIds.Length == 0 || accountIds.Any(x => x <= 0))
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountCount = await _context.Accounts.AsNoTracking()
                    .CountAsync(x => accountIds.Contains(x.Id)
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (accountCount != accountIds.Length)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");
                res.data = await Scoped()
                    .Where(x => ids.Contains(x.AccountId))
                    .ExecuteDeleteAsync();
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

        public async Task<ResponseData<MRes_Connection>> GetById(string id)
        {
            var res = new ResponseData<MRes_Connection>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .AsNoTracking()
                    .Where(x => x.Id == id)
                    .ProjectTo<MRes_Connection>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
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

        public async Task<ResponseData<List<MRes_Connection>>> GetListByPaging(MReq_ConnectionPaging request)
        {
            var res = new ResponseData<List<MRes_Connection>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var query = Scoped()
                    .AsNoTracking();
                if (request.AccountId > 0)
                {
                    query = query.Where(x => x.AccountId == request.AccountId);
                }

                var total = await query.CountAsync();
                var size = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = checked((Math.Max(request.Page, 1) - 1) * size);
                res.data = await query.OrderByDescending(x => x.CreatedAt)
                    .ThenBy(x => x.Id)
                    .Skip(offset)
                    .Take(size)
                    .ProjectTo<MRes_Connection>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                res.data2nd = total;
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

        public async Task<ResponseData<List<MRes_Connection>>> GetListByAccountId(int? accountId)
        {
            var res = new ResponseData<List<MRes_Connection>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var query = Scoped()
                    .AsNoTracking();
                if (accountId > 0)
                {
                    query = query.Where(x => x.AccountId == accountId);
                }

                res.data = await query.OrderByDescending(x => x.CreatedAt)
                    .ThenBy(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_Connection>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<List<MRes_Connection>>> GetListBySequenceAccountId(string sequenceAccountId)
        {
            var res = new ResponseData<List<MRes_Connection>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                List<int> ids;
                try
                {
                    ids = JsonConvert.DeserializeObject<List<int>>(
                        string.IsNullOrWhiteSpace(sequenceAccountId) ? "[]" :
                        sequenceAccountId.TrimStart().StartsWith('[') ? sequenceAccountId : $"[{sequenceAccountId}]") ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }

                if (ids.Count == 0 || ids.Any(x => x <= 0))
                    return new(0, 400, "Danh sách ID không hợp lệ");

                if (ids.Distinct().Count() != ids.Count)
                    return new(0, 400, "Danh sách ID bị trùng lặp");

                if (ids.Count > 1000)
                    return new(0, 400, "Mỗi lô tối đa 1.000 bản ghi");
                res.data = await Scoped()
                    .AsNoTracking()
                    .Where(x => ids.Contains(x.AccountId))
                    .OrderBy(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_Connection>(_mapper.ConfigurationProvider)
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

    }
}
