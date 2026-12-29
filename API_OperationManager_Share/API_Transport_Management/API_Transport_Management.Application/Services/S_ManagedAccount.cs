using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_ManagedAccount
    {
        Task<ResponseData<MRes_ManagedAccount>> Create(MReq_ManagedAccount request);
        Task<ResponseData<MRes_ManagedAccount>> Update(MReq_ManagedAccount request);
        Task<ResponseData<object>> CreateListByManagerAccountId(int managerAccountId, string jsonlstAccountId, int updatedBy);
        Task<ResponseData<object>> CreateListByAccountId(int accountId, string jsonlstManagerAccountId, int updatedBy);
        Task<ResponseData<object>> UpdateListByManagerAccountId(int managerAccountId, string jsonlstAccountId, int updatedBy);
        Task<ResponseData<object>> UpdateListByAccountId(int accountId, string jsonlstManagerAccountId, int updatedBy);
        Task<ResponseData<MRes_ManagedAccount>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<List<MRes_ManagedAccount>>> UpdateStatusList(string sequenceIds, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<int>> DeleteAllByManagerId(int managerAccountId);
        Task<ResponseData<int>> DeleteAllByAccountId(int accountId);
        Task<ResponseData<MRes_ManagedAccount>> GetById(int id);
        Task<ResponseData<List<MRes_ManagedAccount>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_ManagedAccount>>> GetListBySequenceStatusManagerAccountIdAccountId(string sequenceStatus, int? managerAccountId, int? accountId);
    }

    public class S_ManagedAccount : IS_ManagedAccount
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_ManagedAccount(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<ManagedAccount> Scoped() => _context.ManagedAccounts.Where(x => _context.Accounts.Any(a => a.Id == x.AccountId && a.SupplierId == _currentUser.SupplierId && a.Status != -1) && _context.Accounts.Any(a => a.Id == x.ManagerAccountId && a.SupplierId == _currentUser.SupplierId && a.Status != -1));

        public async Task<ResponseData<MRes_ManagedAccount>> Create(MReq_ManagedAccount request)
        {
            var res = new ResponseData<MRes_ManagedAccount>();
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

        public async Task<ResponseData<MRes_ManagedAccount>> Update(MReq_ManagedAccount request)
        {
            var res = new ResponseData<MRes_ManagedAccount>();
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

        public async Task<ResponseData<object>> CreateListByManagerAccountId(int managerAccountId, string jsonlstAccountId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await SaveList(managerAccountId, jsonlstAccountId, true, false);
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

        public async Task<ResponseData<object>> CreateListByAccountId(int accountId, string jsonlstManagerAccountId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await SaveList(accountId, jsonlstManagerAccountId, false, false);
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

        public async Task<ResponseData<object>> UpdateListByManagerAccountId(int managerAccountId, string jsonlstAccountId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await SaveList(managerAccountId, jsonlstAccountId, true, true);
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

        public async Task<ResponseData<object>> UpdateListByAccountId(int accountId, string jsonlstManagerAccountId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await SaveList(accountId, jsonlstManagerAccountId, false, true);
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

        private async Task<ResponseData<object>> SaveList(int owner, string json, bool byManager, bool replace)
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
                List<int> ids;
                try
                {
                    ids = JsonConvert.DeserializeObject<List<int>>(
                        string.IsNullOrWhiteSpace(json) ? "[]" :
                        json.TrimStart().StartsWith('[') ? json : $"[{json}]") ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }

                if ((!replace && ids.Count == 0) || ids.Any(x => x <= 0))
                    return new(0, 400, "Danh sách ID không hợp lệ");

                if (ids.Distinct().Count() != ids.Count)
                    return new(0, 400, "Danh sách ID bị trùng lặp");

                if (ids.Count > 1000)
                    return new(0, 400, "Mỗi lô tối đa 1.000 bản ghi");
                var idSet = ids.ToHashSet();
                if (ids.Contains(owner))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không thể tự quản lý tài khoản";
                    return res;
                }

                var accountIds = ids.Append(owner).Distinct().ToArray();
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
                    var existing = await Scoped()
                        .Where(x => byManager ? x.ManagerAccountId == owner : x.AccountId == owner)
                        .ToListAsync();
                    var byKey = existing.Where(x => x.Status != -1)
                        .ToLookup(x => byManager ? x.AccountId : x.ManagerAccountId);
                    if (replace)
                    {
                        foreach (var item in existing)
                        {
                            if (!idSet.Contains(byManager ? item.AccountId : item.ManagerAccountId))
                            {
                                item.Status = -1;
                            }
                        }
                    }

                    var max = await _context.ManagedAccounts.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var rows = ids.Where(x => !byKey.Contains(x))
                        .Select(x => new ManagedAccount { Id = ++max, ManagerAccountId = byManager ? owner : x, AccountId = byManager ? x : owner, Status = 1, CreatedAt = DateTime.Now, CreatedBy = _currentUser.AccountId }).ToList();
                    _context.ManagedAccounts.AddRange(rows);
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    res.data = rows.Count;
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

        public async Task<ResponseData<MRes_ManagedAccount>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_ManagedAccount>();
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
                await _context.SaveChangesAsync();

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from item in Scoped().AsNoTracking().Where(x => x.Id == row.Id)
                                join account in accounts on item.AccountId equals account.Id
                                join manager in accounts on item.ManagerAccountId equals manager.Id
                                select new MRes_ManagedAccount
                                {
                                    Id = item.Id,
                                    ManagerAccountId = item.ManagerAccountId,
                                    AccountId = item.AccountId,
                                    Status = item.Status,
                                    CreatedAt = item.CreatedAt,
                                    CreatedBy = item.CreatedBy,
                                    ManagerAccountObj = manager,
                                    AccountObj = account
                                };

                var responseData = await queryJoin.FirstOrDefaultAsync();
                if (responseData == null)
                    return new(0, 400, "Không tìm thấy dữ liệu");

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

        public async Task<ResponseData<List<MRes_ManagedAccount>>> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = new ResponseData<List<MRes_ManagedAccount>>();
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
                        string.IsNullOrWhiteSpace(sequenceIds) ? "[]" :
                        sequenceIds.TrimStart().StartsWith('[') ? sequenceIds : $"[{sequenceIds}]") ?? [];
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
                var rows = await Scoped()
                    .Where(x => ids.Contains(x.Id) && x.Status != -1)
                    .ToListAsync();
                if (rows.Count != ids.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách không đầy đủ hoặc khác doanh nghiệp";
                    return res;
                }

                foreach (var row in rows)
                {
                    row.Status = status;
                }

                await _context.SaveChangesAsync();

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from item in Scoped().AsNoTracking().Where(x => ids.Contains(x.Id))
                                join account in accounts on item.AccountId equals account.Id
                                join manager in accounts on item.ManagerAccountId equals manager.Id
                                select new MRes_ManagedAccount
                                {
                                    Id = item.Id,
                                    ManagerAccountId = item.ManagerAccountId,
                                    AccountId = item.AccountId,
                                    Status = item.Status,
                                    CreatedAt = item.CreatedAt,
                                    CreatedBy = item.CreatedBy,
                                    ManagerAccountObj = manager,
                                    AccountObj = account
                                };

                var data = await queryJoin.OrderBy(x => x.Id).ToListAsync();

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

                _context.ManagedAccounts.Remove(row);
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

        public async Task<ResponseData<int>> DeleteAllByManagerId(int managerAccountId)
        {
            var res = new ResponseData<int>();
            try
            {
                res = await DeleteByOwner(managerAccountId, true);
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

        public async Task<ResponseData<int>> DeleteAllByAccountId(int accountId)
        {
            var res = new ResponseData<int>();
            try
            {
                res = await DeleteByOwner(accountId, false);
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

        private async Task<ResponseData<int>> DeleteByOwner(int id, bool byManager)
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
                if (id <= 0)
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountExists = await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.Id == id
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (!accountExists)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");
                res.data = await Scoped()
                    .Where(x => byManager ? x.ManagerAccountId == id : x.AccountId == id)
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

        public async Task<ResponseData<MRes_ManagedAccount>> GetById(int id)
        {
            var res = new ResponseData<MRes_ManagedAccount>();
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

                var queryJoin = from item in Scoped().AsNoTracking().Where(x => x.Id == id && x.Status != -1)
                                join account in accounts on item.AccountId equals account.Id
                                join manager in accounts on item.ManagerAccountId equals manager.Id
                                select new MRes_ManagedAccount
                                {
                                    Id = item.Id,
                                    ManagerAccountId = item.ManagerAccountId,
                                    AccountId = item.AccountId,
                                    Status = item.Status,
                                    CreatedAt = item.CreatedAt,
                                    CreatedBy = item.CreatedBy,
                                    ManagerAccountObj = manager,
                                    AccountObj = account
                                };

                var row = await queryJoin.FirstOrDefaultAsync();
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

        public async Task<ResponseData<List<MRes_ManagedAccount>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_ManagedAccount>>();
            try
            {
                res = await GetListBySequenceStatusManagerAccountIdAccountId($"[{status}]", null, null);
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

        public async Task<ResponseData<List<MRes_ManagedAccount>>> GetListBySequenceStatusManagerAccountIdAccountId(string sequenceStatus, int? managerAccountId, int? accountId)
        {
            var res = new ResponseData<List<MRes_ManagedAccount>>();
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
                List<short> statuses;
                try
                {
                    statuses = string.IsNullOrWhiteSpace(sequenceStatus)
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
                    .Where(x => statuses.Contains(x.Status) && x.Status != -1);
                if (managerAccountId > 0)
                {
                    query = query.Where(x => x.ManagerAccountId == managerAccountId);
                }

                if (accountId > 0)
                {
                    query = query.Where(x => x.AccountId == accountId);
                }

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from item in query
                                join account in accounts on item.AccountId equals account.Id
                                join manager in accounts on item.ManagerAccountId equals manager.Id
                                select new MRes_ManagedAccount
                                {
                                    Id = item.Id,
                                    ManagerAccountId = item.ManagerAccountId,
                                    AccountId = item.AccountId,
                                    Status = item.Status,
                                    CreatedAt = item.CreatedAt,
                                    CreatedBy = item.CreatedBy,
                                    ManagerAccountObj = manager,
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

        private async Task<ResponseData<MRes_ManagedAccount>> Save(MReq_ManagedAccount request, bool update)
        {
            var res = new ResponseData<MRes_ManagedAccount>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                if (request.ManagerAccountId == request.AccountId)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không thể tự quản lý tài khoản";
                    return res;
                }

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
                var accountIds = new[] { request.ManagerAccountId, request.AccountId }.Distinct().ToArray();
                if (accountIds.Length == 0 || accountIds.Any(x => x <= 0))
                    return new(0, 400, "Danh sách tài khoản không hợp lệ");

                var accountCount = await _context.Accounts.AsNoTracking()
                    .CountAsync(x => accountIds.Contains(x.Id)
                        && (x.SupplierId == _currentUser.SupplierId || x.Id == _currentUser.AccountId)
                        && x.Status != -1);

                if (accountCount != accountIds.Length)
                    return new(0, 400, "Tài khoản không tồn tại hoặc khác doanh nghiệp");

                using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    if (await _context.ManagedAccounts.AsNoTracking()
                        .AnyAsync(x => x.ManagerAccountId == request.ManagerAccountId && x.AccountId == request.AccountId && x.Status != -1 && (!update || x.Id != request.Id)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Quan hệ quản lý đã tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    ManagedAccount data;
                    if (update)
                    {
                        data = await Scoped()
                            .FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
                        if (data == null)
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
                        data = new()
                        {
                            Id = await _context.ManagedAccounts.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1,
                            CreatedAt = DateTime.Now,
                            CreatedBy = _currentUser.AccountId
                        };
                        _context.ManagedAccounts.Add(data);
                    }

                    data.ManagerAccountId = request.ManagerAccountId;
                    data.AccountId = request.AccountId;
                    data.Status = request.Status;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    var accounts = _context.Accounts.AsNoTracking()
                        .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                    var queryJoin = from item in Scoped().AsNoTracking().Where(x => x.Id == data.Id)
                                    join account in accounts on item.AccountId equals account.Id
                                    join manager in accounts on item.ManagerAccountId equals manager.Id
                                    select new MRes_ManagedAccount
                                    {
                                        Id = item.Id,
                                        ManagerAccountId = item.ManagerAccountId,
                                        AccountId = item.AccountId,
                                        Status = item.Status,
                                        CreatedAt = item.CreatedAt,
                                        CreatedBy = item.CreatedBy,
                                        ManagerAccountObj = manager,
                                        AccountObj = account
                                    };

                    var responseData = await queryJoin.FirstOrDefaultAsync();
                    if (responseData == null)
                        return new(0, 400, "Không tìm thấy dữ liệu");

                    res.data = responseData;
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
