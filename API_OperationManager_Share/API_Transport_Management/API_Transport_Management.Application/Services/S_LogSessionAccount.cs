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
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_LogSessionAccount
    {
        Task<ResponseData<MRes_LogSessionAccount>> Create(MReq_LogSessionAccount request, bool checkTime = true);
        Task<ResponseData<int>> Delete(long id);
        Task<ResponseData<MRes_LogSessionAccount>> GetById(long id);
        Task<ResponseData<List<MRes_LogSessionAccount>>> GetListByPaging(MReq_LogSessionAccountPaging request);
        Task<ResponseData<List<MRes_LogSessionAccount>>> GetListByAccountIdFDateTDate(int? accountId, DateTime? fDate, DateTime? tDate);
    }

    public class S_LogSessionAccount : IS_LogSessionAccount
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_LogSessionAccount(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<LogSessionAccount> Scoped() => _context.LogSessionAccounts.Where(x => _context.Accounts.Any(a => a.Id == x.AccountId && (a.SupplierId == _currentUser.SupplierId || a.Id == _currentUser.AccountId)));

        public async Task<ResponseData<MRes_LogSessionAccount>> Create(MReq_LogSessionAccount request, bool checkTime = true)
        {
            var res = new ResponseData<MRes_LogSessionAccount>();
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
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                if ((request.AccountId != _currentUser.AccountId) && (_currentUser.AccountType != EN_Account_Type.ADM))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không có quyền tạo nhật ký tài khoản khác";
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
                if (checkTime)
                {
                    var since = DateTime.Now.AddMinutes(-60);
                    var previousAccounts = _context.Accounts.AsNoTracking()
                        .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                    var previousQuery = from log in Scoped().AsNoTracking().Where(x => x.AccountId == request.AccountId && x.CreatedAt >= since)
                                        join account in previousAccounts on log.AccountId equals account.Id
                                        select new MRes_LogSessionAccount
                                        {
                                            Id = log.Id,
                                            AccountId = log.AccountId,
                                            CreatedAt = log.CreatedAt,
                                            AccountObj = account
                                        };

                    var previous = await previousQuery.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                    if (previous != null)
                    {
                        res.data = previous;
                        res.data2nd = null;
                        res.result = 1;
                        res.error.code = 200;
                        res.error.message = "Thành công";
                        return res;
                    }
                }

                var row = new LogSessionAccount
                {
                    AccountId = request.AccountId,
                    CreatedAt = DateTime.Now
                };
                _context.LogSessionAccounts.Add(row);
                await _context.SaveChangesAsync();

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in Scoped().AsNoTracking().Where(x => x.Id == row.Id)
                                join account in accounts on log.AccountId equals account.Id
                                select new MRes_LogSessionAccount
                                {
                                    Id = log.Id,
                                    AccountId = log.AccountId,
                                    CreatedAt = log.CreatedAt,
                                    AccountObj = account
                                };

                var responseData = await queryJoin.FirstOrDefaultAsync();
                if (responseData == null)
                    return new(0, 400, "Không tìm thấy nhật ký");

                res.data = responseData;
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

        public async Task<ResponseData<int>> Delete(long id)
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
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy nhật ký";
                    return res;
                }

                _context.LogSessionAccounts.Remove(row);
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

        public async Task<ResponseData<MRes_LogSessionAccount>> GetById(long id)
        {
            var res = new ResponseData<MRes_LogSessionAccount>();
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
                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in Scoped().AsNoTracking().Where(x => x.Id == id)
                                join account in accounts on log.AccountId equals account.Id
                                select new MRes_LogSessionAccount
                                {
                                    Id = log.Id,
                                    AccountId = log.AccountId,
                                    CreatedAt = log.CreatedAt,
                                    AccountObj = account
                                };

                var row = await queryJoin.FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy nhật ký";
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

        public async Task<ResponseData<List<MRes_LogSessionAccount>>> GetListByPaging(MReq_LogSessionAccountPaging request)
        {
            var res = new ResponseData<List<MRes_LogSessionAccount>>();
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

                if (request.FDate > request.TDate)
                    return new(0, 400, "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc");

                var query = Scoped()
                    .AsNoTracking();
                if (request.AccountId > 0)
                {
                    query = query.Where(x => x.AccountId == request.AccountId);
                }

                if (request.FDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= request.FDate);
                }

                if (request.TDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt <= request.TDate);
                }

                var total = await query.CountAsync();
                var size = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = checked((Math.Max(request.Page, 1) - 1) * size);

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in query
                                join account in accounts on log.AccountId equals account.Id
                                select new MRes_LogSessionAccount
                                {
                                    Id = log.Id,
                                    AccountId = log.AccountId,
                                    CreatedAt = log.CreatedAt,
                                    AccountObj = account
                                };

                var ordered = request.Desc ? queryJoin.OrderByDescending(x => x.Id) : queryJoin.OrderBy(x => x.Id);
                var data = await ordered.Skip(offset).Take(size).ToListAsync();

                res.data = data;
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

        public async Task<ResponseData<List<MRes_LogSessionAccount>>> GetListByAccountIdFDateTDate(int? accountId, DateTime? fDate, DateTime? tDate)
        {
            var res = new ResponseData<List<MRes_LogSessionAccount>>();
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
                if (fDate > tDate)
                    return new(0, 400, "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc");

                var query = Scoped()
                    .AsNoTracking();
                if (accountId > 0)
                {
                    query = query.Where(x => x.AccountId == accountId);
                }

                if (fDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= fDate);
                }

                if (tDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt <= tDate);
                }

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in query
                                join account in accounts on log.AccountId equals account.Id
                                select new MRes_LogSessionAccount
                                {
                                    Id = log.Id,
                                    AccountId = log.AccountId,
                                    CreatedAt = log.CreatedAt,
                                    AccountObj = account
                                };

                var data = await queryJoin.OrderByDescending(x => x.Id).Take(1000).ToListAsync();

                res.data = data;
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
