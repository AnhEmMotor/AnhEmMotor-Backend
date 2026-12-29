using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Models.Enums;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Notification
    {
        Task<int> AddForBusiness(List<MReq_Notification_AccountId> requests, int supplierId);
        Task<ResponseData<string>> CreateByAccountId(MReq_Notification_AccountId request, int createdBy);
        Task<ResponseData<string>> CreateByGroupPermitId(MReq_Notification_GroupPermit request, int createdBy);
        Task<ResponseData<string>> CreateByListAccountId(MReq_Notification_ListAccountId request, int createdBy);
        Task<ResponseData<string>> CreateByListGroupPermitId(MReq_Notification_ListGroupPermit request, int createdBy);
        Task<ResponseData<MRes_Notification>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<string>> UpdateListStatus(int accountId, short status);
        Task<ResponseData<List<MRes_Notification>>> GetListByAccountId(int accountId);
        Task<ResponseData<MRes_Notification>> GetById(int id);
        Task<ResponseData<int>> CountUnread(int accountId);
        Task<ResponseData<List<MRes_Notification>>> GetListById(int accountId, string sequenceStatus, int startId, int recordNumber = 10);
    }

    public class S_Notification : IS_Notification
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_Notification(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        /// <summary>Thêm thông báo và bộ đếm vào transaction hiện có; Service nghiệp vụ chịu trách nhiệm lưu và commit.</summary>
        public async Task<int> AddForBusiness(List<MReq_Notification_AccountId> requests, int supplierId)
        {
            if (_context.Database.CurrentTransaction == null)
            {
                throw new InvalidOperationException("Thông báo nghiệp vụ phải được ghi trong transaction của nghiệp vụ.");
            }

            var rows = requests.Where(x => x.AccountId != _currentUser.AccountId)
                .DistinctBy(x => (x.AccountId, x.Title, x.Description, x.ActionUrl))
                .ToList();
            if (rows.Count == 0)
            {
                return 0;
            }

            var accountIds = rows.Select(x => x.AccountId).Distinct().ToList();
            var allowedAccountIds = (await _context.Accounts.AsNoTracking()
                .Where(x => accountIds.Contains(x.Id) && x.Status == 1
                    && (x.SupplierId == supplierId || x.AccountType == EN_Account_Type.ADM))
                .Select(x => x.Id).ToListAsync()).ToHashSet();
            rows = rows.Where(x => allowedAccountIds.Contains(x.AccountId)).ToList();
            if (rows.Count == 0)
            {
                return 0;
            }

            accountIds = rows.Select(x => x.AccountId).Distinct().ToList();
            var counters = await _context.UnReadNotifies.Where(x => accountIds.Contains(x.AccountId))
                .ToDictionaryAsync(x => x.AccountId);
            foreach (var entry in _context.ChangeTracker.Entries<UnReadNotify>().Where(x => x.State == EntityState.Added))
            {
                counters.TryAdd(entry.Entity.AccountId, entry.Entity);
            }

            var counts = await _context.Notifications.AsNoTracking()
                .Where(x => accountIds.Contains(x.AccountId) && x.Status == (short)EN_Notification_Status.Unread)
                .GroupBy(x => x.AccountId)
                .Select(x => new { AccountId = x.Key, Count = x.Count() })
                .ToDictionaryAsync(x => x.AccountId, x => x.Count);

            var now = DateTime.Now;
            _context.Notifications.AddRange(rows.Select(x => new Notification
            {
                AccountId = x.AccountId,
                Title = x.Title,
                Description = x.Description,
                ActionUrl = x.ActionUrl,
                Status = (short)EN_Notification_Status.Unread,
                CreatedAt = now,
                CreatedBy = _currentUser.AccountId
            }));

            var pendingCounts = _context.ChangeTracker.Entries<Notification>()
                .Where(x => x.State == EntityState.Added && x.Entity.Status == (short)EN_Notification_Status.Unread)
                .GroupBy(x => x.Entity.AccountId).ToDictionary(x => x.Key, x => x.Count());
            foreach (var accountId in accountIds)
            {
                if (!counters.TryGetValue(accountId, out var counter))
                {
                    counter = new UnReadNotify { AccountId = accountId };
                    _context.UnReadNotifies.Add(counter);
                }

                counter.CountUnread = counts.GetValueOrDefault(accountId) + pendingCounts.GetValueOrDefault(accountId);
            }

            return rows.Count;
        }

        public async Task<ResponseData<string>> CreateByAccountId(MReq_Notification_AccountId request, int createdBy)
        {
            var res = new ResponseData<string>();
            try
            {
                res = await Create(request, request == null ? [] : [request.AccountId]);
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

        public async Task<ResponseData<string>> CreateByGroupPermitId(MReq_Notification_GroupPermit request, int createdBy)
        {
            var res = new ResponseData<string>();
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

                var groupIds = new List<int> { request.GroupPermitId };
                if (groupIds.Count == 0 || groupIds.Count > 1000 || groupIds.Any(x => x <= 0))
                    return new(0, 400, "Danh sách nhóm không hợp lệ");

                var groupCount = await _context.GroupPermits.AsNoTracking()
                    .CountAsync(x => groupIds.Contains(x.Id) && x.Status == 1);

                if (groupCount != groupIds.Distinct().Count())
                    return new(0, 400, "Nhóm quyền không tồn tại hoặc không hoạt động");

                var recipients = await _context.GroupPermitAccounts.AsNoTracking()
                    .Where(x => groupIds.Contains(x.GroupPermitId)
                        && _context.Accounts.Any(a => a.Id == x.AccountId && a.SupplierId == _currentUser.SupplierId && a.Status == 1))
                    .Select(x => x.AccountId)
                    .Distinct()
                    .Take(1001)
                    .ToListAsync();

                if (recipients.Count > 1000)
                    return new(0, 400, "Mỗi lô tối đa 1.000 người nhận");

                res = await Create(request, recipients);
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

        public async Task<ResponseData<string>> CreateByListAccountId(MReq_Notification_ListAccountId request, int createdBy)
        {
            var res = new ResponseData<string>();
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

                List<int> ids;
                try
                {
                    ids = JsonConvert.DeserializeObject<List<int>>(
                        string.IsNullOrWhiteSpace(request.JsonDataAccount) ? "[]" :
                        request.JsonDataAccount.TrimStart().StartsWith('[') ? request.JsonDataAccount : $"[{request.JsonDataAccount}]") ?? [];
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

                res = await Create(request, ids);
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

        public async Task<ResponseData<string>> CreateByListGroupPermitId(MReq_Notification_ListGroupPermit request, int createdBy)
        {
            var res = new ResponseData<string>();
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

                List<int> ids;
                try
                {
                    ids = JsonConvert.DeserializeObject<List<int>>(
                        string.IsNullOrWhiteSpace(request.JsonDataGroupPermit) ? "[]" :
                        request.JsonDataGroupPermit.TrimStart().StartsWith('[') ? request.JsonDataGroupPermit : $"[{request.JsonDataGroupPermit}]") ?? [];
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

                var groupIds = ids;
                if (groupIds.Count == 0 || groupIds.Count > 1000 || groupIds.Any(x => x <= 0))
                    return new(0, 400, "Danh sách nhóm không hợp lệ");

                var groupCount = await _context.GroupPermits.AsNoTracking()
                    .CountAsync(x => groupIds.Contains(x.Id) && x.Status == 1);

                if (groupCount != groupIds.Distinct().Count())
                    return new(0, 400, "Nhóm quyền không tồn tại hoặc không hoạt động");

                var recipients = await _context.GroupPermitAccounts.AsNoTracking()
                    .Where(x => groupIds.Contains(x.GroupPermitId)
                        && _context.Accounts.Any(a => a.Id == x.AccountId && a.SupplierId == _currentUser.SupplierId && a.Status == 1))
                    .Select(x => x.AccountId)
                    .Distinct()
                    .Take(1001)
                    .ToListAsync();

                if (recipients.Count > 1000)
                    return new(0, 400, "Mỗi lô tối đa 1.000 người nhận");

                res = await Create(request, recipients);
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

        private async Task<ResponseData<string>> Create(MReq_Notification request, List<int> recipients)
        {
            var res = new ResponseData<string>();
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
                if (((((request == null) || (string.IsNullOrWhiteSpace(request.Title))) || (request.Title.Length > 50)) || ((request.Description?.Length ?? 0) > 500)) || ((request.ActionUrl?.Length ?? 0) > 55))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu thông báo không hợp lệ";
                    return res;
                }

                var ids = recipients.Distinct().ToList();
                if ((ids.Count <= 0) || (ids.Count > 1000))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách người nhận rỗng hoặc vượt giới hạn";
                    return res;
                }

                var accountIds = ids.Distinct().ToArray();
                if (accountIds.Length == 0 || accountIds.Any(x => x <= 0))
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountCount = await _context.Accounts.AsNoTracking()
                    .CountAsync(x => accountIds.Contains(x.Id)
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (accountCount != accountIds.Length)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");
                using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    var rows = ids.Select(id => new Notification { AccountId = id, Title = request.Title.Trim(), Description = request.Description?.Trim(), ActionUrl = request.ActionUrl?.Trim(), Status = 1, CreatedAt = DateTime.Now, CreatedBy = _currentUser.AccountId }).ToList();
                    var counters = await _context.UnReadNotifies.Where(x => ids.Contains(x.AccountId))
                        .ToDictionaryAsync(x => x.AccountId);
                    var counts = await _context.Notifications.AsNoTracking()
                        .Where(x => ids.Contains(x.AccountId) && x.Status == 1)
                        .GroupBy(x => x.AccountId)
                        .Select(g => new { AccountId = g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.AccountId, x => x.Count);
                    var missing = new List<UnReadNotify>();
                    foreach (var id in ids)
                    {
                        var count = counts.GetValueOrDefault(id) + 1;
                        if (counters.TryGetValue(id, out var counter))
                        {
                            counter.CountUnread = count;
                        }
                        else
                        {
                            missing.Add(new() { AccountId = id, CountUnread = count });
                        }
                    }

                    _context.Notifications.AddRange(rows);
                    _context.UnReadNotifies.AddRange(missing);
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    res.data = $"Đã tạo {rows.Count} thông báo";
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    await tx.RollbackAsync();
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

        public async Task<ResponseData<MRes_Notification>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_Notification>();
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
                if (!(status is -1 or 1 or 2))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trạng thái thông báo không hợp lệ";
                    return res;
                }

                using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    var row = await _context.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.AccountId == _currentUser.AccountId && x.Status != -1);
                    if (row == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy thông báo";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await tx.RollbackAsync();
                        }

                        return res;
                    }

                    var unread = await _context.Notifications.AsNoTracking()
                        .CountAsync(x => x.AccountId == _currentUser.AccountId && x.Status == 1);
                    var counter = await _context.UnReadNotifies.FirstOrDefaultAsync(x => x.AccountId == _currentUser.AccountId);
                    var count = unread + (status == 1 ? 1 : 0) - (row.Status == 1 ? 1 : 0);
                    if (counter == null)
                    {
                        _context.UnReadNotifies.Add(new() { AccountId = _currentUser.AccountId, CountUnread = count });
                    }
                    else
                    {
                        counter.CountUnread = count;
                    }

                    row.Status = status;
                    row.UpdatedAt = DateTime.Now;
                    row.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    res.data = _mapper.Map<MRes_Notification>(row);
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    await tx.RollbackAsync();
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

        public async Task<ResponseData<string>> UpdateListStatus(int accountId, short status)
        {
            var res = new ResponseData<string>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                    return new(0, 400, accessError.Message);

                if (accountId != _currentUser.AccountId)
                    return new(0, 400, "Chỉ được truy cập thông báo của chính bạn");
                if (!(status is -1 or 1 or 2))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trạng thái thông báo không hợp lệ";
                    return res;
                }

                using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    var now = DateTime.Now;
                    await _context.Notifications.Where(x => x.AccountId == accountId && x.Status != -1)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status)
                        .SetProperty(x => x.UpdatedAt, now)
                        .SetProperty(x => x.UpdatedBy, _currentUser.AccountId));
                    var count = await _context.Notifications.AsNoTracking()
                        .CountAsync(x => x.AccountId == accountId && x.Status == 1);
                    var counter = await _context.UnReadNotifies.FirstOrDefaultAsync(x => x.AccountId == accountId);
                    if (counter == null)
                    {
                        _context.UnReadNotifies.Add(new() { AccountId = accountId, CountUnread = count });
                    }
                    else
                    {
                        counter.CountUnread = count;
                    }

                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    res.data = "Đã cập nhật trạng thái thông báo";
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    await tx.RollbackAsync();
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

        public async Task<ResponseData<List<MRes_Notification>>> GetListByAccountId(int accountId)
        {
            var res = new ResponseData<List<MRes_Notification>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                    return new(0, 400, accessError.Message);

                if (accountId != _currentUser.AccountId)
                    return new(0, 400, "Chỉ được truy cập thông báo của chính bạn");
                res.data = await _context.Notifications.AsNoTracking()
                    .Where(x => x.AccountId == accountId && x.Status != -1)
                    .OrderByDescending(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_Notification>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<MRes_Notification>> GetById(int id)
        {
            var res = new ResponseData<MRes_Notification>();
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
                var row = await _context.Notifications.AsNoTracking()
                    .Where(x => x.Id == id && x.AccountId == _currentUser.AccountId && x.Status != -1)
                    .ProjectTo<MRes_Notification>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy thông báo";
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

        public async Task<ResponseData<int>> CountUnread(int accountId)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                    return new(0, 400, accessError.Message);

                if (accountId != _currentUser.AccountId)
                    return new(0, 400, "Chỉ được truy cập thông báo của chính bạn");
                res.data = await _context.Notifications.AsNoTracking()
                    .CountAsync(x => x.AccountId == accountId && x.Status == 1);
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

        public async Task<ResponseData<List<MRes_Notification>>> GetListById(int accountId, string sequenceStatus, int startId, int recordNumber = 10)
        {
            var res = new ResponseData<List<MRes_Notification>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                    return new(0, 400, accessError.Message);

                if (accountId != _currentUser.AccountId)
                    return new(0, 400, "Chỉ được truy cập thông báo của chính bạn");
                List<int> statuses;
                try
                {
                    statuses = string.IsNullOrWhiteSpace(sequenceStatus)
                        ? [1, 2]
                        : (JsonConvert.DeserializeObject<List<int>>(
                            sequenceStatus.TrimStart().StartsWith('[') ? sequenceStatus : $"[{sequenceStatus}]") ?? []).Distinct().ToList();
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }

                var query = _context.Notifications.AsNoTracking()
                    .Where(x => x.AccountId == accountId && x.Status != -1 && statuses.Contains(x.Status));
                if (startId > 0)
                {
                    query = query.Where(x => x.Id < startId);
                }

                var size = Math.Clamp(recordNumber > 0 ? recordNumber : 20, 1, 1000);

                res.data = await query.OrderByDescending(x => x.Id)
                    .Take(size)
                    .ProjectTo<MRes_Notification>(_mapper.ConfigurationProvider)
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
