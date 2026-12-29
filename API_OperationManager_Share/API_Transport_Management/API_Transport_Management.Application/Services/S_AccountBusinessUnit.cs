using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;
using System.Linq.Expressions;

namespace API_Transport_Management.Application.Services
{
    public interface IS_AccountBusinessUnit
    {
        Task<ResponseData<object>> PrepareAssignments(Dictionary<Account, string> assignmentsByAccount);
        Task<ResponseData<MRes_AccountBusinessUnit>> Create(MReq_AccountBusinessUnit request);
        Task<ResponseData<List<MRes_AccountBusinessUnit>>> CreateList(MReq_AccountBusinessUnit_List request);
        Task<ResponseData<MRes_AccountBusinessUnit>> Update(MReq_AccountBusinessUnitUpdate request);
        Task<ResponseData<MRes_AccountBusinessUnit>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_AccountBusinessUnit>>> GetListByFullParam(MReq_AccountBusinessUnitFullParam request);
    }

    public class S_AccountBusinessUnit : IS_AccountBusinessUnit
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_AccountBusinessUnit(MainDbContext context, ICurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        private IQueryable<AccountBusinessUnit> Scope() => _context.AccountBusinessUnits
            .Where(x => x.Account.Status != -1 && x.Account.SupplierId == x.BusinessUnit.SupplierId
                && (_currentUser.AccountType == EN_Account_Type.ADM || x.BusinessUnit.SupplierId == _currentUser.SupplierId));

        private static readonly Expression<Func<AccountBusinessUnit, MRes_AccountBusinessUnit>> Projection = x => new MRes_AccountBusinessUnit
        {
            Id = x.Id, AccountId = x.AccountId, BusinessUnitId = x.BusinessUnitId,
            EffectiveFrom = x.EffectiveFrom, EffectiveTo = x.EffectiveTo,
            AccountBusinessUnitManagementObjs = x.AccountBusinessUnitManagements
                .Where(m => m.BusinessUnit.SupplierId == x.Account.SupplierId && m.BusinessUnit.Status != -1)
                .OrderBy(m => m.Id)
                .Select(m => new MRes_AccountBusinessUnitManagement
                {
                    Id = m.Id, AccountBusinessUnitId = m.AccountBusinessUnitId, BusinessUnitId = m.BusinessUnitId,
                    BusinessUnitObj = new Res_CustomIdName { Id = m.BusinessUnit.Id, Name = m.BusinessUnit.Name }
                }).ToList(),
            BusinessUnitObj = new MRes_BusinessUnit
            {
                Id = x.BusinessUnit.Id, SupplierId = x.BusinessUnit.SupplierId,
                Name = x.BusinessUnit.Name, NameSlug = x.BusinessUnit.NameSlug,
                ShortName = x.BusinessUnit.ShortName, Type = x.BusinessUnit.Type,
                AddressText = x.BusinessUnit.AddressText, Latitude = x.BusinessUnit.Latitude,
                Longitude = x.BusinessUnit.Longitude, Polygon = x.BusinessUnit.Polygon,
                Status = x.BusinessUnit.Status, CreatedAt = x.BusinessUnit.CreatedAt,
                CreatedBy = x.BusinessUnit.CreatedBy, UpdatedAt = x.BusinessUnit.UpdatedAt,
                UpdatedBy = x.BusinessUnit.UpdatedBy
            }
        };

        /// <summary>Đồng bộ phân công/quản lý theo danh sách gửi lên; bỏ trống giữ nguyên, [] gỡ hết. Bên gọi giữ transaction và SaveChanges một lần cho toàn batch.</summary>
        public async Task<ResponseData<object>> PrepareAssignments(Dictionary<Account, string> assignmentsByAccount)
        {
            var res = new ResponseData<object>();
            try
            {
                if (assignmentsByAccount == null || assignmentsByAccount.Count == 0)
                    return new(1, 200, "");

                var supplierIds = assignmentsByAccount.Keys.Select(x => x.SupplierId).Distinct().ToList();
                if (supplierIds.Count != 1 || _context.Database.CurrentTransaction == null)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierIds[0], requireAdmin: true);
                if (denied != null) return new(0, denied.StatusCode, denied.Message);

                var requests = assignmentsByAccount.Where(x => !string.IsNullOrWhiteSpace(x.Value)).Select(x => new
                {
                    Account = x.Key,
                    Units = JsonConvert.DeserializeObject<List<MReq_Account_BusinessUnit_Object>>(x.Value) ?? []
                }).ToList();
                if (requests.Count == 0) return new(1, 200, "");
                if (requests.Any(x => x.Units.Any(u => u == null)
                    || x.Units.Select(u => u.BusinessUnitId).Distinct().Count() != x.Units.Count
                    || x.Units.Any(u => u.ManagementBusinessUnitIds != null
                        && u.ManagementBusinessUnitIds.Distinct().Count() != u.ManagementBusinessUnitIds.Count)))
                    return new(0, 400, "Không được trùng đơn vị trực thuộc hoặc đơn vị quản lý trong cùng phân công.");

                var unitIds = requests.SelectMany(x => x.Units)
                    .SelectMany(x => (x.ManagementBusinessUnitIds ?? []).Append(x.BusinessUnitId)).Distinct().ToList();
                if (unitIds.Count > 0 && await _context.BusinessUnits.AsNoTracking()
                    .CountAsync(x => unitIds.Contains(x.Id) && x.SupplierId == supplierIds[0] && x.Status != -1) != unitIds.Count)
                    return new(0, 403, "Đơn vị trực thuộc và đơn vị quản lý phải thuộc cùng Supplier của tài khoản.");

                var accountIds = requests.Where(x => x.Account.Id > 0).Select(x => x.Account.Id).ToList();
                var existing = accountIds.Count == 0 ? [] : await _context.AccountBusinessUnits
                    .Where(x => accountIds.Contains(x.AccountId))
                    .Include(x => x.AccountBusinessUnitManagements).ToListAsync();
                var existingByAccount = existing.ToLookup(x => x.AccountId);
                var existingByAccountUnit = existing.ToLookup(x => (x.AccountId, x.BusinessUnitId));
                var today = DateOnly.FromDateTime(DateTime.Now);
                foreach (var request in requests)
                {
                    var parentUnitIds = request.Units.Select(x => x.BusinessUnitId).ToHashSet();
                    var removed = existingByAccount[request.Account.Id]
                        .Where(x => !parentUnitIds.Contains(x.BusinessUnitId)).ToList();
                    _context.AccountBusinessUnitManagements.RemoveRange(removed.SelectMany(x => x.AccountBusinessUnitManagements));
                    _context.AccountBusinessUnits.RemoveRange(removed);
                    foreach (var unit in request.Units)
                    {
                        var previous = request.Account.Id > 0
                            ? existingByAccountUnit[(request.Account.Id, unit.BusinessUnitId)].OrderBy(x => x.Id).ToList() : [];
                        var assignment = previous.FirstOrDefault();
                        if (assignment == null)
                        {
                            assignment = new AccountBusinessUnit
                            {
                                Account = request.Account, BusinessUnitId = unit.BusinessUnitId, EffectiveFrom = today
                            };
                            if (request.Account.Id == 0)
                                request.Account.AccountBusinessUnits.Add(assignment);
                            else
                                _context.AccountBusinessUnits.Add(assignment);
                        }
                        var requestedManagedIds = (unit.ManagementBusinessUnitIds ?? []).ToHashSet();
                        var managements = previous.SelectMany(x => x.AccountBusinessUnitManagements).ToList();
                        _context.AccountBusinessUnitManagements.RemoveRange(managements
                            .Where(x => !requestedManagedIds.Contains(x.BusinessUnitId)));
                        var managedIds = managements
                            .Select(x => x.BusinessUnitId).ToHashSet();
                        foreach (var managedId in requestedManagedIds)
                            if (managedIds.Add(managedId))
                                assignment.AccountBusinessUnitManagements.Add(new AccountBusinessUnitManagement { BusinessUnitId = managedId });
                    }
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

        public async Task<ResponseData<MRes_AccountBusinessUnit>> Create(MReq_AccountBusinessUnit request)
        {
            var res = new ResponseData<MRes_AccountBusinessUnit>();
            try
            {
                if (request == null)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var result = await CreateList(new MReq_AccountBusinessUnit_List
                {
                    SupplierId = request.SupplierId, AccountId = request.AccountId,
                    JsonData = JsonConvert.SerializeObject(new[] { new MReq_AccountBusinessUnit_Object
                    {
                        BusinessUnitId = request.BusinessUnitId, EffectiveFrom = request.EffectiveFrom,
                        EffectiveTo = request.EffectiveTo
                    } })
                });
                if (result.result != 1)
                    return new(result.result, result.error.code, result.error.message);
                var data = result.data?.FirstOrDefault();
                if (data == null)
                    return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);
                res.data = data;
                res.result = 1;
                res.error.code = 201;
                res.error.message = MessageErrorConstants.CREATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        public async Task<ResponseData<List<MRes_AccountBusinessUnit>>> CreateList(MReq_AccountBusinessUnit_List request)
        {
            var res = new ResponseData<List<MRes_AccountBusinessUnit>>();
            try
            {
                if (request == null || request.SupplierId <= 0 || request.AccountId <= 0 || string.IsNullOrWhiteSpace(request.JsonData))
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
                if (denied != null) return denied;
                List<MReq_AccountBusinessUnit_Object> items;
                try { items = JsonConvert.DeserializeObject<List<MReq_AccountBusinessUnit_Object>>(request.JsonData) ?? []; }
                catch (JsonException) { return new(0, 400, "Dữ liệu JSON không đúng định dạng"); }
                if (items.Count > 1000 || items.Any(x => x == null || x.BusinessUnitId <= 0 || !x.EffectiveFrom.HasValue || x.EffectiveFrom > x.EffectiveTo))
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                if (items.GroupBy(x => x.BusinessUnitId).Any(g => g.Count() > 1))
                    return new(0, 400, "Danh sách gửi lên có đơn vị phân công trùng lặp");
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (!await _context.Accounts.AsNoTracking().AnyAsync(x => x.Id == request.AccountId && x.SupplierId == request.SupplierId && x.Status != -1))
                        return new(0, 400, "Tài khoản không tồn tại hoặc khác Supplier");
                    // Danh sách rỗng không thay đổi bất kỳ phân công nào.
                    if (items.Count == 0)
                    {
                        await transaction.CommitAsync();
                        res.result = 1;
                        res.data = [];
                        return res;
                    }
                    var unitIds = items.Select(x => x.BusinessUnitId).Distinct().ToArray();
                    if (await _context.BusinessUnits.AsNoTracking().CountAsync(x => unitIds.Contains(x.Id) && x.SupplierId == request.SupplierId && x.Status == 1) != unitIds.Length)
                        return new(0, 400, "Có đơn vị không tồn tại, không hoạt động hoặc khác Supplier");
                    var history = await _context.AccountBusinessUnits
                        .Where(x => x.AccountId == request.AccountId && unitIds.Contains(x.BusinessUnitId)).ToListAsync();
                    var byUnit = history.ToLookup(x => x.BusinessUnitId);
                    // Kiểm tra cả batch trước khi sửa ngày của các kỳ cũ.
                    foreach (var item in items)
                    {
                        if (byUnit[item.BusinessUnitId].Any(x => x.EffectiveFrom >= item.EffectiveFrom.Value))
                            return new(0, 400, $"Đơn vị {item.BusinessUnitId}: ngày bắt đầu mới phải sau ngày bắt đầu của các phân công đã có");
                    }
                    var additions = new List<AccountBusinessUnit>(items.Count);
                    foreach (var item in items)
                    {
                        var start = item.EffectiveFrom.Value;
                        foreach (var old in byUnit[item.BusinessUnitId])
                            if (!old.EffectiveTo.HasValue || old.EffectiveTo.Value >= start)
                                old.EffectiveTo = start.AddDays(-1);
                        additions.Add(new AccountBusinessUnit
                        {
                            AccountId = request.AccountId, BusinessUnitId = item.BusinessUnitId,
                            EffectiveFrom = start, EffectiveTo = item.EffectiveTo
                        });
                    }
                    // Id dùng Identity như luồng AssignBusinessUnits đang chạy.
                    _context.AccountBusinessUnits.AddRange(additions);
                    await _context.SaveChangesAsync();
                    var ids = additions.Select(x => x.Id).ToArray();
                    res.data = await Scope().AsNoTracking().Where(x => ids.Contains(x.Id)).OrderBy(x => x.Id).Select(Projection).ToListAsync();
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        public async Task<ResponseData<MRes_AccountBusinessUnit>> Update(MReq_AccountBusinessUnitUpdate request)
        {
            var res = new ResponseData<MRes_AccountBusinessUnit>();
            try
            {
                if (request == null || request.Id <= 0 || request.SupplierId <= 0 || !request.EffectiveFrom.HasValue || request.EffectiveFrom > request.EffectiveTo)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
                if (denied != null) return denied;
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var data = await Scope().FirstOrDefaultAsync(x => x.Id == request.Id && x.BusinessUnit.SupplierId == request.SupplierId);
                    if (data == null) return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);
                    var overlaps = await _context.AccountBusinessUnits.AsNoTracking().AnyAsync(x => x.Id != data.Id
                        && x.AccountId == data.AccountId && x.BusinessUnitId == data.BusinessUnitId
                        && (!request.EffectiveTo.HasValue || x.EffectiveFrom <= request.EffectiveTo.Value)
                        && (!x.EffectiveTo.HasValue || x.EffectiveTo.Value >= request.EffectiveFrom.Value));
                    if (overlaps) return new(0, 400, "Khoảng hiệu lực cập nhật chồng lấn với phân công khác");
                    data.EffectiveFrom = request.EffectiveFrom.Value;
                    data.EffectiveTo = request.EffectiveTo;
                    await _context.SaveChangesAsync();
                    res.data = await Scope().AsNoTracking().Where(x => x.Id == data.Id).Select(Projection).FirstOrDefaultAsync();
                    if (res.data == null) return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        public async Task<ResponseData<MRes_AccountBusinessUnit>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_AccountBusinessUnit>();
            try
            {
                if (id <= 0 || supplierId <= 0) return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId);
                if (denied != null) return denied;
                res.data = await Scope().AsNoTracking().Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId).Select(Projection).FirstOrDefaultAsync();
                if (res.data == null) return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);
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

        public async Task<ResponseData<List<MRes_AccountBusinessUnit>>> GetListByFullParam(MReq_AccountBusinessUnitFullParam request)
        {
            var res = new ResponseData<List<MRes_AccountBusinessUnit>>();
            try
            {
                if (request == null || request.SupplierId <= 0 || request.Id <= 0 || request.AccountId <= 0 || request.FromDate > request.ToDate)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null) return denied;
                var businessUnitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? []
                    : JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                if (businessUnitIds.Count == 0)
                {
                    res.result = 1;
                    res.data = [];
                    res.data2nd = 0;
                    return res;
                }
                var query = Scope().AsNoTracking()
                    .Where(x => x.BusinessUnit.SupplierId == request.SupplierId && businessUnitIds.Contains(x.BusinessUnitId));
                if (request.Id.HasValue) query = query.Where(x => x.Id == request.Id.Value);
                if (request.AccountId.HasValue) query = query.Where(x => x.AccountId == request.AccountId.Value);
                if (request.FromDate.HasValue) query = query.Where(x => !x.EffectiveTo.HasValue || x.EffectiveTo.Value >= request.FromDate.Value);
                if (request.ToDate.HasValue) query = query.Where(x => x.EffectiveFrom <= request.ToDate.Value);
                res.data = await query.OrderByDescending(x => x.EffectiveFrom).ThenByDescending(x => x.Id)
                    .Select(Projection).ToListAsync();
                res.data2nd = res.data.Count;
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
