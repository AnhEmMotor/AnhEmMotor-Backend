using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_AccessFail
    {
        Task<ResponseData<MRes_AccessFail>> Create(MReq_AccessFail request);
        Task<ResponseData<MRes_AccessFail>> Update(MReq_AccessFail request);
        Task<ResponseData<object>> ResetTimeFail(int id);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<object>> ClearAllAndReseed();
        Task<ResponseData<object>> ClearByAccount(string userName);
        Task<ResponseData<MRes_AccessFail>> GetById(int id);
        Task<ResponseData<List<MRes_AccessFail>>> GetListByPaging(MReq_AccessFailPaging request);
        Task<ResponseData<List<MRes_AccessFail>>> GetListByFullParam(string userName, DateTime? byDate, DateTime? fDate, DateTime? tDate);
    }

    public class S_AccessFail : IS_AccessFail
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_AccessFail(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<AccessFail> Scoped() => _context.AccessFails.Where(x => _context.Accounts.Any(a => a.UserName == x.UserName && a.SupplierId == _currentUser.SupplierId));

        public async Task<ResponseData<MRes_AccessFail>> Create(MReq_AccessFail request)
        {
            var res = new ResponseData<MRes_AccessFail>();
            try
            {
                res = await Save(request, false);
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

        public async Task<ResponseData<MRes_AccessFail>> Update(MReq_AccessFail request)
        {
            var res = new ResponseData<MRes_AccessFail>();
            try
            {
                res = await Save(request, true);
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

        public async Task<ResponseData<object>> ResetTimeFail(int id)
        {
            var res = new ResponseData<object>();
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
                    res.error.message = "Không tìm thấy dữ liệu";
                    return res;
                }

                row.TimeActive = 0;
                row.Timer = DateTime.Now;
                await _context.SaveChangesAsync();
                res.data = id;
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

        public async Task<ResponseData<int>> Delete(int id)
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
                    res.error.message = "Không tìm thấy dữ liệu";
                    return res;
                }

                _context.AccessFails.Remove(row);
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

        public async Task<ResponseData<object>> ClearAllAndReseed()
        {
            var res = new ResponseData<object>();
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

        public async Task<ResponseData<object>> ClearByAccount(string userName)
        {
            var res = new ResponseData<object>();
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
                if (string.IsNullOrWhiteSpace(userName))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Tên đăng nhập không hợp lệ";
                    return res;
                }

                res.data = await Scoped()
                    .Where(x => x.UserName == userName.Trim())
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

        public async Task<ResponseData<MRes_AccessFail>> GetById(int id)
        {
            var res = new ResponseData<MRes_AccessFail>();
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
                    .ProjectTo<MRes_AccessFail>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy dữ liệu";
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

        public async Task<ResponseData<List<MRes_AccessFail>>> GetListByPaging(MReq_AccessFailPaging request)
        {
            var res = new ResponseData<List<MRes_AccessFail>>();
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
                if (!string.IsNullOrWhiteSpace(request.UserName))
                {
                    query = query.Where(x => x.UserName == request.UserName.Trim());
                }

                if (request.ByDate.HasValue)
                {
                    var start = request.ByDate.Value.Date;
                    var end = start.AddDays(1);
                    query = query.Where(x => x.Timer >= start && x.Timer < end);
                }

                if (request.FDate.HasValue)
                {
                    query = query.Where(x => x.Timer >= request.FDate);
                }

                if (request.TDate.HasValue)
                {
                    query = query.Where(x => x.Timer <= request.TDate);
                }
                var total = await query.CountAsync();
                var size = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = checked((Math.Max(request.Page, 1) - 1) * size);
                res.data = await query.OrderByDescending(x => x.Id)
                    .Skip(offset)
                    .Take(size)
                    .ProjectTo<MRes_AccessFail>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<List<MRes_AccessFail>>> GetListByFullParam(string userName, DateTime? byDate, DateTime? fDate, DateTime? tDate)
        {
            var res = new ResponseData<List<MRes_AccessFail>>();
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
                if (!string.IsNullOrWhiteSpace(userName))
                {
                    query = query.Where(x => x.UserName == userName.Trim());
                }

                if (byDate.HasValue)
                {
                    var start = byDate.Value.Date;
                    var end = start.AddDays(1);
                    query = query.Where(x => x.Timer >= start && x.Timer < end);
                }

                if (fDate.HasValue)
                {
                    query = query.Where(x => x.Timer >= fDate);
                }

                if (tDate.HasValue)
                {
                    query = query.Where(x => x.Timer <= tDate);
                }

                res.data = await query
                    .OrderByDescending(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_AccessFail>(_mapper.ConfigurationProvider)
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

        private async Task<ResponseData<MRes_AccessFail>> Save(MReq_AccessFail request, bool update)
        {
            var res = new ResponseData<MRes_AccessFail>();
            try
            {
                if ((request == null) || (string.IsNullOrWhiteSpace(request.UserName)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var name = request.UserName.Trim();
                if ((update) && (request.Id <= 0))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "ID cập nhật không hợp lệ";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    if (!(await _context.Accounts.AsNoTracking()
                        .AnyAsync(x => x.UserName == name && x.SupplierId == _currentUser.SupplierId && x.Status != -1)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy tài khoản";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    AccessFail row;
                    if (update)
                    {
                        row = await Scoped()
                            .FirstOrDefaultAsync(x => x.Id == request.Id);
                        if (row == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy dữ liệu";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }
                    }
                    else
                    {
                        row = new()
                        {
                            Id = await _context.AccessFails.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1
                        };
                        _context.AccessFails.Add(row);
                    }

                    row.UserName = name;
                    row.DeviceName = request.DeviceName?.Trim();
                    row.DeviceType = request.DeviceType?.Trim();
                    row.BrowserName = request.BrowserName?.Trim();
                    row.UserAgent = request.UserAgent;
                    row.IpPublic = request.IpPublic;
                    row.SystemType = request.SystemType;
                    row.TimeActive = request.TimeActive;
                    row.Timer = DateTime.Now;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = _mapper.Map<MRes_AccessFail>(row);
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    if (_context.Database.CurrentTransaction != null)
                    {
                        await transaction.RollbackAsync();
                    }

                    throw;
                }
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
