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
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq.Expressions;
using static API_Transport_Management.Application.Services.PermissionData;

namespace API_Transport_Management.Application.Services
{
    public interface IS_GroupPermitAction
    {
        Task<ResponseData<object>> Update(string jsonlstActionId, int groupPermitId, int updatedBy);
        Task<ResponseData<List<int>>> GetListByGroupPermitId(int groupPermitId);
        Task<ResponseData<List<int>>> GetListByListGroupPermitId(string listGroupPermitId);
    }

    /// <summary>Đồng bộ quyền nhóm xuống AccountAction theo cơ chế snapshot của VietLao.</summary>
    public class S_GroupPermitAction : IS_GroupPermitAction
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _user;

        public S_GroupPermitAction(MainDbContext context, ICurrentUser user)
        {
            _context = context;
            _user = user;
        }

        public async Task<ResponseData<object>> Update(string jsonlstActionId, int groupPermitId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (groupPermitId <= 0 || !TryIds(jsonlstActionId, out var actionIds, true))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var permit = await _context.GroupPermits.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == groupPermitId && x.SupplierId > 0 && (_user.AccountType == EN_Account_Type.ADM || x.SupplierId == _user.SupplierId) && x.Status != -1);
                    if (permit == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (actionIds.Count > 0 && await _context.Actions.AsNoTracking()
                        .CountAsync(x => actionIds.Contains(x.Id)) != actionIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Có thao tác không tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    // Luôn lấy thành viên, kể cả khi nhóm chưa từng có quyền.
                    var memberIds = await _context.GroupPermitAccounts.AsNoTracking()
                        .Where(x => x.GroupPermitId == groupPermitId)
                        .Select(x => x.AccountId)
                        .Distinct()
                        .ToListAsync();
                    if (memberIds.Count > 0 && await _context.Accounts.AsNoTracking()
                        .CountAsync(x => memberIds.Contains(x.Id) && x.SupplierId == permit.SupplierId && x.Status != -1) != memberIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Thành viên nhóm không tồn tại, khác Supplier hoặc đã bị xóa.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var oldIds = await _context.GroupPermitActions.AsNoTracking()
                        .Where(x => x.GroupPermitId == groupPermitId)
                        .Select(x => x.ActionId)
                        .Distinct()
                        .ToListAsync();
                    var maxGroupActionId = await _context.GroupPermitActions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var maxAccountActionId = await _context.AccountActions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    if (memberIds.Count > 0 && oldIds.Count > 0)
                    {
                        await _context.AccountActions.Where(x => x.SupplierId == permit.SupplierId && memberIds.Contains(x.AccountId) && oldIds.Contains(x.ActionId))
                            .ExecuteDeleteAsync();
                    }

                    await _context.GroupPermitActions.Where(x => x.GroupPermitId == groupPermitId)
                        .ExecuteDeleteAsync();
                    var groupActions = actionIds.Select(actionId => new GroupPermitAction { Id = checked(++maxGroupActionId), GroupPermitId = groupPermitId, ActionId = actionId, Status = 1 }).ToList();
                    _context.GroupPermitActions.AddRange(groupActions);
                    if (memberIds.Count > 0 && actionIds.Count > 0)
                    {
                        var existing = await _context.AccountActions.Where(x => x.SupplierId == permit.SupplierId && memberIds.Contains(x.AccountId) && actionIds.Contains(x.ActionId))
                            .ToListAsync();
                        var existingPairs = existing.Select(x => (x.AccountId, x.ActionId))
                            .ToHashSet();
                        foreach (var item in existing)
                        {
                            item.Status = 1;
                            item.CreatedBy = _user.AccountId;
                        }

                        var additions = new List<AccountAction>();
                        foreach (var accountId in memberIds)
                        {
                            foreach (var actionId in actionIds)
                            {
                                if (existingPairs.Add((accountId, actionId)))
                                {
                                    additions.Add(new AccountAction { Id = checked(++maxAccountActionId), SupplierId = permit.SupplierId, AccountId = accountId, ActionId = actionId, Status = 1, CreatedBy = _user.AccountId });
                                }
                            }
                        }

                        _context.AccountActions.AddRange(additions);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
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

        public async Task<ResponseData<List<int>>> GetListByGroupPermitId(int groupPermitId)
        {
            var res = new ResponseData<List<int>>();
            try
            {
                res = await GetListByListGroupPermitId(JsonConvert.SerializeObject(new[] { groupPermitId }));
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

        public async Task<ResponseData<List<int>>> GetListByListGroupPermitId(string listGroupPermitId)
        {
            var res = new ResponseData<List<int>>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!TryIds(listGroupPermitId, out var ids))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn ít nhất một nhóm hợp lệ.";
                    return res;
                }

                var groups = _context.GroupPermits.AsNoTracking().Where(x => ids.Contains(x.Id)
                    && x.SupplierId > 0 && (_user.AccountType == EN_Account_Type.ADM || x.SupplierId == _user.SupplierId) && x.Status != -1);
                if (await groups.CountAsync() != ids.Count)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = await _context.GroupPermitActions.AsNoTracking()
                    .Where(x => ids.Contains(x.GroupPermitId) && x.Status == 1)
                    .Select(x => x.ActionId)
                    .ToListAsync();
                res.data = data;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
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
