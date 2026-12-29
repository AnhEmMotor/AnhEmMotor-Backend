using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Account
    {
        Task<ResponseData<MRes_AccountWithPermission>> LoginOps(MReq_AccountLogin request);
        Task<ResponseData<MRes_Account>> Login(MReq_Account_Login request);
        Task<ResponseData<MRes_Account>> Create(MReq_Account request);
        Task<ResponseData<MRes_Account>> RegistAccountPermit(MReq_AccountCreate request, EN_TypeSend typeSend, string jsonlstActionId, string linkLogin = "");
        Task<ResponseData<List<MRes_Account>>> RegistAccountListWithPermit(int supplierId, string accountType, string jsonlstActionId, string jsonAccountList, int createdBy);
        Task<ResponseData<MRes_Account>> Register(MReq_AccountCreate request, EN_TypeSend typeSend);
        Task<ResponseData<MRes_Account>> Update(MReq_AccountUpdate request, int updatedBy);
        Task<ResponseData<MRes_Account>> UpdateInfo(MReq_AccountUpdate request);
        Task<ResponseData<MRes_Account>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<List<MRes_Account>>> UpdateStatusList(string sequenceIds, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_Account>> GetById(int id);
        Task<ResponseData<List<int>>> AssignBusinessUnits(MReq_Account_AssignBusinessUnits request, int supplierId);
        Task<ResponseData<object>> CreateListGroupPermit(int groupPermitId, string jsonAccountId, int createdBy);
        Task<ResponseData<int>> DeleteListGroupPermit(int groupPermitId, string jsonAccountId, int deletedBy);
        Task<ResponseData<MRes_Account>> ChangePassComparePass(string accessToken, string oldPass, string newPass);
        Task<ResponseData<int>> CheckAccount(string accessToken, string password);
        Task<ResponseData<int>> ResetPass(int id, string phone, string newPass, EN_TypeSend typeSend, int updatedBy);
        Task<ResponseData<int>> ActiveAndResetPass(int id, string newPass, EN_TypeSend typeSend, int updatedBy);
        Task<ResponseData<MRes_VertifyPhone>> FortgotPass(string userName, EN_TypeSend typeSend);
        Task<ResponseData<MRes_VertifyPhone>> VertifyForgotPass(int vertifyId, string code, string password);
        Task<ResponseData<MRes_Account>> VertifyRegister(int vertifyId, string code);
        Task<ResponseData<int>> ChangePasswordBySequencePhone(string sequencePhone, string password);
        Task<ResponseData<List<MRes_Account>>> GetListByPaging(MReq_AccountPaging request);
        Task<ResponseData<List<MRes_Account>>> GetListByFullParam(MReq_Account_FullParam request);
        Task<ResponseData<List<MRes_Account>>> GetListBySpFullParam(MReq_Account_FullParam request);
        Task<ResponseData<List<MRes_Account>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_Account_FullParamAndResponse>>> GetListFullParamAndResponse(MReq_Account_FullParamAndResponse request);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusAccountTypeSupplierId(string accessToken, string sequenceStatus, string accountType, int supplierId, int? groupPermitId);
        Task<ResponseData<List<MRes_Account>>> GetListByGroupPermitCode(string sequenceStatus, string groupPermitCode);
        Task<ResponseData<List<MRes_Account>>> GetListByExcludeGroupPermitId(string accessToken, string sequenceStatus, string accountType, int supplierId, int groupPermitId);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeyword(string sequenceStatus, string keyword);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordAccountType(string sequenceStatus, string keyword, string accountType);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordSequenceAccountType(string sequenceStatus, string keyword, string sequenceAccountType);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordSequenceAccountTypeCheckManagerAccountId(string sequenceStatus, string keyword, string sequenceAccountType, int managerAccountId);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordCheckManagerAccountId(string sequenceStatus, string keyword, int managerAccountId);
        Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusSequenceAccountTypeSupplierId(string accessToken, string sequenceStatus, string sequenceAccountType, int supplierId);
        Task<ResponseData<List<MRes_Account>>> GetListByGroupPermitId(string sequenceGroupPermit);
        Task<ResponseData<List<MRes_Account>>> GetListByOnlineConnection();
        Task<ResponseData<MRes_AccountWithPermission>> GetAccountWithPermission(string accessToken, int supplierId);
        Task<ResponseData<MRes_AccountWithPermission>> GetAccountWithPermissionOnlyFunctionKey(string accessToken, int supplierId);
        Task<ResponseData<MRes_AccountWithPermission>> GetAccountWithPermissionByFunctionKey(string accessToken, int supplierId, string functionKey);
        Task<ResponseData<MRes_AccountWithPermissionBySession>> GetAccountWithPermissionByFunctionKeySessionId(string accessToken, int supplierId, string functionKey, int? sessionId);
    }

    public class S_Account : BaseService<S_Account>, IS_Account
    {
        private readonly IS_AccountBusinessUnit _s_AccountBusinessUnit;
        private readonly IMapper _mapper;
        private readonly IJwtHelper _jwtHelper;
        private readonly ICurrentUser _currentUser;
        private readonly ISendMailSMTP _sendMailSMTP;
        private readonly ISendSmsVnpt _sendSms;

        public S_Account(MainDbContext context, ILogger<S_Account> logger, IJwtHelper jwtHelper, ICurrentUser currentUser, ISendMailSMTP sendMailSMTP, ISendSmsVnpt sendSms, IMapper mapper, IS_AccountBusinessUnit accountBusinessUnit) : base(context, logger)
        {
            _s_AccountBusinessUnit = accountBusinessUnit;
            _mapper = mapper;
            _jwtHelper = jwtHelper;
            _currentUser = currentUser;
            _sendMailSMTP = sendMailSMTP;
            _sendSms = sendSms;
        }

        private IQueryable<Account> Scope() => _context.Accounts
            .Where(x => _currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId);

        public async Task<ResponseData<MRes_AccountWithPermission>> LoginOps(MReq_AccountLogin request)
        {
            var res = new ResponseData<MRes_AccountWithPermission>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var name = request.UserName.Trim().ToLowerInvariant();
                var account = await _context.Accounts.AsNoTracking()
                    .FirstOrDefaultAsync(x => (x.UserName == name || x.Email == name || x.Phone == name) && x.Status != -1 && (x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS));
                if (account == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Unauthorized);
                    res.error.message = "Tài khoản hoặc mật khẩu không chính xác";
                    return res;
                }

                var verified = BCrypt.Net.BCrypt.Verify(request.Password, account.Password);
                using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        var failure = await _context.AccessFails.FirstOrDefaultAsync(x => x.UserName == name && x.DeviceName == (request.DeviceName ?? "") && x.BrowserName == (request.BrowserName ?? "") && x.UserAgent == (request.UserAgent ?? "") && x.IpPublic == (request.IpPublic ?? ""));
                        if (failure != null && failure.TimeActive >= 5 && failure.Timer > DateTime.Now)
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.Forbidden);
                            res.error.message = "Đăng nhập sai quá nhiều lần, vui lòng thử lại sau";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (!verified)
                        {
                            if (failure == null)
                            {
                                var maxId = await _context.AccessFails.AsNoTracking()
                                    .OrderByDescending(x => x.Id)
                                    .Select(x => x.Id)
                                    .FirstOrDefaultAsync();
                                failure = new AccessFail
                                {
                                    Id = checked(maxId + 1),
                                    UserName = name,
                                    DeviceName = request.DeviceName ?? "",
                                    DeviceType = request.DeviceType ?? "",
                                    BrowserName = request.BrowserName ?? "",
                                    UserAgent = request.UserAgent ?? "",
                                    IpPublic = request.IpPublic ?? "",
                                    Timer = DateTime.Now
                                };
                                _context.AccessFails.Add(failure);
                            }

                            failure.TimeActive = (short)Math.Min(short.MaxValue, failure.TimeActive + 1);
                            failure.Timer = DateTime.Now.AddMinutes(failure.TimeActive >= 25 ? 525600 : failure.TimeActive >= 20 ? 10080 : failure.TimeActive >= 15 ? 1440 : failure.TimeActive >= 10 ? 60 : failure.TimeActive >= 5 ? 30 : 0);
                        }
                        else if (failure != null)
                        {
                            failure.TimeActive = 0;
                            failure.Timer = DateTime.Now;
                        }

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }

                if (!verified)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Unauthorized);
                    res.error.message = "Tài khoản hoặc mật khẩu không chính xác";
                    return res;
                }

                if (account.Status != 1)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = "Tài khoản chưa hoạt động hoặc đã bị khóa";
                    return res;
                }

                if (!await _context.Suppliers.AsNoTracking()
                    .AnyAsync(x => x.Id == account.SupplierId && x.Status == 1))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = "Doanh nghiệp đã ngừng hoạt động";
                    return res;
                }

                var loaded = await LoadAccounts(_context.Accounts.AsNoTracking()
                    .Where(x => x.Id == account.Id));
                var item = loaded.SingleOrDefault();
                if (item == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = _mapper.Map<MRes_AccountWithPermission>(item);
                var catalog =
                    from action in _context.Actions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    join controller in _context.Controllers.AsNoTracking()
                            .Where(x => x.Status == 1)
                        on action.ControllerId equals controller.Id
                    join function in _context.Functions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    on controller.FunctionId equals function.Id
                    select new
                    {
                        ActionId = action.Id,
                        FunctionCode = function.Keycode,
                        ControllerCode = controller.Keycode,
                        ActionCode = action.Keycode
                    };
                catalog = catalog.Where(x => _context.AccountActions.Any(a => a.SupplierId == account.SupplierId && a.AccountId == account.Id && a.ActionId == x.ActionId && a.Status == 1));

                data.permissionCodes = await catalog.Select(x => x.FunctionCode)
                    .Distinct()
                    .ToListAsync();
                data.groupPermitCodes = data.GroupPermitObjs.Select(x => x.Code)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct().ToList();
                data.sessionObjs = await LoadBusinessUnitSessions(data);
                data.businessUnitIds = data.sessionObjs.Select(x => x.Id).ToList();
                var claims = new[]
                {
                    new Claim(CurrentUser.AccountIdClaimType, account.Id.ToString()),
                    new Claim(CurrentUser.SupplierIdClaimType, account.SupplierId.ToString()),
                    new Claim(CurrentUser.AccountTypeClaimType, account.AccountType ?? ""),
                    new Claim(ClaimTypes.NameIdentifier, account.UserName),
                    new Claim(ClaimTypes.Name, account.UserName),
                    new Claim(ClaimTypes.Email, account.Email ?? ""),
                    new Claim(ClaimTypes.MobilePhone, account.Phone ?? ""),
                    new Claim("FullName", $"{account.LastName} {account.FirstName}")
                };
                data.AccessToken = _jwtHelper.BuildToken(claims, Math.Clamp(request.IntervalTime, 1, 1440));
                _context.LogSessionAccounts.Add(new LogSessionAccount { AccountId = account.Id, CreatedAt = DateTime.Now });
                await _context.SaveChangesAsync();
                var count = await _context.AccessLogs.AsNoTracking()
                    .CountAsync(x => x.AccountId == account.Id && x.Status == 1);
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Đăng nhập thành công";
                res.data = data;
                res.data2nd = count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(LoginOps));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> Login(MReq_Account_Login request)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                var login = await LoginOps(request);
                res.result = login.result;
                res.error.code = login.error.code;
                res.error.message = login.error.message;
                res.data = login.data;
                res.data2nd = login.result == 1 ? login.data?.AccessToken : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(Login));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> GetById(int id)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: id != _currentUser.AccountId);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var items = await LoadAccounts(Scope().AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1));
                var item = items.SingleOrDefault();
                if (item == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                else
                {
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "";
                    res.data = item;
                    return res;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetById));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        private async Task<List<MRes_Account>> LoadAccounts(IQueryable<Account> query, int? permissionSupplierId = null)
        {
            var entities = await query
                .Include(x => x.AccountDetail).ThenInclude(x => x.Image)
                .ToListAsync();
            var items = _mapper.Map<List<MRes_Account>>(entities);
            if (items.Count == 0)
                return items;

            var accountIds = items.Select(x => x.Id).Distinct().ToArray();
            var supplierIds = items.Select(x => x.SupplierId).Distinct().ToArray();
            var supplierRows = await (
                from supplier in _context.Suppliers.AsNoTracking()
                join address in _context.Addresses.AsNoTracking().Where(x => x.Status != -1)
                    on supplier.AddressId equals (int?)address.Id into addresses
                from address in addresses.DefaultIfEmpty()
                where supplierIds.Contains(supplier.Id)
                select new { Supplier = supplier, Address = address }
            ).ToListAsync();
            var suppliers = new Dictionary<int, MRes_Supplier_Min>();
            foreach (var row in supplierRows)
            {
                var supplier = _mapper.Map<MRes_Supplier_Min>(row.Supplier);
                supplier.addressObj = _mapper.Map<MRes_Address>(row.Address);
                suppliers.Add(supplier.Id, supplier);
            }

            var groupRows = await (
                from member in _context.GroupPermitAccounts.AsNoTracking()
                join groupPermit in _context.GroupPermits.AsNoTracking()
                    on member.GroupPermitId equals groupPermit.Id
                join account in _context.Accounts.AsNoTracking() on member.AccountId equals account.Id
                where accountIds.Contains(member.AccountId)
                    && groupPermit.SupplierId == (permissionSupplierId ?? account.SupplierId) && groupPermit.Status == 1
                select new { member.AccountId, Group = groupPermit }
            ).ToListAsync();
            var groups = groupRows.Select(x => new
            {
                x.AccountId,
                Group = _mapper.Map<MRes_GroupPermit>(x.Group)
            }).ToList();
            foreach (var row in groups)
            {
                row.Group.CreatedAt = null;
                row.Group.CreatedBy = 0;
                row.Group.UpdatedAt = null;
                row.Group.UpdatedBy = null;
            }

            var assignmentRows = await (
                from assignment in _context.AccountBusinessUnits.AsNoTracking()
                    .Where(x => accountIds.Contains(x.AccountId))
                join unit in _context.BusinessUnits.AsNoTracking()
                    on assignment.BusinessUnitId equals unit.Id into units
                from unit in units.DefaultIfEmpty()
                orderby assignment.AccountId, assignment.Id
                select new MRes_AccountBusinessUnit
                {
                    Id = assignment.Id,
                    AccountId = assignment.AccountId,
                    BusinessUnitId = assignment.BusinessUnitId,
                    EffectiveFrom = assignment.EffectiveFrom,
                    EffectiveTo = assignment.EffectiveTo,
                    AccountBusinessUnitManagementObjs = (from management in assignment.AccountBusinessUnitManagements
                        where management.BusinessUnit.SupplierId == assignment.Account.SupplierId && management.BusinessUnit.Status != -1
                        orderby management.Id
                        select new MRes_AccountBusinessUnitManagement
                        {
                            Id = management.Id,
                            AccountBusinessUnitId = management.AccountBusinessUnitId,
                            BusinessUnitId = management.BusinessUnitId,
                            BusinessUnitObj = new Res_CustomIdName { Id = management.BusinessUnit.Id, Name = management.BusinessUnit.Name }
                        }).ToList(),
                    BusinessUnitObj = unit == null ? null : new MRes_BusinessUnit
                    {
                        Id = unit.Id,
                        SupplierId = unit.SupplierId,
                        Name = unit.Name,
                        NameSlug = unit.NameSlug,
                        ShortName = unit.ShortName,
                        Type = unit.Type,
                        AddressText = unit.AddressText,
                        Latitude = unit.Latitude,
                        Longitude = unit.Longitude,
                        Polygon = unit.Polygon,
                        Status = unit.Status,
                        CreatedAt = unit.CreatedAt,
                        CreatedBy = unit.CreatedBy,
                        UpdatedAt = unit.UpdatedAt,
                        UpdatedBy = unit.UpdatedBy
                    }
                }
            ).ToListAsync();
            var groupsByAccount = groups.ToLookup(x => x.AccountId, x => x.Group);
            var assignmentsByAccount = assignmentRows.ToLookup(x => x.AccountId);
            foreach (var item in items)
            {
                suppliers.TryGetValue(item.SupplierId, out var supplier);
                item.Supplier = supplier;
                item.supplierObj = supplier;
                item.GroupPermitObjs = groupsByAccount[item.Id].ToList();
                item.AccountBusinessUnitObjs = assignmentsByAccount[item.Id].ToList();
            }

            return items;
        }

        private async Task<List<Res_CustomIdName>> LoadBusinessUnitSessions(MRes_Account account)
        {
            var query = _context.BusinessUnits.AsNoTracking()
                .Where(x => x.SupplierId == account.SupplierId && x.Status == 1);
            if (account.AccountType != EN_Account_Type.ADM)
            {
                var unitIds = account.AccountBusinessUnitObjs
                    .Select(x => x.BusinessUnitId)
                    .Distinct().ToArray();
                if (unitIds.Length == 0)
                    return [];

                query = query.Where(x => unitIds.Contains(x.Id));
            }

            return await query.OrderBy(x => x.Id)
                .ProjectTo<Res_CustomIdName>(_mapper.ConfigurationProvider, null, x => x.Code)
                .ToListAsync();
        }

        public async Task<ResponseData<MRes_AccountWithPermission>> GetAccountWithPermission(string accessToken, int supplierId)
        {
            var res = new ResponseData<MRes_AccountWithPermission>();
            try
            {
                var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                if (claims == null)
                    return new(0, 401, "Token không hợp lệ hoặc đã hết hạn");

                var tokenUser = new CurrentUser(null, new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")));
                var accessError = await SharedSystemSupport.CheckAccess(_context, tokenUser, supplierId);
                if (accessError != null)
                    return new(0, accessError.StatusCode, accessError.Message);

                var accountId = tokenUser.AccountId;
                var loaded = (await LoadAccounts(_context.Accounts.AsNoTracking()
                    .Where(x => x.Id == accountId), supplierId)).SingleOrDefault();
                if (loaded == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = _mapper.Map<MRes_AccountWithPermission>(loaded);
                if (loaded.AccountType == EN_Account_Type.ADM && loaded.SupplierId != supplierId)
                {
                    data.SupplierId = supplierId;
                    data.Supplier = await _context.Suppliers.AsNoTracking()
                        .Where(x => x.Id == supplierId)
                        .ProjectTo<MRes_Supplier_Min>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (data.Supplier == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Forbidden);
                        res.error.message = MessageErrorConstants.ACCESS_DENIED;
                        return res;
                    }

                    data.supplierObj = data.Supplier;

                }

                var catalog =
                    from action in _context.Actions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    join controller in _context.Controllers.AsNoTracking()
                            .Where(x => x.Status == 1)
                        on action.ControllerId equals controller.Id
                    join function in _context.Functions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    on controller.FunctionId equals function.Id
                    select new
                    {
                        ActionId = action.Id,
                        FunctionCode = function.Keycode,
                        ControllerCode = controller.Keycode,
                        ActionCode = action.Keycode
                    };
                catalog = catalog.Where(x => _context.AccountActions.Any(a => a.SupplierId == supplierId && a.AccountId == accountId && a.ActionId == x.ActionId && a.Status == 1));

                data.permissionCodes = await catalog.Select(x => x.FunctionCode + "." + x.ControllerCode + "." + x.ActionCode)
                    .Distinct()
                    .ToListAsync();
                data.groupPermitCodes = data.GroupPermitObjs.Select(x => x.Code)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct().ToList();
                data.sessionObjs = await LoadBusinessUnitSessions(data);
                data.businessUnitIds = data.sessionObjs.Select(x => x.Id).ToList();
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetAccountWithPermission));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_AccountWithPermission>> GetAccountWithPermissionOnlyFunctionKey(string accessToken, int supplierId)
        {
            var res = new ResponseData<MRes_AccountWithPermission>();
            try
            {
                var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                if (claims == null)
                    return new(0, 401, "Token không hợp lệ hoặc đã hết hạn");

                var tokenUser = new CurrentUser(null, new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")));
                var accessError = await SharedSystemSupport.CheckAccess(_context, tokenUser, supplierId);
                if (accessError != null)
                    return new(0, accessError.StatusCode, accessError.Message);

                var accountId = tokenUser.AccountId;
                var loaded = (await LoadAccounts(_context.Accounts.AsNoTracking()
                    .Where(x => x.Id == accountId), supplierId)).SingleOrDefault();
                if (loaded == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = _mapper.Map<MRes_AccountWithPermission>(loaded);
                if (loaded.AccountType == EN_Account_Type.ADM && loaded.SupplierId != supplierId)
                {
                    data.SupplierId = supplierId;
                    data.Supplier = await _context.Suppliers.AsNoTracking()
                        .Where(x => x.Id == supplierId)
                        .ProjectTo<MRes_Supplier_Min>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (data.Supplier == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Forbidden);
                        res.error.message = MessageErrorConstants.ACCESS_DENIED;
                        return res;
                    }

                    data.supplierObj = data.Supplier;

                }

                var catalog =
                    from action in _context.Actions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    join controller in _context.Controllers.AsNoTracking()
                            .Where(x => x.Status == 1)
                        on action.ControllerId equals controller.Id
                    join function in _context.Functions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    on controller.FunctionId equals function.Id
                    select new
                    {
                        ActionId = action.Id,
                        FunctionCode = function.Keycode,
                        ControllerCode = controller.Keycode,
                        ActionCode = action.Keycode
                    };
                catalog = catalog.Where(x => _context.AccountActions.Any(a => a.SupplierId == supplierId && a.AccountId == accountId && a.ActionId == x.ActionId && a.Status == 1));

                data.permissionCodes = await catalog.Select(x => x.FunctionCode)
                    .Distinct()
                    .ToListAsync();
                data.groupPermitCodes = data.GroupPermitObjs.Select(x => x.Code)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct().ToList();
                data.sessionObjs = await LoadBusinessUnitSessions(data);
                data.businessUnitIds = data.sessionObjs.Select(x => x.Id).ToList();
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetAccountWithPermissionOnlyFunctionKey));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_AccountWithPermission>> GetAccountWithPermissionByFunctionKey(string accessToken, int supplierId, string functionKey)
        {
            var res = new ResponseData<MRes_AccountWithPermission>();
            try
            {
                var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                if (claims == null)
                    return new(0, 401, "Token không hợp lệ hoặc đã hết hạn");

                var tokenUser = new CurrentUser(null, new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")));
                var accessError = await SharedSystemSupport.CheckAccess(_context, tokenUser, supplierId);
                if (accessError != null)
                    return new(0, accessError.StatusCode, accessError.Message);

                var accountId = tokenUser.AccountId;
                var loaded = (await LoadAccounts(_context.Accounts.AsNoTracking()
                    .Where(x => x.Id == accountId), supplierId)).SingleOrDefault();
                if (loaded == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = _mapper.Map<MRes_AccountWithPermission>(loaded);
                if (loaded.AccountType == EN_Account_Type.ADM && loaded.SupplierId != supplierId)
                {
                    data.SupplierId = supplierId;
                    data.Supplier = await _context.Suppliers.AsNoTracking()
                        .Where(x => x.Id == supplierId)
                        .ProjectTo<MRes_Supplier_Min>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (data.Supplier == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Forbidden);
                        res.error.message = MessageErrorConstants.ACCESS_DENIED;
                        return res;
                    }

                    data.supplierObj = data.Supplier;

                }

                var permissionFunctionKey = functionKey?.Trim();

                var catalog =
                    from action in _context.Actions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    join controller in _context.Controllers.AsNoTracking()
                                                    .Where(x => x.Status == 1)
                                    on action.ControllerId equals controller.Id
                    join function in _context.Functions.AsNoTracking()
                        .Where(x => x.Status == 1)
        on controller.FunctionId equals function.Id
                    where function.Keycode == permissionFunctionKey
                    select new
                    {
                        ActionId = action.Id,
                        FunctionCode = function.Keycode,
                        ControllerCode = controller.Keycode,
                        ActionCode = action.Keycode
                    };
                catalog = catalog.Where(x => _context.AccountActions.Any(a => a.SupplierId == supplierId && a.AccountId == accountId && a.ActionId == x.ActionId && a.Status == 1));

                data.permissionCodes = await catalog.Select(x => x.FunctionCode + "." + x.ControllerCode + "." + x.ActionCode)
                    .Distinct()
                    .ToListAsync();
                data.groupPermitCodes = data.GroupPermitObjs.Select(x => x.Code)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct().ToList();
                data.sessionObjs = await LoadBusinessUnitSessions(data);
                data.businessUnitIds = data.sessionObjs.Select(x => x.Id).ToList();
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetAccountWithPermissionByFunctionKey));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_AccountWithPermissionBySession>> GetAccountWithPermissionByFunctionKeySessionId(string accessToken, int supplierId, string functionKey, int? sessionId)
        {
            var res = new ResponseData<MRes_AccountWithPermissionBySession>();
            try
            {
                var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                if (claims == null)
                    return new(0, 401, "Token không hợp lệ hoặc đã hết hạn");

                var tokenUser = new CurrentUser(null, new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")));
                var accessError = await SharedSystemSupport.CheckAccess(_context, tokenUser, supplierId);
                if (accessError != null)
                    return new(0, accessError.StatusCode, accessError.Message);

                var accountId = tokenUser.AccountId;
                var loaded = (await LoadAccounts(_context.Accounts.AsNoTracking()
                    .Where(x => x.Id == accountId), supplierId)).SingleOrDefault();
                if (loaded == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var data = _mapper.Map<MRes_AccountWithPermission>(loaded);
                if (loaded.AccountType == EN_Account_Type.ADM && loaded.SupplierId != supplierId)
                {
                    data.SupplierId = supplierId;
                    data.Supplier = await _context.Suppliers.AsNoTracking()
                        .Where(x => x.Id == supplierId)
                        .ProjectTo<MRes_Supplier_Min>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (data.Supplier == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Forbidden);
                        res.error.message = MessageErrorConstants.ACCESS_DENIED;
                        return res;
                    }

                    data.supplierObj = data.Supplier;

                }

                var permissionFunctionKey = functionKey?.Trim();

                var catalog =
                    from action in _context.Actions.AsNoTracking()
                        .Where(x => x.Status == 1)
                    join controller in _context.Controllers.AsNoTracking()
                                                    .Where(x => x.Status == 1)
                                    on action.ControllerId equals controller.Id
                    join function in _context.Functions.AsNoTracking()
                        .Where(x => x.Status == 1)
        on controller.FunctionId equals function.Id
                    where function.Keycode == permissionFunctionKey
                    select new
                    {
                        ActionId = action.Id,
                        FunctionCode = function.Keycode,
                        ControllerCode = controller.Keycode,
                        ActionCode = action.Keycode
                    };
                catalog = catalog.Where(x => _context.AccountActions.Any(a => a.SupplierId == supplierId && a.AccountId == accountId && a.ActionId == x.ActionId && a.Status == 1));

                data.permissionCodes = await catalog.Select(x => x.FunctionCode + "." + x.ControllerCode + "." + x.ActionCode)
                    .Distinct()
                    .ToListAsync();
                data.groupPermitCodes = data.GroupPermitObjs.Select(x => x.Code)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct().ToList();
                data.sessionObjs = await LoadBusinessUnitSessions(data);
                data.businessUnitIds = data.sessionObjs.Select(x => x.Id).ToList();
                var unit = data.sessionObjs.FirstOrDefault(x => x.Id == sessionId);
                if (unit == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = "Đơn vị không thuộc phân công còn hiệu lực của tài khoản";
                    return res;
                }

                var sessionData = _mapper.Map<MRes_AccountWithPermissionBySession>(data);
                sessionData.permissionCodes = data.permissionCodes;
                sessionData.groupPermitCodes = data.groupPermitCodes;
                sessionData.businessUnitIds = data.businessUnitIds;
                sessionData.sessionObjs = data.sessionObjs;
                sessionData.sessionObj = unit;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = sessionData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetAccountWithPermissionByFunctionKeySessionId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        private static List<int> ParseIds(string json)
        {
            var ids = JsonConvert.DeserializeObject<List<int>>(string.IsNullOrWhiteSpace(json) ? "[]" : json) ?? [];
            if (ids.Count > 1000 || ids.Any(x => x <= 0) || ids.Distinct().Count() != ids.Count)
            {
                throw new JsonException("Danh sách ID không hợp lệ, bị trùng hoặc vượt quá 1.000 bản ghi");
            }

            return ids;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByPaging(MReq_AccountPaging request)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId is > 0 ? request.SupplierId : (int?)null, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var businessUnitIds = (JsonConvert.DeserializeObject<List<int>>(
                    string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? "[]" : request.BusinessUnitIds
                ) ?? []).Distinct().ToList();
                if (!businessUnitIds.Any())
                {
                    res.result = 1;
                    res.data = [];
                    res.data2nd = new
                    {
                        recordsFiltered = 0,
                        recordsTotal = 0,
                        page = Math.Max(1, request.Page),
                        record = request.Record > 0 ? Math.Min(1000, request.Record) : 20
                    };
                    return res;
                }
                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (request.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == request.SupplierId);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var parts = request.SequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(request.AccountType))
                {
                    var types = request.AccountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var businessUnitSupplierId = request.SupplierId is > 0 ? request.SupplierId
                    : _currentUser.AccountType == EN_Account_Type.ADM ? (int?)null : _currentUser.SupplierId;
                var allowedBusinessUnitCount = await _context.BusinessUnits.AsNoTracking()
                    .CountAsync(x => businessUnitIds.Contains(x.Id) && x.Status == 1
                        && (!businessUnitSupplierId.HasValue || x.SupplierId == businessUnitSupplierId.Value));
                if (allowedBusinessUnitCount != businessUnitIds.Count)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Đơn vị không tồn tại trong Supplier";
                    return res;
                }
                query = query.Where(x => x.AccountBusinessUnits.Any(a => businessUnitIds.Contains(a.BusinessUnitId)));

                var total = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var text = request.SearchText.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text) || (x.Email != null && x.Email.StartsWith(text)) || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var filtered = string.IsNullOrWhiteSpace(request.SearchText) ? total : await query.CountAsync();
                var page = Math.Max(1, request.Page);
                var record = request.Record > 0 ? Math.Min(1000, request.Record) : 20;
                var offset = (long)(page - 1) * record;
                if (offset > int.MaxValue)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Tham số phân trang vượt giới hạn";
                    return res;
                }

                var sorted = (request.Column?.ToLowerInvariant(), request.Desc) switch
                {
                    ("username", false) => query.OrderBy(x => x.UserName)
                        .ThenBy(x => x.Id),
                    ("username", true) => query.OrderByDescending(x => x.UserName)
                        .ThenByDescending(x => x.Id),
                    ("firstname", false) => query.OrderBy(x => x.FirstName)
                        .ThenBy(x => x.Id),
                    ("firstname", true) => query.OrderByDescending(x => x.FirstName)
                        .ThenByDescending(x => x.Id),
                    ("lastname", false) => query.OrderBy(x => x.LastName)
                        .ThenBy(x => x.Id),
                    ("lastname", true) => query.OrderByDescending(x => x.LastName)
                        .ThenByDescending(x => x.Id),
                    ("status", false) => query.OrderBy(x => x.Status)
                        .ThenBy(x => x.Id),
                    ("status", true) => query.OrderByDescending(x => x.Status)
                        .ThenByDescending(x => x.Id),
                    (_, false) => query.OrderBy(x => x.Id),
                    _ => query.OrderByDescending(x => x.Id)
                };
                var data = filtered == 0 ? [] : await LoadAccounts(sorted.Skip((int)offset)
                    .Take(record));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page,
                    record
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByPaging));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByFullParam(MReq_Account_FullParam request)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {
                if (request == null)
                {
                    res.error.code = (int)HttpStatusCode.BadRequest;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser,
                    request.SupplierId is > 0 ? request.SupplierId : null, requireAdmin: false);
                if (denied != null)
                {
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1
                        && (x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS));
                if (request.SupplierId is > 0)
                    query = query.Where(x => x.SupplierId == request.SupplierId);

                // BU là bộ lọc tùy chọn; không lọc vẫn lấy Account chưa được phân công đơn vị.
                var businessUnitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? []
                    : (JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? []).Distinct().ToList();
                if (businessUnitIds.Count > 0)
                {
                    var businessUnitSupplierId = request.SupplierId is > 0 ? request.SupplierId
                        : _currentUser.AccountType == EN_Account_Type.ADM ? (int?)null : _currentUser.SupplierId;
                    var allowedCount = await _context.BusinessUnits.AsNoTracking()
                        .CountAsync(x => businessUnitIds.Contains(x.Id) && x.Status == 1
                            && (!businessUnitSupplierId.HasValue || x.SupplierId == businessUnitSupplierId.Value));
                    if (allowedCount != businessUnitIds.Count)
                    {
                        res.error.code = (int)HttpStatusCode.BadRequest;
                        res.error.message = "Đơn vị không tồn tại trong Supplier";
                        return res;
                    }

                    query = query.Where(x => x.AccountBusinessUnits.Any(a => businessUnitIds.Contains(a.BusinessUnitId)));
                }

                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(short.Parse).Distinct().ToArray();
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (!string.IsNullOrWhiteSpace(request.AccountType))
                {
                    var types = request.AccountType
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant()).Distinct().ToArray();
                    query = query.Where(x => types.Contains(x.AccountType));
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var text = request.SearchText.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text)
                        || (x.Email != null && x.Email.StartsWith(text))
                        || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var sorted = (request.Column?.ToLowerInvariant(), request.Desc) switch
                {
                    ("username", false) => query.OrderBy(x => x.UserName).ThenBy(x => x.Id),
                    ("username", true) => query.OrderByDescending(x => x.UserName).ThenByDescending(x => x.Id),
                    ("firstname", false) => query.OrderBy(x => x.FirstName).ThenBy(x => x.Id),
                    ("firstname", true) => query.OrderByDescending(x => x.FirstName).ThenByDescending(x => x.Id),
                    ("lastname", false) => query.OrderBy(x => x.LastName).ThenBy(x => x.Id),
                    ("lastname", true) => query.OrderByDescending(x => x.LastName).ThenByDescending(x => x.Id),
                    ("status", false) => query.OrderBy(x => x.Status).ThenBy(x => x.Id),
                    ("status", true) => query.OrderByDescending(x => x.Status).ThenByDescending(x => x.Id),
                    (_, false) => query.OrderBy(x => x.Id),
                    _ => query.OrderByDescending(x => x.Id)
                };
                res.data = await LoadAccounts(sorted);
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByFullParam));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySpFullParam(MReq_Account_FullParam request)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {
                res = await GetListByPaging(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySpFullParam));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                query = query.Where(x => x.Status == status);

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByStatus));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account_FullParamAndResponse>>> GetListFullParamAndResponse(MReq_Account_FullParamAndResponse request)
        {
            var res = new ResponseData<List<MRes_Account_FullParamAndResponse>>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                if (request.FromDate.HasValue != request.ToDate.HasValue)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng truyền đủ thời gian bắt đầu và kết thúc để kiểm tra tài xế rảnh.";
                    return res;
                }

                if (request.FromDate.HasValue && request.FromDate.Value >= request.ToDate.Value)
                {
                    res.error.code = 400;
                    res.error.message = "Thời gian bắt đầu phải trước thời gian kết thúc.";
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var businessUnitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? []
                    : JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                if (businessUnitIds.Count == 0)
                {
                    res.result = 1;
                    res.data = [];
                    res.data2nd = new { recordsFiltered = 0, recordsTotal = 0, page = 1, record = 0 };
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.AccountBusinessUnits.Any(a => businessUnitIds.Contains(a.BusinessUnitId)))
                    .Where(x => x.Status != -1);
                if (request.IsDriver.HasValue)
                {
                    query = query.Where(x => x.IsDriver == request.IsDriver.Value);
                }
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var parts = request.SequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(request.AccountType))
                {
                    var types = request.AccountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var data = _mapper.Map<List<MRes_Account_FullParamAndResponse>>(
                    await LoadAccounts(query.OrderByDescending(x => x.Id)));
                if (request.FromDate.HasValue && data.Count > 0)
                {
                    var fromDate = request.FromDate.Value;
                    var toDate = request.ToDate.Value;
                    // Gom lịch theo tài xế thực tế; giữ CUS theo JWT và ADM xuyên Supplier.
                    var busyTrips = await _context.TransportVehicleTrips.AsNoTracking()
                        .Where(x => query.Select(a => a.Id).Contains(x.DriverId)
                            && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                            && x.Trip.BusinessUnit.SupplierId == x.Driver.SupplierId
                            && x.Trip.Status != (short)EN_Trip_Status.Cancelled && x.Trip.Status != -1
                            && ((x.StartedAt.HasValue && !x.EndedAt.HasValue)
                                || (x.Trip.Status != (short)EN_Trip_Status.Completed
                                    && x.Trip.FromDate < toDate && x.Trip.ToDate > fromDate)))
                        .Select(x => new
                        {
                            x.DriverId,
                            x.TripId,
                            x.Trip.Code,
                            x.Trip.FromDate,
                            x.Trip.ToDate,
                            x.Trip.Status
                        })
                        .Distinct()
                        .OrderBy(x => x.FromDate).ThenBy(x => x.TripId)
                        .ToListAsync();

                    var tripsByDriver = busyTrips.ToLookup(x => x.DriverId, x => new MRes_Account_Trip
                    {
                        Id = x.TripId,
                        Code = x.Code,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        Status = x.Status
                    });
                    foreach (var account in data)
                    {
                        account.TripObjs = tripsByDriver[account.Id].ToList();
                        account.IsAvailable = account.TripObjs.Count == 0;
                    }
                }
                var total = data.Count;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = total,
                    recordsTotal = total,
                    page = 1,
                    record = total
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListFullParamAndResponse));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusAccountTypeSupplierId(string accessToken, string sequenceStatus, string accountType, int supplierId, int? groupPermitId)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId is > 0 ? supplierId : (int?)null, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                    if (claims == null
                        || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.AccountIdClaimType)?.Value, out var tokenAccountId)
                        || tokenAccountId != _currentUser.AccountId)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Unauthorized);
                        res.error.message = "Token không thuộc tài khoản đang đăng nhập";
                        return res;
                    }
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (supplierId > 0)
                    query = query.Where(x => x.SupplierId == supplierId);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(accountType))
                {
                    var types = accountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                if (groupPermitId > 0)
                {
                    if (!await _context.GroupPermits.AsNoTracking()
                        .AnyAsync(x => x.Id == groupPermitId.Value && x.SupplierId > 0 && (supplierId > 0 ? x.SupplierId == supplierId : _currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId) && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Nhóm quyền không tồn tại hoặc đã bị xóa";
                        return res;
                    }

                    query = query.Where(x => x.GroupPermitAccounts.Any(g => g.GroupPermitId == groupPermitId && g.GroupPermit.SupplierId == x.SupplierId));
                }

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusAccountTypeSupplierId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByExcludeGroupPermitId(string accessToken, string sequenceStatus, string accountType, int supplierId, int groupPermitId)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId is > 0 ? supplierId : (int?)null, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                    if (claims == null
                        || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.AccountIdClaimType)?.Value, out var tokenAccountId)
                        || tokenAccountId != _currentUser.AccountId)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Unauthorized);
                        res.error.message = "Token không thuộc tài khoản đang đăng nhập";
                        return res;
                    }
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (supplierId > 0)
                    query = query.Where(x => x.SupplierId == supplierId);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(accountType))
                {
                    var types = accountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                if (groupPermitId > 0)
                {
                    if (!await _context.GroupPermits.AsNoTracking()
                        .AnyAsync(x => x.Id == groupPermitId && x.SupplierId > 0 && (supplierId > 0 ? x.SupplierId == supplierId : _currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId) && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Nhóm quyền không tồn tại hoặc đã bị xóa";
                        return res;
                    }

                    query = query.Where(x => !x.GroupPermitAccounts.Any(g => g.GroupPermitId == groupPermitId && g.GroupPermit.SupplierId == x.SupplierId));
                }

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByExcludeGroupPermitId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByGroupPermitCode(string sequenceStatus, string groupPermitCode)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                if (!string.IsNullOrWhiteSpace(groupPermitCode))
                {
                    var code = groupPermitCode.Trim();
                    query = query.Where(x => x.GroupPermitAccounts.Any(g => g.GroupPermit.SupplierId == x.SupplierId && g.GroupPermit.Status == 1 && g.GroupPermit.Code == code));
                }

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByGroupPermitCode));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeyword(string sequenceStatus, string keyword)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var total = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var text = keyword.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text) || (x.Email != null && x.Email.StartsWith(text)) || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var filtered = string.IsNullOrWhiteSpace(keyword) ? total : await query.CountAsync();
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusKeyword));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordAccountType(string sequenceStatus, string keyword, string accountType)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(accountType))
                {
                    var types = accountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var total = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var text = keyword.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text) || (x.Email != null && x.Email.StartsWith(text)) || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var filtered = string.IsNullOrWhiteSpace(keyword) ? total : await query.CountAsync();
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusKeywordAccountType));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordSequenceAccountType(string sequenceStatus, string keyword, string sequenceAccountType)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(sequenceAccountType))
                {
                    var types = sequenceAccountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var total = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var text = keyword.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text) || (x.Email != null && x.Email.StartsWith(text)) || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var filtered = string.IsNullOrWhiteSpace(keyword) ? total : await query.CountAsync();
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusKeywordSequenceAccountType));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordSequenceAccountTypeCheckManagerAccountId(string sequenceStatus, string keyword, string sequenceAccountType, int managerAccountId)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(sequenceAccountType))
                {
                    var types = sequenceAccountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                if (managerAccountId <= 0 || !await Scope().AsNoTracking()
    .AnyAsync(x => x.Id == managerAccountId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Tài khoản quản lý không tồn tại trong Supplier";
                    return res;
                }

                query = query.Where(x => _context.ManagedAccounts.Any(m => m.ManagerAccountId == managerAccountId && m.AccountId == x.Id && m.Status == 1));

                var total = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var text = keyword.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text) || (x.Email != null && x.Email.StartsWith(text)) || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var filtered = string.IsNullOrWhiteSpace(keyword) ? total : await query.CountAsync();
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusKeywordSequenceAccountTypeCheckManagerAccountId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusKeywordCheckManagerAccountId(string sequenceStatus, string keyword, int managerAccountId)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                if (managerAccountId <= 0 || !await Scope().AsNoTracking()
    .AnyAsync(x => x.Id == managerAccountId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Tài khoản quản lý không tồn tại trong Supplier";
                    return res;
                }

                query = query.Where(x => _context.ManagedAccounts.Any(m => m.ManagerAccountId == managerAccountId && m.AccountId == x.Id && m.Status == 1));

                var total = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var text = keyword.Trim();
                    query = query.Where(x => x.UserName.StartsWith(text) || x.Phone.StartsWith(text) || (x.Email != null && x.Email.StartsWith(text)) || x.FirstName.Contains(text) || x.LastName.Contains(text));
                }

                var filtered = string.IsNullOrWhiteSpace(keyword) ? total : await query.CountAsync();
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusKeywordCheckManagerAccountId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListBySequenceStatusSequenceAccountTypeSupplierId(string accessToken, string sequenceStatus, string sequenceAccountType, int supplierId)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId is > 0 ? supplierId : (int?)null, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                    if (claims == null
                        || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.AccountIdClaimType)?.Value, out var tokenAccountId)
                        || tokenAccountId != _currentUser.AccountId)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Unauthorized);
                        res.error.message = "Token không thuộc tài khoản đang đăng nhập";
                        return res;
                    }
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);
                if (supplierId > 0)
                    query = query.Where(x => x.SupplierId == supplierId);
                if (!string.IsNullOrWhiteSpace(sequenceStatus))
                {
                    var parts = sequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var statuses = new List<short>();
                    foreach (var part in parts)
                    {
                        if (!short.TryParse(part, out var value))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Trạng thái không hợp lệ";
                            return res;
                        }

                        statuses.Add(value);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(sequenceAccountType))
                {
                    var types = sequenceAccountType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(x => x.ToUpperInvariant())
                        .Distinct().ToArray();
                    if (types.Any(x => x is not (EN_Account_Type.ADM or EN_Account_Type.CUS)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        return res;
                    }

                    query = query.Where(x => types.Contains(x.AccountType));
                }

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListBySequenceStatusSequenceAccountTypeSupplierId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByGroupPermitId(string sequenceGroupPermit)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {
                var ids = sequenceGroupPermit?.TrimStart().StartsWith('[') == true ? ParseIds(sequenceGroupPermit) : (sequenceGroupPermit ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(int.Parse)
                    .Distinct().ToList();
                if (ids.Count == 0 || ids.Any(x => x <= 0))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                if (ids != null)
                {
                    if (await _context.GroupPermits.AsNoTracking()
                        .CountAsync(x => ids.Contains(x.Id) && x.SupplierId > 0 && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId) && x.Status != -1) != ids.Count)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Có nhóm quyền không tồn tại hoặc đã bị xóa";
                        return res;
                    }

                    query = query.Where(x => x.GroupPermitAccounts.Any(g => ids.Contains(g.GroupPermitId) && g.GroupPermit.SupplierId == x.SupplierId));
                }

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex) when (ex is JsonException or FormatException or OverflowException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Danh sách nhóm quyền không hợp lệ";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByGroupPermitId));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> GetListByOnlineConnection()
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var query = Scope().AsNoTracking()
                    .Where(x => x.Status != -1);

                query = query.Where(x => x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS);

                query = query.Where(x => _context.Connections.Any(c => c.AccountId == x.Id));

                var total = await query.CountAsync();

                var filtered = total;
                var data = filtered == 0 ? [] : await LoadAccounts(query.OrderByDescending(x => x.Id).Take(1000));
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
                res.data = data;
                res.data2nd = new
                {
                    recordsFiltered = filtered,
                    recordsTotal = total,
                    page = 1,
                    record = 1000
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(GetListByOnlineConnection));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> Create(MReq_Account request)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var supplierId = request.SupplierId;

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId is > 0 ? supplierId : (int?)null, requireAdmin: true);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                request.UserName = request.UserName?.Trim().ToLowerInvariant();
                request.FirstName = request.FirstName?.Trim();
                request.LastName = request.LastName?.Trim();
                request.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
                request.Phone = request.Phone?.Trim();
                request.AccountType = request.AccountType?.Trim().ToUpperInvariant();
                if (request.Id != 0 || supplierId <= 0 || string.IsNullOrWhiteSpace(request.UserName) || !SecurityPasswordIsValid(request.Password) || request.AccountType is not (EN_Account_Type.ADM or EN_Account_Type.CUS))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        if (!await _context.Suppliers.AsNoTracking()
                            .AnyAsync(x => x.Id == supplierId && x.Status == 1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Không tìm thấy doanh nghiệp đang hoạt động";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (await _context.Accounts.AsNoTracking()
                            .AnyAsync(x => x.Status != -1 && (x.UserName == request.UserName || x.Phone == request.Phone || (x.Email != null && x.Email == request.Email))))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.Conflict);
                            res.error.message = "Tên đăng nhập, điện thoại hoặc email đã tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (request.ImageId > 0 && !await _context.Images.AsNoTracking()
                            .AnyAsync(x => x.Id == request.ImageId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Ảnh hồ sơ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (request.AddressId > 0 && !await _context.Addresses.AsNoTracking()
                            .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Địa chỉ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var now = DateTime.Now;
                        var actor = _currentUser.AccountId;

                        var newAccount = new Account
                        {
                            SupplierId = supplierId,
                            ExternalId = request.ExternalId,
                            UserName = request.UserName,
                            Password = BCrypt.Net.BCrypt.HashString(request.Password, BCrypt.Net.SaltRevision.Revision2Y),
                            FirstName = request.FirstName,
                            LastName = request.LastName,
                            AccountType = request.AccountType,
                            IsDriver = request.IsDriver,
                            AddressId = request.AddressId > 0 ? request.AddressId : null,
                            AddressText = request.AddressText?.Trim(),
                            Email = request.Email,
                            Phone = request.Phone,
                            Status = request.Status,
                            AccountDetail = new AccountDetail
                            {
                                FirstNameSlug = StringHelper.ToUrlClean(request.FirstName),
                                LastNameSlug = StringHelper.ToUrlClean(request.LastName),
                                QrCode = request.QrCode?.Trim(),
                                Birthday = request.Birthday,
                                Gender = request.Gender,
                                IdCard = request.IdCard?.Trim(),
                                TaxNumber = request.TaxNumber?.Trim(),
                                ImageId = request.ImageId > 0 ? request.ImageId : null,
                                Position = request.Position?.Trim(),
                                FolkId = request.FolkId,
                                Remark = request.Remark?.Trim(),
                                CreatedAt = now,
                                CreatedBy = actor
                            }
                        };

                        var assignmentsResult = await _s_AccountBusinessUnit.PrepareAssignments(new() { [newAccount] = request.AccountBusinessUnitObjs });
                        if (assignmentsResult.result != 1)
                        {
                            await transaction.RollbackAsync();
                            return new(assignmentsResult.result, assignmentsResult.error.code, assignmentsResult.error.message);
                        }

                        _context.Accounts.Add(newAccount);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        res.result = 1;
                        res.error.code = 201;
                        res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                        res.data = (await LoadAccounts(_context.Accounts.AsNoTracking()
                            .Where(x => x.Id == newAccount.Id && x.SupplierId == supplierId))).SingleOrDefault();
                    }
                    catch
                    {
                        if (_context.Database.CurrentTransaction != null)
                            await transaction.RollbackAsync();
                        throw;
                    }
                }
                if (res.data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(Create));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> RegistAccountPermit(MReq_AccountCreate request, EN_TypeSend typeSend, string jsonlstActionId, string linkLogin = "")
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                if (request == null || !Enum.IsDefined(typeSend))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var actionIds = ParseIds(jsonlstActionId);
                var groupIds = ParseIds(request.JsonGroupPermitId);
                var supplierId = request.SupplierId;

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId is > 0 ? supplierId : (int?)null, requireAdmin: true);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                request.UserName = request.UserName?.Trim().ToLowerInvariant();
                request.FirstName = request.FirstName?.Trim();
                request.LastName = request.LastName?.Trim();
                request.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
                request.Phone = request.Phone?.Trim();
                request.AccountType = request.AccountType?.Trim().ToUpperInvariant();
                if (request.Id != 0 || supplierId <= 0 || string.IsNullOrWhiteSpace(request.UserName) || !SecurityPasswordIsValid(request.Password) || request.AccountType is not (EN_Account_Type.ADM or EN_Account_Type.CUS))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                if (actionIds.Any(x => x <= 0) || groupIds.Any(x => x <= 0))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        if (!await _context.Suppliers.AsNoTracking()
                            .AnyAsync(x => x.Id == supplierId && x.Status == 1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Không tìm thấy doanh nghiệp đang hoạt động";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (await _context.Accounts.AsNoTracking()
                            .AnyAsync(x => x.Status != -1 && (x.UserName == request.UserName || x.Phone == request.Phone || (x.Email != null && x.Email == request.Email))))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.Conflict);
                            res.error.message = "Tên đăng nhập, điện thoại hoặc email đã tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (groupIds.Count > 0 && await _context.GroupPermits.AsNoTracking()
                            .CountAsync(x => groupIds.Contains(x.Id) && x.SupplierId == supplierId && x.Status == 1) != groupIds.Count)
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Có nhóm quyền không tồn tại hoặc không hoạt động";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (actionIds.Count > 0 && (actionIds.Any(x => x <= 0) || await _context.Actions.AsNoTracking()
                            .CountAsync(x => actionIds.Contains(x.Id)) != actionIds.Count))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Có thao tác không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (request.ImageId > 0 && !await _context.Images.AsNoTracking()
                            .AnyAsync(x => x.Id == request.ImageId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Ảnh hồ sơ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (request.AddressId > 0 && !await _context.Addresses.AsNoTracking()
                            .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Địa chỉ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var groupActionIds = groupIds.Count == 0 ? new List<int>() : await _context.GroupPermitActions.AsNoTracking()
                            .Where(x => groupIds.Contains(x.GroupPermitId) && x.Status == 1)
                            .Select(x => x.ActionId)
                            .Distinct()
                            .ToListAsync();
                        var allActionIds = actionIds.Concat(groupActionIds)
                            .Distinct().ToArray();
                        var maxActionId = allActionIds.Length == 0 ? 0 : await _context.AccountActions.AsNoTracking()
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.Id)
                            .FirstOrDefaultAsync();
                        var now = DateTime.Now;
                        var actor = _currentUser.AccountId;

                        var newAccount = new Account
                        {
                            SupplierId = supplierId,
                            ExternalId = request.ExternalId,
                            UserName = request.UserName,
                            Password = BCrypt.Net.BCrypt.HashString(request.Password, BCrypt.Net.SaltRevision.Revision2Y),
                            FirstName = request.FirstName,
                            LastName = request.LastName,
                            AccountType = request.AccountType,
                            IsDriver = request.IsDriver,
                            AddressId = request.AddressId > 0 ? request.AddressId : null,
                            AddressText = request.AddressText?.Trim(),
                            Email = request.Email,
                            Phone = request.Phone,
                            Status = request.Status,
                            AccountDetail = new AccountDetail
                            {
                                FirstNameSlug = StringHelper.ToUrlClean(request.FirstName),
                                LastNameSlug = StringHelper.ToUrlClean(request.LastName),
                                QrCode = request.QrCode?.Trim(),
                                Birthday = request.Birthday,
                                Gender = request.Gender,
                                IdCard = request.IdCard?.Trim(),
                                TaxNumber = request.TaxNumber?.Trim(),
                                ImageId = request.ImageId > 0 ? request.ImageId : null,
                                Position = request.Position?.Trim(),
                                FolkId = request.FolkId,
                                Remark = request.Remark?.Trim(),
                                CreatedAt = now,
                                CreatedBy = actor
                            }
                        };
                        foreach (var actionId in allActionIds)
                        {
                            newAccount.AccountActions.Add(new AccountAction { Id = checked(++maxActionId), SupplierId = supplierId, ActionId = actionId, CreatedBy = actor, Status = 1 });
                        }

                        foreach (var groupId in groupIds)
                        {
                            newAccount.GroupPermitAccounts.Add(new GroupPermitAccount { GroupPermitId = groupId, CreatedAt = now, CreatedBy = actor });
                        }

                        var assignmentsResult = await _s_AccountBusinessUnit.PrepareAssignments(new() { [newAccount] = request.AccountBusinessUnitObjs });
                        if (assignmentsResult.result != 1)
                        {
                            await transaction.RollbackAsync();
                            return new(assignmentsResult.result, assignmentsResult.error.code, assignmentsResult.error.message);
                        }

                        _context.Accounts.Add(newAccount);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        res.result = 1;
                        res.error.code = 201;
                        res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                        res.data = (await LoadAccounts(_context.Accounts.AsNoTracking()
                            .Where(x => x.Id == newAccount.Id && x.SupplierId == supplierId))).SingleOrDefault();
                    }
                    catch
                    {
                        if (_context.Database.CurrentTransaction != null)
                            await transaction.RollbackAsync();
                        throw;
                    }
                }
                if (res.data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                if (res.result == 1 && request.Status == 1)
                {
                    var account = new Account
                    {
                        Id = res.data.Id,
                        SupplierId = res.data.SupplierId,
                        Phone = res.data.Phone,
                        Email = res.data.Email
                    };
                    var sent = false;
                    var notificationAccount = account;
                    var notificationSubject = "Thông tin tài khoản";
                    var notificationMessage = $"Tài khoản: {request.UserName}. Mật khẩu: {request.Password}. Đường dẫn đăng nhập: {linkLogin}";
                    if (typeSend == EN_TypeSend.Phone)
                    {
                        sent = await _sendSms.SendAccountMessage(notificationAccount.Phone, notificationMessage);
                    }
                    else if (typeSend == EN_TypeSend.Email && !string.IsNullOrWhiteSpace(notificationAccount.Email))
                    {
                        var mailConfig = await _context.SupplierConfigs.AsNoTracking()
                            .Where(x => x.SupplierId == notificationAccount.SupplierId && x.Status == 1)
                            .OrderByDescending(x => x.Id)
                            .FirstOrDefaultAsync();
                        var mailBody = System.Net.WebUtility.HtmlEncode(notificationMessage);
                        sent = mailConfig == null
                            ? await _sendMailSMTP.SendMail(notificationAccount.Email, notificationSubject, mailBody) == 1
                            : await _sendMailSMTP.SendMailBySupplierConfig(mailConfig, notificationAccount.Email, notificationSubject, mailBody) == 1;
                    }
                    res.data2nd = new
                    {
                        notificationSent = sent
                    };
                }

            }
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(RegistAccountPermit));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> RegistAccountListWithPermit(int supplierId, string accountType, string jsonlstActionId, string jsonAccountList, int createdBy)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {
                var items = JsonConvert.DeserializeObject<List<MReq_AccountCreate_List>>(jsonAccountList ?? "") ?? [];
                if (items.Count == 0 || items.Any(x => x == null))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var requests = items.Select(x => new MReq_Account
                {
                    SupplierId = supplierId,
                    AccountType = accountType,
                    IsDriver = x.IsDriver,
                    AccountBusinessUnitObjs = JsonConvert.SerializeObject(x.AccountBusinessUnitObjs),
                    UserName = x.UserName,
                    Password = x.Password,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    Phone = x.Phone,
                    Birthday = x.Birthday.HasValue ? DateOnly.FromDateTime(x.Birthday.Value) : null,
                    Gender = x.Gender,
                    Position = x.Position,
                    Remark = x.Remark,
                    Status = 1
                }).ToList();

                {
                    List<int> actionIds = ParseIds(jsonlstActionId);

                    if (requests.Count > 1000)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                        return res;
                    }

                    var batchSupplierId = requests[0].SupplierId;
                    var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, batchSupplierId is > 0 ? batchSupplierId : (int?)null, requireAdmin: true);
                    if (denied != null)
                    {
                        res.result = 0;
                        res.error.code = denied.StatusCode;
                        res.error.message = denied.Message;
                        return res;
                    }

                    foreach (var item in requests)
                    {
                        item.UserName = item.UserName?.Trim().ToLowerInvariant();
                        item.FirstName = item.FirstName?.Trim();
                        item.LastName = item.LastName?.Trim();
                        item.Email = string.IsNullOrWhiteSpace(item.Email) ? null : item.Email.Trim().ToLowerInvariant();
                        item.Phone = item.Phone?.Trim();
                        item.AccountType = item.AccountType?.Trim().ToUpperInvariant();
                        if (!Validator.TryValidateObject(item, new ValidationContext(item), null, true) || batchSupplierId <= 0 || string.IsNullOrWhiteSpace(item.UserName) || !SecurityPasswordIsValid(item.Password) || item.AccountType is not (EN_Account_Type.ADM or EN_Account_Type.CUS))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                            return res;
                        }
                    }

                    var usernames = requests.Select(x => x.UserName).ToArray();
                    var phones = requests.Select(x => x.Phone).ToArray();
                    var emails = requests.Where(x => x.Email != null)
                        .Select(x => x.Email).ToArray();
                    if (usernames.Distinct().Count() != usernames.Length || phones.Distinct().Count() != phones.Length || emails.Distinct().Count() != emails.Length)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Danh sách gửi lên trùng tên đăng nhập, điện thoại hoặc email";
                        return res;
                    }

                    if (actionIds.Any(x => x <= 0))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                        return res;
                    }

                    using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                    try
                    {
                        if (!await _context.Suppliers.AsNoTracking()
                            .AnyAsync(x => x.Id == batchSupplierId && x.Status == 1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Không tìm thấy doanh nghiệp đang hoạt động";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (await _context.Accounts.AsNoTracking()
                            .AnyAsync(x => x.Status != -1 && (usernames.Contains(x.UserName) || phones.Contains(x.Phone) || (x.Email != null && emails.Contains(x.Email)))))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.Conflict);
                            res.error.message = "Tên đăng nhập, điện thoại hoặc email đã tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (actionIds.Count > 0 && (actionIds.Any(x => x <= 0) || await _context.Actions.AsNoTracking()
                            .CountAsync(x => actionIds.Contains(x.Id)) != actionIds.Count))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Có thao tác không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var imageIds = requests.Where(x => x.ImageId > 0)
                            .Select(x => x.ImageId.Value)
                            .Distinct().ToArray();
                        var addressIds = requests.Where(x => x.AddressId > 0)
                            .Select(x => x.AddressId.Value)
                            .Distinct().ToArray();
                        if (imageIds.Length > 0 && await _context.Images.AsNoTracking()
                            .CountAsync(x => imageIds.Contains(x.Id) && x.Status != -1) != imageIds.Length)
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Ảnh hồ sơ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (addressIds.Length > 0 && await _context.Addresses.AsNoTracking()
                            .CountAsync(x => addressIds.Contains(x.Id) && x.Status != -1) != addressIds.Length)
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Địa chỉ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var allActionIds = actionIds.ToArray();
                        var maxActionId = allActionIds.Length == 0 ? 0 : await _context.AccountActions.AsNoTracking()
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.Id)
                            .FirstOrDefaultAsync();
                        var now = DateTime.Now;
                        var actor = _currentUser.AccountId;
                        var accounts = new List<Account>(requests.Count);
                        foreach (var item in requests)
                        {
                            var newAccount = new Account
                            {
                                SupplierId = batchSupplierId,
                                ExternalId = item.ExternalId,
                                UserName = item.UserName,
                                Password = BCrypt.Net.BCrypt.HashString(item.Password, BCrypt.Net.SaltRevision.Revision2Y),
                                FirstName = item.FirstName,
                                LastName = item.LastName,
                                AccountType = item.AccountType,
                                IsDriver = item.IsDriver,
                                AddressId = item.AddressId > 0 ? item.AddressId : null,
                                AddressText = item.AddressText?.Trim(),
                                Email = item.Email,
                                Phone = item.Phone,
                                Status = item.Status,
                                AccountDetail = new AccountDetail
                                {
                                    FirstNameSlug = StringHelper.ToUrlClean(item.FirstName),
                                    LastNameSlug = StringHelper.ToUrlClean(item.LastName),
                                    QrCode = item.QrCode?.Trim(),
                                    Birthday = item.Birthday,
                                    Gender = item.Gender,
                                    IdCard = item.IdCard?.Trim(),
                                    TaxNumber = item.TaxNumber?.Trim(),
                                    ImageId = item.ImageId > 0 ? item.ImageId : null,
                                    Position = item.Position?.Trim(),
                                    FolkId = item.FolkId,
                                    Remark = item.Remark?.Trim(),
                                    CreatedAt = now,
                                    CreatedBy = actor
                                }
                            };
                            foreach (var actionId in allActionIds)
                            {
                                newAccount.AccountActions.Add(new AccountAction { Id = checked(++maxActionId), SupplierId = batchSupplierId, ActionId = actionId, CreatedBy = actor, Status = 1 });
                            }

                            accounts.Add(newAccount);
                        }

                        var assignmentsResult = await _s_AccountBusinessUnit.PrepareAssignments(
                            accounts.Zip(requests).ToDictionary(x => x.First, x => x.Second.AccountBusinessUnitObjs));
                        if (assignmentsResult.result != 1)
                        {
                            await transaction.RollbackAsync();
                            return new(assignmentsResult.result, assignmentsResult.error.code, assignmentsResult.error.message);
                        }

                        _context.Accounts.AddRange(accounts);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                        var ids = accounts.Select(x => x.Id).ToArray();
                        res.result = 1;
                        res.error.code = 201;
                        res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                        res.data = await LoadAccounts(_context.Accounts.AsNoTracking()
                            .Where(x => ids.Contains(x.Id) && x.SupplierId == batchSupplierId));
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
            }
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(RegistAccountListWithPermit));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> Register(MReq_AccountCreate request, EN_TypeSend typeSend)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                if (request == null || !Enum.IsDefined(typeSend) || (typeSend == EN_TypeSend.Email && string.IsNullOrWhiteSpace(request.Email)))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                // Đăng ký công khai chỉ tạo tài khoản không quản trị chờ xác minh, không nhận quyền từ client.
                request.AccountType = request.AccountType?.Trim().ToUpperInvariant() ?? EN_Account_Type.CUS;
                if (request.AccountType != EN_Account_Type.CUS)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Đăng ký công khai không được cấp tài khoản quản trị";
                    return res;
                }

                request.Status = 2;
                request.JsonGroupPermitId = null;
                request.AccountBusinessUnitObjs = null;

                var supplierId = request.SupplierId;

                request.UserName = request.UserName?.Trim().ToLowerInvariant();
                request.FirstName = request.FirstName?.Trim();
                request.LastName = request.LastName?.Trim();
                request.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
                request.Phone = request.Phone?.Trim();
                request.AccountType = request.AccountType?.Trim().ToUpperInvariant();
                if (request.Id != 0 || supplierId <= 0 || string.IsNullOrWhiteSpace(request.UserName) || !SecurityPasswordIsValid(request.Password) || request.AccountType is not (EN_Account_Type.ADM or EN_Account_Type.CUS))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        if (!await _context.Suppliers.AsNoTracking()
                            .AnyAsync(x => x.Id == supplierId && x.Status == 1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Không tìm thấy doanh nghiệp đang hoạt động";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (await _context.Accounts.AsNoTracking()
                            .AnyAsync(x => x.Status != -1 && (x.UserName == request.UserName || x.Phone == request.Phone || (x.Email != null && x.Email == request.Email))))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.Conflict);
                            res.error.message = "Tên đăng nhập, điện thoại hoặc email đã tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (request.ImageId > 0 && !await _context.Images.AsNoTracking()
                            .AnyAsync(x => x.Id == request.ImageId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Ảnh hồ sơ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (request.AddressId > 0 && !await _context.Addresses.AsNoTracking()
                            .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = (int)(HttpStatusCode.BadRequest);
                            res.error.message = "Địa chỉ không tồn tại";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var now = DateTime.Now;
                        var actor = 0;

                        var newAccount = new Account
                        {
                            SupplierId = supplierId,
                            ExternalId = request.ExternalId,
                            UserName = request.UserName,
                            Password = BCrypt.Net.BCrypt.HashString(request.Password, BCrypt.Net.SaltRevision.Revision2Y),
                            FirstName = request.FirstName,
                            LastName = request.LastName,
                            AccountType = request.AccountType,
                            IsDriver = request.IsDriver,
                            AddressId = request.AddressId > 0 ? request.AddressId : null,
                            AddressText = request.AddressText?.Trim(),
                            Email = request.Email,
                            Phone = request.Phone,
                            Status = request.Status,
                            AccountDetail = new AccountDetail
                            {
                                FirstNameSlug = StringHelper.ToUrlClean(request.FirstName),
                                LastNameSlug = StringHelper.ToUrlClean(request.LastName),
                                QrCode = request.QrCode?.Trim(),
                                Birthday = request.Birthday,
                                Gender = request.Gender,
                                IdCard = request.IdCard?.Trim(),
                                TaxNumber = request.TaxNumber?.Trim(),
                                ImageId = request.ImageId > 0 ? request.ImageId : null,
                                Position = request.Position?.Trim(),
                                FolkId = request.FolkId,
                                Remark = request.Remark?.Trim(),
                                CreatedAt = now,
                                CreatedBy = actor
                            }
                        };

                        _context.Accounts.Add(newAccount);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        res.result = 1;
                        res.error.code = 201;
                        res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                        res.data = (await LoadAccounts(_context.Accounts.AsNoTracking()
                            .Where(x => x.Id == newAccount.Id && x.SupplierId == supplierId))).SingleOrDefault();
                    }
                    catch
                    {
                        if (_context.Database.CurrentTransaction != null)
                            await transaction.RollbackAsync();
                        throw;
                    }
                }
                if (res.data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_CREATE;
                    return res;
                }

                var account = res.data;
                var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                var destination = typeSend == EN_TypeSend.Email ? account.Email : account.Phone;
                VertifyPhone challenge;
                using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        var maxId = await _context.VertifyPhones.AsNoTracking()
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.Id)
                            .FirstOrDefaultAsync();
                        challenge = new VertifyPhone
                        {
                            Id = checked(maxId + 1),
                            ActiveId = account.Id,
                            ActiveCode = "REG:" + code,
                            PhoneNumber = destination?.Length <= 50 ? destination : null,
                            TimesLimitFail = 5,
                            TimesFail = 0,
                            Status = 1,
                            VertifyType = (int)typeSend,
                            Timer = DateTime.Now,
                            CreatedAt = DateTime.Now,
                            CreatedBy = account.Id
                        };
                        _context.VertifyPhones.Add(challenge);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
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

                var sent = false;
                var notificationAccount = new Account { Id = account.Id, SupplierId = account.SupplierId, Email = account.Email, Phone = account.Phone };
                var notificationSubject = "Xác minh tài khoản";
                var notificationMessage = $"Mã xác minh tài khoản: {code}. Mã có hiệu lực 5 phút.";
                if (typeSend == EN_TypeSend.Phone)
                {
                    sent = await _sendSms.SendAccountMessage(notificationAccount.Phone, notificationMessage);
                }
                else if (typeSend == EN_TypeSend.Email && !string.IsNullOrWhiteSpace(notificationAccount.Email))
                {
                    var mailConfig = await _context.SupplierConfigs.AsNoTracking()
                        .Where(x => x.SupplierId == notificationAccount.SupplierId && x.Status == 1)
                        .OrderByDescending(x => x.Id)
                        .FirstOrDefaultAsync();
                    var mailBody = System.Net.WebUtility.HtmlEncode(notificationMessage);
                    sent = mailConfig == null
                        ? await _sendMailSMTP.SendMail(notificationAccount.Email, notificationSubject, mailBody) == 1
                        : await _sendMailSMTP.SendMailBySupplierConfig(mailConfig, notificationAccount.Email, notificationSubject, mailBody) == 1;
                }
                if (!sent)
                {
                    await _context.VertifyPhones.Where(x => x.Id == challenge.Id && x.Status == 1)
                        .ExecuteUpdateAsync(x => x.SetProperty(y => y.Status, (short?)0));
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Đã tạo tài khoản chờ xác minh nhưng chưa gửi được mã; kiểm tra cấu hình gửi tin";
                    res.data = account;
                    res.data2nd = new
                    {
                        vertifyId = challenge.Id,
                        notificationSent = false
                    };
                    return res;
                }

                res.result = 1;
                res.error.code = 201;
                res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                res.data = account;
                res.data2nd = new
                {
                    vertifyId = challenge.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(Register));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> Update(MReq_AccountUpdate request, int updatedBy)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request?.SupplierId is > 0 ? request?.SupplierId : (int?)null, requireAdmin: true);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                if (request == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var id = request.Id;
                if (id <= 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }

                request.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
                request.Phone = request.Phone?.Trim();
                var groupIds = request.JsonGroupPermitId == null ? null : ParseIds(request.JsonGroupPermitId);
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var account = await Scope().Include(x => x.AccountDetail)
                        .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1 && (request.SupplierId <= 0 || x.SupplierId == request.SupplierId));
                    if (account == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.NotFound);
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (request.AccountType?.Trim().ToUpperInvariant() is not (EN_Account_Type.ADM or EN_Account_Type.CUS))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Forbidden);
                        res.error.message = "Loại tài khoản không hợp lệ";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (await _context.Accounts.AsNoTracking()
                        .AnyAsync(x => x.Id != id && x.Status != -1 && (x.Phone == request.Phone || (request.Email != null && x.Email == request.Email))))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Conflict);
                        res.error.message = "Điện thoại hoặc email đã được sử dụng";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (request.ImageId > 0 && !await _context.Images.AsNoTracking()
                        .AnyAsync(x => x.Id == request.ImageId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Ảnh hồ sơ không tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (request.AddressId > 0 && !await _context.Addresses.AsNoTracking()
                        .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Địa chỉ không tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (request.Status == -1 && await Scope().AsNoTracking()
                        .Where(x => x.Id == id).AnyAsync(x =>
                            x.TransportVehicles.Any(v => v.Status != -1)
                            || x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                && t.Trip.Status != -1 && t.Trip.Status != (short)EN_Trip_Status.Completed
                                && t.Trip.Status != (short)EN_Trip_Status.Cancelled)
                            || x.VehicleHandoverHandoverDrivers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                            || x.VehicleHandoverReceivedDrivers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)))
                    {
                        res.error.code = 400;
                        res.error.message = "Không được xóa tài khoản còn là tài xế mặc định hoặc còn nghiệp vụ chưa kết thúc.";
                        return res;
                    }

                    account.FirstName = request.FirstName.Trim();
                    account.LastName = request.LastName.Trim();
                    account.Phone = request.Phone;
                    account.Email = request.Email;
                    account.AddressText = request.AddressText?.Trim();
                    account.AddressId = request.AddressId > 0 ? request.AddressId : null;
                    account.AccountType = request.AccountType.Trim().ToUpperInvariant();
                    account.IsDriver = request.IsDriver;
                    account.Status = request.Status;

                    if (account.AccountDetail == null)
                    {
                        account.AccountDetail = new AccountDetail
                        {
                            FirstNameSlug = StringHelper.ToUrlClean(request.FirstName),
                            LastNameSlug = StringHelper.ToUrlClean(request.LastName),
                            QrCode = request.QrCode?.Trim(),
                            Birthday = request.Birthday,
                            Gender = request.Gender,
                            IdCard = request.IdCard?.Trim(),
                            TaxNumber = request.TaxNumber?.Trim(),
                            ImageId = request.ImageId > 0 ? request.ImageId : null,
                            Position = request.Position?.Trim(),
                            FolkId = request.FolkId,
                            Remark = request.Remark?.Trim(),
                            CreatedAt = DateTime.Now,
                            CreatedBy = _currentUser.AccountId
                        };
                    }
                    else
                    {
                        var detail = account.AccountDetail;
                        detail.FirstNameSlug = StringHelper.ToUrlClean(account.FirstName);
                        detail.LastNameSlug = StringHelper.ToUrlClean(account.LastName);
                        detail.QrCode = request.QrCode?.Trim();
                        detail.Birthday = request.Birthday;
                        detail.Gender = request.Gender;
                        detail.IdCard = request.IdCard?.Trim();
                        detail.TaxNumber = request.TaxNumber?.Trim();
                        detail.ImageId = request.ImageId > 0 ? request.ImageId : null;
                        detail.Position = request.Position?.Trim();
                        detail.FolkId = request.FolkId;
                        detail.Remark = request.Remark?.Trim();
                        detail.UpdatedAt = DateTime.Now;
                        detail.UpdatedBy = _currentUser.AccountId;
                    }

                    if (groupIds != null)
                    {
                        if (groupIds.Count > 0 && (groupIds.Any(x => x <= 0) || await _context.GroupPermits.AsNoTracking()
                            .CountAsync(x => groupIds.Contains(x.Id) && x.SupplierId == account.SupplierId && x.Status == 1) != groupIds.Count))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Có nhóm quyền không tồn tại hoặc không hoạt động";
                            await transaction.RollbackAsync();
                            return res;
                        }

                        var oldIds = await _context.GroupPermitAccounts.AsNoTracking()
                            .Where(x => x.AccountId == id && x.GroupPermit.SupplierId == account.SupplierId)
                            .Select(x => x.GroupPermitId)
                            .ToListAsync();
                        var oldActions = await _context.GroupPermitActions.AsNoTracking()
                            .Where(x => oldIds.Contains(x.GroupPermitId) && x.Status == 1)
                            .Select(x => x.ActionId)
                            .Distinct()
                            .ToListAsync();
                        var newActions = await _context.GroupPermitActions.AsNoTracking()
                            .Where(x => groupIds.Contains(x.GroupPermitId) && x.Status == 1)
                            .Select(x => x.ActionId)
                            .Distinct()
                            .ToListAsync();
                        var existing = await _context.AccountActions.Where(x => x.SupplierId == account.SupplierId && x.AccountId == id)
                            .ToListAsync();
                        var remove = existing.Where(x => oldActions.Contains(x.ActionId) && !newActions.Contains(x.ActionId)).ToList();
                        _context.AccountActions.RemoveRange(remove);
                        var remaining = existing.Except(remove)
                            .Where(x => x.Status == 1)
                            .Select(x => x.ActionId)
                            .ToHashSet();
                        var maxId = await _context.AccountActions.AsNoTracking()
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.Id)
                            .FirstOrDefaultAsync();
                        _context.AccountActions.AddRange(newActions.Where(x => !remaining.Contains(x))
                            .Select(x => new AccountAction { Id = checked(++maxId), SupplierId = account.SupplierId, AccountId = id, ActionId = x, Status = 1, CreatedBy = _currentUser.AccountId }));
                        await _context.GroupPermitAccounts.Where(x => x.AccountId == id && oldIds.Contains(x.GroupPermitId))
                            .ExecuteDeleteAsync();
                        _context.GroupPermitAccounts.AddRange(groupIds.Select(x => new GroupPermitAccount { AccountId = id, GroupPermitId = x, CreatedAt = DateTime.Now, CreatedBy = _currentUser.AccountId }));

                    }

                    var assignmentsResult = await _s_AccountBusinessUnit.PrepareAssignments(new() { [account] = request.AccountBusinessUnitObjs });
                    if (assignmentsResult.result != 1)
                    {
                        await transaction.RollbackAsync();
                        return new(assignmentsResult.result, assignmentsResult.error.code, assignmentsResult.error.message);
                    }

                    if (account.Status == 0)
                    {
                        var now = DateTime.Now;
                        await _context.TransportVehicles
                            .Where(x => x.DriverId == account.Id && x.BusinessUnit.SupplierId == account.SupplierId)
                            .ExecuteUpdateAsync(x => x.SetProperty(v => v.DriverId, (int?)null)
                                .SetProperty(v => v.UpdatedAt, now)
                                .SetProperty(v => v.UpdatedBy, (int?)_currentUser.AccountId));
                    }

                    await _context.SaveChangesAsync();
                    // Response thao tác phải đọc được bản ghi vừa xóa mềm.
                    var response = (await LoadAccounts(Scope().AsNoTracking()
                        .Where(x => x.Id == id))).SingleOrDefault();
                    if (response == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    await transaction.CommitAsync();
                    res.data = response;
                    res.result = 1;
                    res.error.message = request.Status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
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
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(Update));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> UpdateInfo(MReq_AccountUpdate request)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                if (request == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var id = _currentUser.AccountId;
                if (id <= 0 || (request.Id != 0 && request.Id != id))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }

                request.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
                request.Phone = request.Phone?.Trim();
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var account = await Scope().Include(x => x.AccountDetail)
                        .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                    if (account == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.NotFound);
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (await _context.Accounts.AsNoTracking()
                        .AnyAsync(x => x.Id != id && x.Status != -1 && (x.Phone == request.Phone || (request.Email != null && x.Email == request.Email))))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.Conflict);
                        res.error.message = "Điện thoại hoặc email đã được sử dụng";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (request.ImageId > 0 && !await _context.Images.AsNoTracking()
                        .AnyAsync(x => x.Id == request.ImageId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Ảnh hồ sơ không tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (request.AddressId > 0 && !await _context.Addresses.AsNoTracking()
                        .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Địa chỉ không tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    account.FirstName = request.FirstName.Trim();
                    account.LastName = request.LastName.Trim();
                    account.Phone = request.Phone;
                    account.Email = request.Email;
                    account.AddressText = request.AddressText?.Trim();
                    account.AddressId = request.AddressId > 0 ? request.AddressId : null;

                    if (account.AccountDetail == null)
                    {
                        account.AccountDetail = new AccountDetail
                        {
                            FirstNameSlug = StringHelper.ToUrlClean(request.FirstName),
                            LastNameSlug = StringHelper.ToUrlClean(request.LastName),
                            QrCode = request.QrCode?.Trim(),
                            Birthday = request.Birthday,
                            Gender = request.Gender,
                            IdCard = request.IdCard?.Trim(),
                            TaxNumber = request.TaxNumber?.Trim(),
                            ImageId = request.ImageId > 0 ? request.ImageId : null,
                            Position = request.Position?.Trim(),
                            FolkId = request.FolkId,
                            Remark = request.Remark?.Trim(),
                            CreatedAt = DateTime.Now,
                            CreatedBy = _currentUser.AccountId
                        };
                    }
                    else
                    {
                        var detail = account.AccountDetail;
                        detail.FirstNameSlug = StringHelper.ToUrlClean(account.FirstName);
                        detail.LastNameSlug = StringHelper.ToUrlClean(account.LastName);
                        detail.QrCode = request.QrCode?.Trim();
                        detail.Birthday = request.Birthday;
                        detail.Gender = request.Gender;
                        detail.IdCard = request.IdCard?.Trim();
                        detail.TaxNumber = request.TaxNumber?.Trim();
                        detail.ImageId = request.ImageId > 0 ? request.ImageId : null;
                        detail.Position = request.Position?.Trim();
                        detail.FolkId = request.FolkId;
                        detail.Remark = request.Remark?.Trim();
                        detail.UpdatedAt = DateTime.Now;
                        detail.UpdatedBy = _currentUser.AccountId;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res = await GetById(id);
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
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(UpdateInfo));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                var changed = await UpdateStatusList(JsonConvert.SerializeObject(new[] { id }), status, updatedBy);
                res.result = changed.result;
                res.error.code = changed.error.code;
                res.error.message = changed.error.message;
                res.data = changed.data?.SingleOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(UpdateStatus));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_Account>>> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = new ResponseData<List<MRes_Account>>();
            try
            {
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: true);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var ids = ParseIds(sequenceIds);
                if (ids.Count == 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var query = Scope().Where(x => ids.Contains(x.Id) && x.Status != -1);
                if (await query.CountAsync() != ids.Count)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }

                if (status == -1 && await query.AsNoTracking().AnyAsync(x =>
                    x.TransportVehicles.Any(v => v.Status != -1)
                    || x.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                        && t.Trip.Status != -1 && t.Trip.Status != (short)EN_Trip_Status.Completed
                        && t.Trip.Status != (short)EN_Trip_Status.Cancelled)
                    || x.VehicleHandoverHandoverDrivers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                    || x.VehicleHandoverReceivedDrivers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)))
                {
                    res.error.code = 400;
                    res.error.message = "Danh sách có tài khoản còn là tài xế mặc định hoặc còn nghiệp vụ chưa kết thúc; chưa xóa tài khoản nào.";
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                if (status == 0)
                {
                    var now = DateTime.Now;
                    await _context.TransportVehicles
                        .Where(x => x.DriverId.HasValue && ids.Contains(x.DriverId.Value))
                        .ExecuteUpdateAsync(x => x.SetProperty(v => v.DriverId, (int?)null)
                            .SetProperty(v => v.UpdatedAt, now)
                            .SetProperty(v => v.UpdatedBy, (int?)_currentUser.AccountId));
                }

                // Account không có cột UpdatedBy; giữ tham số để tương thích contract mẫu.
                await query.ExecuteUpdateAsync(x => x.SetProperty(y => y.Status, status));
                var response = await LoadAccounts(Scope().AsNoTracking()
                    .Where(x => ids.Contains(x.Id)));
                await transaction.CommitAsync();
                res.result = 1;
                res.error.code = 200;
                res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                res.data = response;
            }
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(UpdateStatusList));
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
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: true);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                var account = await Scope().AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (account == null || id == _currentUser.AccountId)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (await _context.TransportVehicles.AsNoTracking()
                        .AnyAsync(x => x.DriverId == id) || await _context.TransportVehicleTrips.AsNoTracking()
                        .AnyAsync(x => x.DriverId == id) || await _context.VehicleHandovers.AsNoTracking()
                        .AnyAsync(x => x.HandoverDriverId == id || x.ReceivedDriverId == id))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Tài khoản còn liên kết với nghiệp vụ vận chuyển";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    await _context.AccountActions.Where(x => x.AccountId == id)
                        .ExecuteDeleteAsync();
                    await _context.GroupPermitAccounts.Where(x => x.AccountId == id)
                        .ExecuteDeleteAsync();
                    await _context.AccountBusinessUnits.Where(x => x.AccountId == id)
                        .ExecuteDeleteAsync();
                    await _context.AccountDetails.Where(x => x.AccountId == id)
                        .ExecuteDeleteAsync();
                    await _context.ManagedAccounts.Where(x => x.AccountId == id || x.ManagerAccountId == id)
                        .ExecuteDeleteAsync();
                    await _context.Connections.Where(x => x.AccountId == id)
                        .ExecuteDeleteAsync();
                    var count = await Scope().Where(x => x.Id == id)
                        .ExecuteDeleteAsync();
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.DELETE_SUCCESS;
                    res.data = count;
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
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(Delete));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<int>>> AssignBusinessUnits(MReq_Account_AssignBusinessUnits request, int supplierId)
        {
            var res = new ResponseData<List<int>>();
            try
            {
                if (request == null)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);
                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (denied != null) return new(0, denied.StatusCode, denied.Message);
                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var account = await Scope().FirstOrDefaultAsync(x => x.Id == request.AccountId
                        && x.SupplierId == supplierId && x.Status != -1);
                    if (account == null)
                    {
                        await transaction.RollbackAsync();
                        return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);
                    }
                    var result = await _s_AccountBusinessUnit.PrepareAssignments(new() { [account] = request.AccountBusinessUnitObjs });
                    if (result.result != 1)
                    {
                        await transaction.RollbackAsync();
                        return new(result.result, result.error.code, result.error.message);
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = await _context.AccountBusinessUnits.AsNoTracking().Where(x => x.AccountId == account.Id)
                        .Select(x => x.BusinessUnitId).Distinct().OrderBy(x => x).ToListAsync();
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
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(AssignBusinessUnits));
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        public async Task<ResponseData<object>> CreateListGroupPermit(int groupPermitId, string jsonAccountId, int createdBy)
        {
            var res = new ResponseData<object>();
            try
            {
                var accountIds = ParseIds(jsonAccountId);
                if (groupPermitId <= 0 || accountIds.Count == 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var permit = await _context.GroupPermits.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == groupPermitId && x.Status == 1 && x.SupplierId > 0 && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId));
                    if (permit == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Không tìm thấy nhóm quyền đang hoạt động";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var accounts = await Scope().AsNoTracking()
                        .Where(x => accountIds.Contains(x.Id) && x.SupplierId == permit.SupplierId && x.Status != -1)
                        .Select(x => new { x.Id, x.AccountType })
                        .ToListAsync();
                    if (accounts.Count != accountIds.Count)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Có tài khoản không tồn tại hoặc khác Supplier";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var duplicateIds = await _context.GroupPermitAccounts.AsNoTracking()
                        .Where(x => x.GroupPermitId == groupPermitId && accountIds.Contains(x.AccountId))
                        .Select(x => x.AccountId)
                        .ToListAsync();
                    if (duplicateIds.Count > 0)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = $"Tài khoản đã thuộc nhóm quyền: {string.Join(", ", duplicateIds)}";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var actionIds = await _context.GroupPermitActions.AsNoTracking()
                        .Where(x => x.GroupPermitId == groupPermitId && x.Status == 1)
                        .Select(x => x.ActionId)
                        .Distinct()
                        .ToListAsync();

                    if (actionIds.Count > 0 && (actionIds.Any(x => x <= 0) || await _context.Actions.AsNoTracking()
                            .CountAsync(x => actionIds.Contains(x.Id)) != actionIds.Count))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Nhóm chứa thao tác không tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var now = DateTime.Now;
                    var assignments = accountIds.Select(id => new GroupPermitAccount { GroupPermitId = groupPermitId, AccountId = id, CreatedBy = _currentUser.AccountId, CreatedAt = now }).ToList();
                    var additions = new List<AccountAction>();
                    if (actionIds.Count > 0)
                    {
                        var existing = await _context.AccountActions.Where(x => x.SupplierId == permit.SupplierId && accountIds.Contains(x.AccountId) && actionIds.Contains(x.ActionId))
                            .ToListAsync();
                        var pairs = existing.Select(x => (x.AccountId, x.ActionId))
                            .ToHashSet();
                        foreach (var item in existing)
                        {
                            item.Status = 1;
                            item.CreatedBy = _currentUser.AccountId;
                        }

                        var idMax = await _context.AccountActions.AsNoTracking()
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.Id)
                            .FirstOrDefaultAsync();
                        foreach (var accountId in accountIds)
                        {
                            foreach (var actionId in actionIds)
                            {
                                if (pairs.Add((accountId, actionId)))
                                {
                                    additions.Add(new AccountAction { Id = checked(++idMax), SupplierId = permit.SupplierId, AccountId = accountId, ActionId = actionId, CreatedBy = _currentUser.AccountId, Status = 1 });
                                }
                            }
                        }
                    }

                    _context.GroupPermitAccounts.AddRange(assignments);
                    _context.AccountActions.AddRange(additions);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(CreateListGroupPermit));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Gỡ thành viên nhóm và các Action tương ứng khỏi tài khoản.</summary>
        public async Task<ResponseData<int>> DeleteListGroupPermit(int groupPermitId, string jsonAccountId, int deletedBy)
        {
            var res = new ResponseData<int>();
            try
            {
                var accountIds = ParseIds(jsonAccountId);
                if (groupPermitId <= 0 || accountIds.Count == 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var permit = await _context.GroupPermits.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == groupPermitId && x.SupplierId > 0 && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId));
                    if (permit == null)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var accounts = await Scope().AsNoTracking()
                        .Where(x => accountIds.Contains(x.Id) && x.SupplierId == permit.SupplierId && x.Status != -1)
                        .Select(x => new { x.Id, x.AccountType })
                        .ToListAsync();
                    if (accounts.Count != accountIds.Count)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Có tài khoản không tồn tại hoặc khác Supplier";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var assignments = await _context.GroupPermitAccounts.Where(x => x.GroupPermitId == groupPermitId && accountIds.Contains(x.AccountId))
                        .ToListAsync();
                    if (assignments.Count != accountIds.Count)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Có tài khoản chưa thuộc nhóm quyền cần gỡ";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var actionIds = await _context.GroupPermitActions.AsNoTracking()
                        .Where(x => x.GroupPermitId == groupPermitId && x.Status == 1)
                        .Select(x => x.ActionId)
                        .Distinct()
                        .ToListAsync();
                    var revokedCount = 0;
                    if (actionIds.Count > 0)
                    {
                        revokedCount = await _context.AccountActions.Where(x => x.SupplierId == permit.SupplierId && accountIds.Contains(x.AccountId) && actionIds.Contains(x.ActionId) && x.Status == 1)
                            .ExecuteDeleteAsync();
                    }

                    _context.GroupPermitAccounts.RemoveRange(assignments);
                    var saved = await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.DELETE_SUCCESS;
                    res.data = saved + revokedCount;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (JsonException)
            {
                res.result = 0;
                res.error.code = (int)(HttpStatusCode.BadRequest);
                res.error.message = "Dữ liệu JSON không đúng định dạng";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(DeleteListGroupPermit));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Đặt mật khẩu theo danh sách số điện thoại trong Supplier hiện tại; giữ nguyên hoa/thường và khoảng trắng mật khẩu.</summary>
        public async Task<ResponseData<int>> ChangePasswordBySequencePhone(string sequencePhone, string password)
        {
            var res = new ResponseData<int>();
            try
            {
                if (string.IsNullOrWhiteSpace(sequencePhone) || !SecurityPasswordIsValid(password))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Danh sách điện thoại hoặc mật khẩu không hợp lệ; mật khẩu tối đa 50 ký tự/72 byte";
                    return res;
                }

                var phones = sequencePhone.Split(',')
                    .Select(x => x.Trim())
                    .Where(x => x.Length > 0)
                    .Distinct(StringComparer.Ordinal).ToList();
                if (phones.Count == 0 || phones.Count > 1000 || phones.Any(x => x.Length > 20 || !x.TrimStart('+').All(c => c >= '0' && c <= '9') || x.Count(c => c == '+') > 1 || x == "+"))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Danh sách số điện thoại không hợp lệ";
                    return res;
                }

                var variants = new List<HashSet<string>>();
                var normalized = new HashSet<string>(StringComparer.Ordinal);
                foreach (var phone in phones)
                {
                    var aliases = new HashSet<string>(StringComparer.Ordinal)
                    {
                        phone
                    };
                    if (phone.StartsWith("+856", StringComparison.Ordinal))
                    {
                        aliases.Add("0" + phone[4..]);
                    }

                    if (phone.StartsWith("0", StringComparison.Ordinal) && phone.Length > 9)
                    {
                        aliases.Add("+856" + phone[1..]);
                    }

                    if (phone.StartsWith("+84", StringComparison.Ordinal))
                    {
                        aliases.Add("0" + phone[3..]);
                    }

                    variants.Add(aliases);
                    normalized.UnionWith(aliases);
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: true);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: true);
                    if (denied != null)
                    {
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        res.result = 0;
                        res.error.code = denied.StatusCode;
                        res.error.message = denied.Message;
                        return res;
                    }

                    var normalizedPhones = normalized.ToList();
                    var accounts = await Scope().AsNoTracking()
                        .Where(x => x.Status != -1 && normalizedPhones.Contains(x.Phone))
                        .Select(x => new { x.Id, x.Phone, x.AccountType })
                        .ToListAsync();
                    if (accounts.Count == 0)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var foundPhones = accounts.Select(x => x.Phone)
                        .ToHashSet(StringComparer.Ordinal);
                    if (variants.Any(x => !x.Overlaps(foundPhones)))
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Có số điện thoại không tìm thấy tài khoản trong Supplier hiện tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var ids = accounts.Select(x => x.Id).ToList();
                    var hash = BCrypt.Net.BCrypt.HashString(password, BCrypt.Net.SaltRevision.Revision2Y);
                    var now = DateTime.Now;
                    var count = await Scope().Where(x => ids.Contains(x.Id) && x.Status != -1)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Password, hash));
                    await _context.VertifyPhones.Where(x => ids.Contains(x.ActiveId) && x.Status == 1 && x.ActiveCode.StartsWith("PWD:"))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (short?)0)
                        .SetProperty(x => x.ActiveCode, (string)null)
                        .SetProperty(x => x.UpdatedAt, (DateTime?)now));
                    await _context.AccountDetails.Where(x => ids.Contains(x.AccountId))
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.UpdatedAt, (DateTime?)now)
                        .SetProperty(x => x.UpdatedBy, (int?)_currentUser.AccountId));
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                    res.data = count;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Account), nameof(ChangePasswordBySequencePhone));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> ChangePassComparePass(string accessToken, string oldPass, string newPass)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                if (!_currentUser.IsAuthenticated || _currentUser.AccountId <= 0 || _currentUser.SupplierId <= 0
                    || claims == null
                    || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.AccountIdClaimType)?.Value, out var tokenAccountId)
                    || tokenAccountId != _currentUser.AccountId
                    || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.SupplierIdClaimType)?.Value, out var tokenSupplierId)
                    || tokenSupplierId != _currentUser.SupplierId)
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Token không hợp lệ hoặc không thuộc tài khoản đang đăng nhập.";
                    return res;
                }

                if (string.IsNullOrEmpty(oldPass) || Encoding.UTF8.GetByteCount(oldPass) > 72 || !SecurityPasswordIsValid(newPass))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Mật khẩu không hợp lệ hoặc vượt quá giới hạn 50 ký tự/72 byte.";
                    return res;
                }

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: false);
                if (denied != null)
                {
                    res.result = 0;
                    res.error.code = denied.StatusCode;
                    res.error.message = denied.Message;
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var account = await _context.Accounts.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == _currentUser.AccountId && x.Status == 1);
                    if (account == null)
                    {
                        res.result = 0;
                        res.error.code = 401;
                        res.error.message = "Tài khoản không tồn tại hoặc không hoạt động.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (!BCrypt.Net.BCrypt.Verify(oldPass, account.Password))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mật khẩu cũ không chính xác.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPass, BCrypt.Net.SaltRevision.Revision2Y);
                    await _context.Accounts.Where(x => x.Id == account.Id && x.SupplierId == account.SupplierId && x.Status == 1)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Password, passwordHash));
                    await _context.VertifyPhones.Where(x => x.ActiveId == account.Id && x.Status == 1 && x.ActiveCode.StartsWith("PWD:"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
            .SetProperty(x => x.ActiveCode, (string)null)
            .SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now));
                    await _context.AccountDetails.Where(x => x.AccountId == account.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now)
            .SetProperty(x => x.UpdatedBy, (int?)_currentUser.AccountId));
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Đổi mật khẩu thành công.";
                    res.data = _mapper.Map<MRes_Account>(account, opt => opt.Items["SecuritySummary"] = true);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(ChangePassComparePass), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> CheckAccount(string accessToken, string password)
        {
            var res = new ResponseData<int>();
            try
            {
                var claims = _jwtHelper.ValidateTokenOutClaims(accessToken)?.ToList();
                if (claims == null
                    || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.AccountIdClaimType)?.Value, out var tokenAccountId)
                    || !int.TryParse(claims.FirstOrDefault(x => x.Type == CurrentUser.SupplierIdClaimType)?.Value, out var tokenSupplierId)
                    || (_currentUser.IsAuthenticated && (tokenAccountId != _currentUser.AccountId || tokenSupplierId != _currentUser.SupplierId)))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Token không hợp lệ hoặc không thuộc tài khoản đang đăng nhập.";
                    return res;
                }

                if (string.IsNullOrEmpty(password) || Encoding.UTF8.GetByteCount(password) > 72)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Mật khẩu không hợp lệ.";
                    return res;
                }

                var tokenUser = new CurrentUser(null, new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")));
                var accessError = await SharedSystemSupport.CheckAccess(_context, tokenUser);
                if (accessError != null)
                    return new(0, accessError.StatusCode, accessError.Message);

                var account = await _context.Accounts.AsNoTracking()
                    .Where(x => x.Id == tokenAccountId && x.Status == 1)
                    .Select(x => new { x.Password })
                    .FirstOrDefaultAsync();
                if (account == null)
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Tài khoản không tồn tại hoặc không hoạt động.";
                    return res;
                }

                if (!BCrypt.Net.BCrypt.Verify(password, account.Password))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Mật khẩu không chính xác.";
                    return res;
                }

                res.result = 1;
                res.error.code = 200;
                res.error.message = "Xác thực tài khoản thành công.";
                res.data = 1;
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(CheckAccount), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> ResetPass(int id, string phone, string newPass, EN_TypeSend typeSend, int updatedBy)
        {
            var res = new ResponseData<int>();
            try
            {
                if (!(_currentUser.IsAuthenticated && _currentUser.AccountId > 0 && _currentUser.SupplierId > 0))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Bạn chưa đăng nhập.";
                    return res;
                }

                if (id <= 0 || !Enum.IsDefined(typeSend))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Thông tin yêu cầu không hợp lệ.";
                    return res;
                }

                if (string.IsNullOrEmpty(newPass))
                {
                    newPass = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
                }

                if (!SecurityPasswordIsValid(newPass))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Mật khẩu không hợp lệ hoặc vượt quá giới hạn 50 ký tự/72 byte.";
                    return res;
                }

                Account account;
                await using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: true);
                        if (accessError != null)
                        {
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            res.result = 0;
                            res.error.code = accessError.StatusCode;
                            res.error.message = accessError.Message;
                            return res;
                        }

                        account = await Scope().AsNoTracking()
                            .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                        if (account == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy tài khoản trong phạm vi được phép.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (!string.IsNullOrWhiteSpace(phone) && phone.Trim() != account.Phone)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Số điện thoại không khớp tài khoản cần đặt lại mật khẩu.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (string.IsNullOrWhiteSpace((typeSend == EN_TypeSend.Phone ? account.Phone : account.Email)))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Tài khoản chưa có thông tin nhận thông báo.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPass, BCrypt.Net.SaltRevision.Revision2Y);
                        var newStatus = account.Status;
                        await _context.Accounts.Where(x => x.Id == account.Id && x.SupplierId == account.SupplierId && x.Status != -1)
                            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Password, passwordHash)
                            .SetProperty(x => x.Status, newStatus));
                        await _context.VertifyPhones.Where(x => x.ActiveId == account.Id && x.Status == 1 && x.ActiveCode.StartsWith("PWD:"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
            .SetProperty(x => x.ActiveCode, (string)null)
            .SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now));
                        await _context.AccountDetails.Where(x => x.AccountId == account.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now)
            .SetProperty(x => x.UpdatedBy, (int?)_currentUser.AccountId));
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }

                var delivered = false;
                try
                {
                    var notificationAccount = account;
                    var notificationSubject = "Thông tin đăng nhập";
                    var notificationMessage = $"Tài khoản: {account.UserName}. Mật khẩu mới: {newPass}. Vui lòng đổi mật khẩu sau khi đăng nhập.";
                    if (typeSend == EN_TypeSend.Phone)
                    {
                        delivered = await _sendSms.SendAccountMessage(notificationAccount.Phone, notificationMessage);
                    }
                    else if (typeSend == EN_TypeSend.Email && !string.IsNullOrWhiteSpace(notificationAccount.Email))
                    {
                        var mailConfig = await _context.SupplierConfigs.AsNoTracking()
                            .Where(x => x.SupplierId == notificationAccount.SupplierId && x.Status == 1)
                            .OrderByDescending(x => x.Id)
                            .FirstOrDefaultAsync();
                        var mailBody = System.Net.WebUtility.HtmlEncode(notificationMessage);
                        delivered = mailConfig == null
                            ? await _sendMailSMTP.SendMail(notificationAccount.Email, notificationSubject, mailBody) == 1
                            : await _sendMailSMTP.SendMailBySupplierConfig(mailConfig, notificationAccount.Email, notificationSubject, mailBody) == 1;
                    }
                }
                catch (Exception notificationError)
                {
                    _logger.LogError("Account message delivery failed ({ExceptionType}).", notificationError.GetType().Name);
                }
                res.result = 1;
                res.error.code = 200;
                res.error.message = delivered ? "Đã đặt lại mật khẩu và gửi thông báo." : "Đã đặt lại mật khẩu nhưng chưa gửi được thông báo.";
                res.data = 1;
                res.data2nd = new
                {
                    messageDelivered = delivered
                };
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(ResetPass), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> ActiveAndResetPass(int id, string newPass, EN_TypeSend typeSend, int updatedBy)
        {
            var res = new ResponseData<int>();
            try
            {
                if (!(_currentUser.IsAuthenticated && _currentUser.AccountId > 0 && _currentUser.SupplierId > 0))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Bạn chưa đăng nhập.";
                    return res;
                }

                if (id <= 0 || !Enum.IsDefined(typeSend))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Thông tin yêu cầu không hợp lệ.";
                    return res;
                }

                if (string.IsNullOrEmpty(newPass))
                {
                    newPass = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
                }

                if (!SecurityPasswordIsValid(newPass))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Mật khẩu không hợp lệ hoặc vượt quá giới hạn 50 ký tự/72 byte.";
                    return res;
                }

                Account account;
                await using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, requireAdmin: true);
                        if (accessError != null)
                        {
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            res.result = 0;
                            res.error.code = accessError.StatusCode;
                            res.error.message = accessError.Message;
                            return res;
                        }

                        account = await Scope().AsNoTracking()
                            .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                        if (account == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy tài khoản trong phạm vi được phép.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        if (string.IsNullOrWhiteSpace((typeSend == EN_TypeSend.Phone ? account.Phone : account.Email)))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Tài khoản chưa có thông tin nhận thông báo.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPass, BCrypt.Net.SaltRevision.Revision2Y);
                        var newStatus = (short)1;
                        await _context.Accounts.Where(x => x.Id == account.Id && x.SupplierId == account.SupplierId && x.Status != -1)
                            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Password, passwordHash)
                            .SetProperty(x => x.Status, newStatus));
                        await _context.VertifyPhones.Where(x => x.ActiveId == account.Id && x.Status == 1 && x.ActiveCode.StartsWith("PWD:"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
            .SetProperty(x => x.ActiveCode, (string)null)
            .SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now));
                        await _context.AccountDetails.Where(x => x.AccountId == account.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now)
            .SetProperty(x => x.UpdatedBy, (int?)_currentUser.AccountId));
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }

                var delivered = false;
                try
                {
                    var notificationAccount = account;
                    var notificationSubject = "Thông tin đăng nhập";
                    var notificationMessage = $"Tài khoản: {account.UserName}. Mật khẩu mới: {newPass}. Vui lòng đổi mật khẩu sau khi đăng nhập.";
                    if (typeSend == EN_TypeSend.Phone)
                    {
                        delivered = await _sendSms.SendAccountMessage(notificationAccount.Phone, notificationMessage);
                    }
                    else if (typeSend == EN_TypeSend.Email && !string.IsNullOrWhiteSpace(notificationAccount.Email))
                    {
                        var mailConfig = await _context.SupplierConfigs.AsNoTracking()
                            .Where(x => x.SupplierId == notificationAccount.SupplierId && x.Status == 1)
                            .OrderByDescending(x => x.Id)
                            .FirstOrDefaultAsync();
                        var mailBody = System.Net.WebUtility.HtmlEncode(notificationMessage);
                        delivered = mailConfig == null
                            ? await _sendMailSMTP.SendMail(notificationAccount.Email, notificationSubject, mailBody) == 1
                            : await _sendMailSMTP.SendMailBySupplierConfig(mailConfig, notificationAccount.Email, notificationSubject, mailBody) == 1;
                    }
                }
                catch (Exception notificationError)
                {
                    _logger.LogError("Account message delivery failed ({ExceptionType}).", notificationError.GetType().Name);
                }
                res.result = 1;
                res.error.code = 200;
                res.error.message = delivered ? "Đã đặt lại mật khẩu và gửi thông báo." : "Đã đặt lại mật khẩu nhưng chưa gửi được thông báo.";
                res.data = 1;
                res.data2nd = new
                {
                    messageDelivered = delivered
                };
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(ActiveAndResetPass), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_VertifyPhone>> FortgotPass(string userName, EN_TypeSend typeSend)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                if (string.IsNullOrWhiteSpace(userName) || userName.Length > 100 || !Enum.IsDefined(typeSend))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Thông tin yêu cầu không hợp lệ.";
                    return res;
                }

                userName = userName.Trim().ToLowerInvariant();
                Account account;
                VertifyPhone challenge;
                var code = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
                var now = DateTime.Now;
                await using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
                {
                    try
                    {
                        var accounts = await _context.Accounts.AsNoTracking()
                            .Where(x => x.Status == 1 && (x.UserName == userName || x.Phone == userName || x.Email == userName))
                            .Take(2)
                            .ToListAsync();
                        if (accounts.Count != 1)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy tài khoản phù hợp.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        account = accounts[0];
                        var destination = (typeSend == EN_TypeSend.Phone ? account.Phone : account.Email);
                        if (string.IsNullOrWhiteSpace(destination))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Tài khoản chưa có thông tin nhận mã xác thực.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        var recentChallenge = await _context.VertifyPhones.AsNoTracking()
                            .AnyAsync(x => x.ActiveId == account.Id && x.Status == 1 && x.ActiveCode.StartsWith("PWD:") && x.Timer > now.AddMinutes(-1));
                        if (recentChallenge)
                        {
                            res.result = 0;
                            res.error.code = 429;
                            res.error.message = "Vui lòng chờ một phút trước khi yêu cầu mã mới.";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        await _context.VertifyPhones.Where(x => x.ActiveId == account.Id && x.Status == 1 && x.ActiveCode.StartsWith("PWD:"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
            .SetProperty(x => x.ActiveCode, (string)null)
            .SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now));
                        var maxId = await _context.VertifyPhones.AsNoTracking()
                            .OrderByDescending(x => x.Id)
                            .Select(x => x.Id)
                            .FirstOrDefaultAsync();
                        challenge = new VertifyPhone
                        {
                            Id = checked(maxId + 1),
                            ActiveId = account.Id,
                            ActiveCode = "PWD:" + code,
                            TimesLimitFail = 5,
                            TimesFail = 0,
                            // Legacy storage is limited to 50 characters; delivery uses the complete account contact.
                            PhoneNumber = destination.Length <= 50 ? destination : null,
                            Status = 1,
                            VertifyType = (int)typeSend,
                            CreatedAt = now,
                            CreatedBy = 0,
                            Timer = now
                        };
                        _context.VertifyPhones.Add(challenge);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }

                var delivered = false;
                try
                {
                    var notificationAccount = account;
                    var notificationSubject = "Mã xác thực đặt lại mật khẩu";
                    var notificationMessage = $"Mã xác thực của bạn là: {code}. Mã có hiệu lực 5 phút. Vui lòng không chia sẻ mã.";
                    if (typeSend == EN_TypeSend.Phone)
                    {
                        delivered = await _sendSms.SendAccountMessage(notificationAccount.Phone, notificationMessage);
                    }
                    else if (typeSend == EN_TypeSend.Email && !string.IsNullOrWhiteSpace(notificationAccount.Email))
                    {
                        var mailConfig = await _context.SupplierConfigs.AsNoTracking()
                            .Where(x => x.SupplierId == notificationAccount.SupplierId && x.Status == 1)
                            .OrderByDescending(x => x.Id)
                            .FirstOrDefaultAsync();
                        var mailBody = System.Net.WebUtility.HtmlEncode(notificationMessage);
                        delivered = mailConfig == null
                            ? await _sendMailSMTP.SendMail(notificationAccount.Email, notificationSubject, mailBody) == 1
                            : await _sendMailSMTP.SendMailBySupplierConfig(mailConfig, notificationAccount.Email, notificationSubject, mailBody) == 1;
                    }
                }
                catch (Exception notificationError)
                {
                    _logger.LogError("Account message delivery failed ({ExceptionType}).", notificationError.GetType().Name);
                }
                if (!delivered)
                {
                    await _context.VertifyPhones.Where(x => x.Id == challenge.Id && x.Status == 1)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
                        .SetProperty(x => x.ActiveCode, (string)null));
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Chưa gửi được mã xác thực. Vui lòng kiểm tra kênh gửi và thử lại.";
                    return res;
                }

                res.result = 1;
                res.error.code = 200;
                res.error.message = "Đã gửi mã xác thực.";
                res.data = _mapper.Map<MRes_VertifyPhone>(challenge, opt => opt.Items["SecuritySummary"] = true);
                var challengeDestination = (typeSend == EN_TypeSend.Phone ? account.Phone : account.Email);
                var atIndex = challengeDestination?.IndexOf('@') ?? -1;
                res.data.PhoneNumber = string.IsNullOrEmpty(challengeDestination) ? null
                    : atIndex > 0 ? challengeDestination[0] + "***" + challengeDestination[atIndex..]
                    : challengeDestination.Length > 4 ? "***" + challengeDestination[^4..] : "***";
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(FortgotPass), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_VertifyPhone>> VertifyForgotPass(int vertifyId, string code, string password)
        {
            var res = new ResponseData<MRes_VertifyPhone>();
            try
            {
                if (vertifyId <= 0 || !(code?.Length == 6 && code.All(x => x >= '0' && x <= '9')) || !SecurityPasswordIsValid(password))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Thông tin xác thực hoặc mật khẩu không hợp lệ.";
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var challenge = await _context.VertifyPhones.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == vertifyId && x.ActiveCode.StartsWith("PWD:"));
                    string validation = null;
                    var validationTime = DateTime.Now;
                    if (challenge == null || challenge.Status != 1 || challenge.TimesFail < 0)
                    {
                        validation = "Mã xác thực không tồn tại, đã sử dụng hoặc đã bị vô hiệu hóa.";
                    }
                    else if (challenge.Timer > validationTime || challenge.Timer.AddMinutes(5) <= validationTime)
                    {
                        validation = "Mã xác thực đã hết hạn.";
                    }
                    else
                    {
                        var attempts = challenge.TimesLimitFail > 0
                            ? Math.Min(challenge.TimesLimitFail, 5)
                            : 5;
                        if (challenge.TimesFail >= attempts)
                        {
                            validation = "Nhập sai quá nhiều lần. Mã xác thực đã bị vô hiệu hóa.";
                        }
                        else
                        {
                            var expected = Encoding.UTF8.GetBytes("PWD:" + code);
                            var actual = Encoding.UTF8.GetBytes(challenge.ActiveCode ?? string.Empty);
                            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
                            {
                                await _context.VertifyPhones.Where(x => x.Id == challenge.Id && x.Status == 1
                                    && x.ActiveCode == challenge.ActiveCode && x.Timer == challenge.Timer
                                    && x.TimesFail == challenge.TimesFail)
                                    .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.TimesFail, x => x.TimesFail + 1)
                                        .SetProperty(x => x.Status, x => (short?)(x.TimesFail + 1 >= attempts ? 0 : 1))
                                        .SetProperty(x => x.UpdatedAt, (DateTime?)validationTime));
                                validation = "Mã xác thực không chính xác. Vui lòng thử lại.";
                            }
                        }
                    }
                    if (validation != null)
                    {
                        // Failed-attempt increments must be committed even though the response is a business error.
                        await transaction.CommitAsync();
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = validation;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var account = await _context.Accounts.AsNoTracking()
                        .Where(x => x.Id == challenge.ActiveId && x.Status == 1)
                        .Select(x => new { x.Id })
                        .FirstOrDefaultAsync();
                    if (account == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Tài khoản không tồn tại hoặc không hoạt động.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var consumedAt = DateTime.Now;
                    var consumed = await _context.VertifyPhones.Where(x => x.Id == challenge.Id && x.Status == 1
                        && x.ActiveCode == challenge.ActiveCode && x.Timer == challenge.Timer
                        && x.TimesFail == challenge.TimesFail
                        && x.Timer > consumedAt.AddMinutes(-5) && x.Timer <= consumedAt)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
                            .SetProperty(x => x.ActiveCode, (string)null)
                            .SetProperty(x => x.UpdatedAt, (DateTime?)consumedAt));
                    if (consumed != 1)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã xác thực đã được sử dụng hoặc thay đổi.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var passwordHash = BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.SaltRevision.Revision2Y);
                    await _context.Accounts.Where(x => x.Id == account.Id && x.Status == 1)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Password, passwordHash));
                    await _context.VertifyPhones.Where(x => x.ActiveId == account.Id && x.Status == 1 && x.ActiveCode.StartsWith("PWD:"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
            .SetProperty(x => x.ActiveCode, (string)null)
            .SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now));
                    await _context.AccountDetails.Where(x => x.AccountId == account.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now)
            .SetProperty(x => x.UpdatedBy, (int?)account.Id));
                    await transaction.CommitAsync();
                    challenge.Status = 0;
                    challenge.ActiveCode = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Đặt lại mật khẩu thành công.";
                    res.data = _mapper.Map<MRes_VertifyPhone>(challenge, opt => opt.Items["SecuritySummary"] = true);
                    var challengeDestination = challenge.PhoneNumber;
                    var atIndex = challengeDestination?.IndexOf('@') ?? -1;
                    res.data.PhoneNumber = string.IsNullOrEmpty(challengeDestination) ? null
                        : atIndex > 0 ? challengeDestination[0] + "***" + challengeDestination[atIndex..]
                        : challengeDestination.Length > 4 ? "***" + challengeDestination[^4..] : "***";
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(VertifyForgotPass), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_Account>> VertifyRegister(int vertifyId, string code)
        {
            var res = new ResponseData<MRes_Account>();
            try
            {
                if (vertifyId <= 0 || !(code?.Length == 6 && code.All(x => x >= '0' && x <= '9')))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Thông tin xác thực không hợp lệ.";
                    return res;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var challenge = await _context.VertifyPhones.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == vertifyId && x.ActiveCode.StartsWith("REG:"));
                    string validation = null;
                    var validationTime = DateTime.Now;
                    if (challenge == null || challenge.Status != 1 || challenge.TimesFail < 0)
                    {
                        validation = "Mã xác thực không tồn tại, đã sử dụng hoặc đã bị vô hiệu hóa.";
                    }
                    else if (challenge.Timer > validationTime || challenge.Timer.AddMinutes(5) <= validationTime)
                    {
                        validation = "Mã xác thực đã hết hạn.";
                    }
                    else
                    {
                        var attempts = challenge.TimesLimitFail > 0
                            ? Math.Min(challenge.TimesLimitFail, 5)
                            : 5;
                        if (challenge.TimesFail >= attempts)
                        {
                            validation = "Nhập sai quá nhiều lần. Mã xác thực đã bị vô hiệu hóa.";
                        }
                        else
                        {
                            var expected = Encoding.UTF8.GetBytes("REG:" + code);
                            var actual = Encoding.UTF8.GetBytes(challenge.ActiveCode ?? string.Empty);
                            if (!CryptographicOperations.FixedTimeEquals(expected, actual))
                            {
                                await _context.VertifyPhones.Where(x => x.Id == challenge.Id && x.Status == 1
                                    && x.ActiveCode == challenge.ActiveCode && x.Timer == challenge.Timer
                                    && x.TimesFail == challenge.TimesFail)
                                    .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.TimesFail, x => x.TimesFail + 1)
                                        .SetProperty(x => x.Status, x => (short?)(x.TimesFail + 1 >= attempts ? 0 : 1))
                                        .SetProperty(x => x.UpdatedAt, (DateTime?)validationTime));
                                validation = "Mã xác thực không chính xác. Vui lòng thử lại.";
                            }
                        }
                    }
                    if (validation != null)
                    {
                        await transaction.CommitAsync();
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = validation;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var account = await _context.Accounts.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == challenge.ActiveId && x.Status == 2);
                    if (account == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Tài khoản không tồn tại hoặc không còn chờ kích hoạt.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var consumedAt = DateTime.Now;
                    var consumed = await _context.VertifyPhones.Where(x => x.Id == challenge.Id && x.Status == 1
                        && x.ActiveCode == challenge.ActiveCode && x.Timer == challenge.Timer
                        && x.TimesFail == challenge.TimesFail
                        && x.Timer > consumedAt.AddMinutes(-5) && x.Timer <= consumedAt)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short?)0)
                            .SetProperty(x => x.ActiveCode, (string)null)
                            .SetProperty(x => x.UpdatedAt, (DateTime?)consumedAt));
                    if (consumed != 1)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã xác thực đã được sử dụng hoặc thay đổi.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    await _context.Accounts.Where(x => x.Id == account.Id && x.Status == 2)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Status, (short)1));
                    await _context.AccountDetails.Where(x => x.AccountId == account.Id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UpdatedAt, (DateTime?)DateTime.Now)
            .SetProperty(x => x.UpdatedBy, (int?)account.Id));
                    await transaction.CommitAsync();
                    account.Status = 1;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Xác thực và kích hoạt tài khoản thành công.";
                    res.data = _mapper.Map<MRes_Account>(account, opt => opt.Items["SecuritySummary"] = true);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Account security operation {Method} failed ({ExceptionType}).", nameof(VertifyRegister), ex.GetType().Name);
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        private static bool SecurityPasswordIsValid(string password) => !string.IsNullOrWhiteSpace(password) && password.Length <= 50 && Encoding.UTF8.GetByteCount(password) <= 72;
    }
}
