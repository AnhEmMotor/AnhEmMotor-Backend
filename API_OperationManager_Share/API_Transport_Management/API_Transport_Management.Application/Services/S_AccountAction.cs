using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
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
    public interface IS_AccountAction
    {
        Task<ResponseData<object>> Update(string jsonlstActionId, int accountId, int supplierId, int updatedBy);
        Task<ResponseData<object>> UpdateListByListAccountIdListActionId(string jsonLstAccountId, string jsonlstActionId, int supplierId, int updatedBy);
        Task<ResponseData<List<int>>> GetListBySupplierIdAccountId(int supplierId, int accountId);
    }

    public class S_AccountAction : IS_AccountAction
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _user;

        public S_AccountAction(MainDbContext context, ICurrentUser user)
        {
            _context = context;
            _user = user;
        }

        public async Task<ResponseData<object>> Update(string jsonlstActionId, int accountId, int supplierId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await UpdateListByListAccountIdListActionId(JsonConvert.SerializeObject(new[] { accountId }), jsonlstActionId, supplierId, updatedBy);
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

        public async Task<ResponseData<object>> UpdateListByListAccountIdListActionId(string jsonLstAccountId, string jsonlstActionId, int supplierId, int updatedBy)
        {
            var res = new ResponseData<object>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!TryIds(jsonLstAccountId, out var accountIds) || !TryIds(jsonlstActionId, out var actionIds, true))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (!await _context.Suppliers.AsNoTracking()
                        .AnyAsync(x => x.Id == supplierId && x.Status == 1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy Supplier đang hoạt động.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var accountCount = await _context.Accounts.AsNoTracking()
                        .CountAsync(x => accountIds.Contains(x.Id) && x.SupplierId == supplierId && x.Status != -1);
                    if (accountCount != accountIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Có tài khoản không tồn tại hoặc khác Supplier.";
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

                    var idMax = await _context.AccountActions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    await _context.AccountActions.Where(x => x.SupplierId == supplierId && accountIds.Contains(x.AccountId))
                        .ExecuteDeleteAsync();
                    var data = new List<AccountAction>();
                    foreach (var accountId in accountIds)
                    {
                        foreach (var actionId in actionIds)
                        {
                            data.Add(new AccountAction { Id = checked(++idMax), SupplierId = supplierId, AccountId = accountId, ActionId = actionId, Status = 1, CreatedBy = _user.AccountId });
                        }
                    }

                    _context.AccountActions.AddRange(data);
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

        public async Task<ResponseData<List<int>>> GetListBySupplierIdAccountId(int supplierId, int accountId)
        {
            var res = new ResponseData<List<int>>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (accountId <= 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                if (!await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.Id == accountId && x.SupplierId == supplierId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = await _context.AccountActions.AsNoTracking()
                    .Where(x => x.SupplierId == supplierId && x.AccountId == accountId && x.Status == 1)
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
