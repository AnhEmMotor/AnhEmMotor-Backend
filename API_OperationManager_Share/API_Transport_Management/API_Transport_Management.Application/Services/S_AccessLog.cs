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
    public interface IS_AccessLog
    {
        Task<ResponseData<MRes_AccessLog>> Create(MReq_AccessLog request);
        Task<ResponseData<MRes_AccessLog>> Update(MReq_AccessLog request);
        Task<ResponseData<int>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<object>> ClearAllAndReseed();
        Task<ResponseData<object>> ClearByAccountId(int accountId);
        Task<ResponseData<MRes_AccessLog>> GetById(int id);
        Task<ResponseData<List<MRes_AccessLog>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_AccessLog>>> GetListByPaging(MReq_AccessLogPaging request);
        Task<ResponseData<List<MRes_AccessLog>>> GetListByFullParam(string sequenceStatus, int accountId, DateTime? byDate, DateTime? fDate, DateTime? tDate);
        Task<ResponseData<object>> CheckSessionIsAvailable(int id, string accessToken);
        Task<ResponseData<MRes_AccessLog>> DisableSessionById(int id, string accessToken);
        Task<ResponseData<MRes_AccessLog>> DisableSessionAllExceptId(int id, string accessToken);
    }

    public class S_AccessLog : IS_AccessLog
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_AccessLog(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<AccessLog> Scoped() => _context.AccessLogs.Where(x => _context.Accounts.Any(a => a.Id == x.AccountId && (a.SupplierId == _currentUser.SupplierId || a.Id == _currentUser.AccountId)));

        public async Task<ResponseData<MRes_AccessLog>> Create(MReq_AccessLog request)
        {
            var res = new ResponseData<MRes_AccessLog>();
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

        public async Task<ResponseData<MRes_AccessLog>> Update(MReq_AccessLog request)
        {
            var res = new ResponseData<MRes_AccessLog>();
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

        public async Task<ResponseData<int>> UpdateStatus(int id, short status, int updatedBy)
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
                    .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy dữ liệu";
                    return res;
                }

                row.Status = status;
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

                _context.AccessLogs.Remove(row);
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

        public async Task<ResponseData<object>> ClearByAccountId(int accountId)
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

        public async Task<ResponseData<MRes_AccessLog>> GetById(int id)
        {
            var res = new ResponseData<MRes_AccessLog>();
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
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_AccessLog>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<List<MRes_AccessLog>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_AccessLog>>();
            try
            {
                res = await GetListByFullParam($"[{status}]", 0, null, null, null);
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

        public async Task<ResponseData<List<MRes_AccessLog>>> GetListByPaging(MReq_AccessLogPaging request)
        {
            var res = new ResponseData<List<MRes_AccessLog>>();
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

                List<short> values;
                try
                {
                    values = string.IsNullOrWhiteSpace(request.SequenceStatus)
                        ? [0, 1]
                        : (JsonConvert.DeserializeObject<List<short>>(
                            request.SequenceStatus.TrimStart().StartsWith('[') ? request.SequenceStatus : $"[{request.SequenceStatus}]") ?? []).Distinct().ToList();
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }
                var query = Scoped()
                    .AsNoTracking()
                    .Where(x => values.Contains(x.Status) && x.Status != -1);
                if (request.AccountId > 0)
                {
                    query = query.Where(x => x.AccountId == request.AccountId);
                }
                var total = await query.CountAsync();
                var size = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = checked((Math.Max(request.Page, 1) - 1) * size);
                res.data = await query.OrderByDescending(x => x.Id)
                    .Skip(offset)
                    .Take(size)
                    .ProjectTo<MRes_AccessLog>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<List<MRes_AccessLog>>> GetListByFullParam(string sequenceStatus, int accountId, DateTime? byDate, DateTime? fDate, DateTime? tDate)
        {
            var res = new ResponseData<List<MRes_AccessLog>>();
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

                List<short> values;
                try
                {
                    values = string.IsNullOrWhiteSpace(sequenceStatus)
                        ? [0, 1]
                        : (JsonConvert.DeserializeObject<List<short>>(
                            sequenceStatus.TrimStart().StartsWith('[') ? sequenceStatus : $"[{sequenceStatus}]") ?? []).Distinct().ToList();
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }
                var query = Scoped()
                    .AsNoTracking()
                    .Where(x => values.Contains(x.Status) && x.Status != -1);
                if (accountId > 0)
                {
                    query = query.Where(x => x.AccountId == accountId);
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
                    .ProjectTo<MRes_AccessLog>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<object>> CheckSessionIsAvailable(int id, string accessToken)
        {
            var res = new ResponseData<object>();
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
                if (!(await Scoped()
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == id && x.AccountId == _currentUser.AccountId && x.Status == 1)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Phiên đăng nhập không còn hiệu lực";
                    return res;
                }

                res.data = true;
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

        public async Task<ResponseData<MRes_AccessLog>> DisableSessionById(int id, string accessToken)
        {
            var res = new ResponseData<MRes_AccessLog>();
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
                    .FirstOrDefaultAsync(x => x.Id == id && x.AccountId == _currentUser.AccountId && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy phiên đăng nhập";
                    return res;
                }

                row.Status = 0;
                await _context.SaveChangesAsync();
                res.data = _mapper.Map<MRes_AccessLog>(row);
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

        public async Task<ResponseData<MRes_AccessLog>> DisableSessionAllExceptId(int id, string accessToken)
        {
            var res = new ResponseData<MRes_AccessLog>();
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
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.AccountId == _currentUser.AccountId && x.Status == 1)
                    .ProjectTo<MRes_AccessLog>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy phiên đăng nhập";
                    return res;
                }

                await Scoped()
                    .Where(x => x.AccountId == _currentUser.AccountId && x.Id != id && x.Status == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (short)0));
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

        private async Task<ResponseData<MRes_AccessLog>> Save(MReq_AccessLog request, bool update)
        {
            var res = new ResponseData<MRes_AccessLog>();
            try
            {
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
                    res.error.message = "Không có quyền ghi phiên tài khoản khác";
                    return res;
                }

                if ((update) && (request.Id <= 0))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "ID cập nhật không hợp lệ";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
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

                using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    AccessLog row;
                    if (update)
                    {
                        row = await Scoped()
                            .FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1 && (x.AccountId == _currentUser.AccountId || _currentUser.AccountType == EN_Account_Type.ADM));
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
                            Id = await _context.AccessLogs.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1
                        };
                        _context.AccessLogs.Add(row);
                    }

                    row.AccountId = request.AccountId;
                    row.DeviceName = request.DeviceName?.Trim();
                    row.DeviceType = request.DeviceType?.Trim();
                    row.BrowserName = request.BrowserName?.Trim();
                    row.UserAgent = request.UserAgent;
                    row.IpPublic = request.IpPublic;
                    row.LocationAddress = request.LocationAddress;
                    row.SystemType = request.SystemType;
                    row.Status = request.Status;
                    row.Timer = DateTime.Now;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = _mapper.Map<MRes_AccessLog>(row);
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
