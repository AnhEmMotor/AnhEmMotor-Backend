using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;
using API_Transport_Management.Application.ServiceExternal;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Supplier
    {
        Task<ResponseData<MRes_Supplier_SyncConfig>> GetSyncConfig(int supplierId);
        Task<ResponseData<MRes_Supplier_SyncConfig>> UpdateSyncConfig(MReq_Supplier_SyncConfig request);
        Task<ResponseData<string>> SwitchSupplier(int supplierId, int accountId);
        Task<ResponseData<MRes_Supplier>> Create(MReq_Supplier request, int accountId, int supplierId, string accountType);
        Task<ResponseData<MRes_Supplier>> Update(MReq_Supplier request, int accountId, int supplierId, string accountType);
        Task<ResponseData<MRes_Supplier>> UpdateStatus(int id, short status, int updatedBy, int accountId, int supplierId, string accountType);
        Task<ResponseData<MRes_Supplier>> GetById(int id, int accountId, int supplierId, string accountType);
        Task<ResponseData<List<MRes_Supplier>>> GetListByPaging(MReq_SupplierPaging request, int accountId, int supplierId, string accountType);
    }

    public class S_Supplier : BaseService<S_Supplier>, IS_Supplier
    {
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;
        private readonly IJwtHelper _jwtHelper;
        private readonly IDataProtector _syncProtector;

        public S_Supplier(MainDbContext context, IMapper mapper, ILogger<S_Supplier> logger, IJwtHelper jwtHelper, ICurrentUser currentUser,
            IDataProtectionProvider protectionProvider) : base(context, logger)
        {
            _mapper = mapper;
            _currentUser = currentUser;
            _jwtHelper = jwtHelper;
            _syncProtector = protectionProvider.CreateProtector(SE_Integration.CredentialPurpose);
        }

        private IQueryable<Supplier> Scope() => _context.Suppliers
            .Where(x => _currentUser.AccountType == EN_Account_Type.ADM || x.Id == _currentUser.SupplierId);

        /// <summary>Cho tài khoản ADM xem cấu hình đồng bộ của Supplier; không trả mật khẩu hoặc token.</summary>
        public async Task<ResponseData<MRes_Supplier_SyncConfig>> GetSyncConfig(int supplierId)
        {
            var res = new ResponseData<MRes_Supplier_SyncConfig>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                    return accessError;
                res.data = await Scope().AsNoTracking().Where(x => x.Id == supplierId && x.Status == 1)
                    .ProjectTo<MRes_Supplier_SyncConfig>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                if (res.data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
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

        /// <summary>Cập nhật cấu hình đồng bộ và mã hóa mật khẩu bằng Data Protection; mật khẩu trống hoặc URL/tài khoản không truyền thì giữ giá trị cũ.</summary>
        public async Task<ResponseData<MRes_Supplier_SyncConfig>> UpdateSyncConfig(MReq_Supplier_SyncConfig request)
        {
            var res = new ResponseData<MRes_Supplier_SyncConfig>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
                if (accessError != null)
                    return accessError;
                var data = await Scope().FirstOrDefaultAsync(x => x.Id == request.SupplierId && x.Status == 1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                var url = request.SyncBaseUrl == null ? data.SyncBaseUrl : request.SyncBaseUrl.Trim().TrimEnd('/');
                var username = request.SyncUsername == null ? data.SyncUsername : request.SyncUsername.Trim();
                if ((!string.IsNullOrEmpty(url) && (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
                        || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
                        || !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment)))
                    || (request.SyncEnabled && (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(username)
                        || (string.IsNullOrEmpty(request.SyncPassword) && string.IsNullOrEmpty(data.SyncPassword)))))
                {
                    res.error.code = 400;
                    res.error.message = "Cần URL gốc HTTP(S), tài khoản và mật khẩu để bật đồng bộ; URL không chứa query/thông tin đăng nhập.";
                    return res;
                }
                data.SyncBaseUrl = url;
                data.SyncUsername = username;
                data.SyncEnabled = request.SyncEnabled;
                if (!string.IsNullOrEmpty(request.SyncPassword))
                    data.SyncPassword = _syncProtector.Protect(request.SyncPassword);
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = new MRes_Supplier_SyncConfig
                {
                    SupplierId = data.Id,
                    SyncBaseUrl = data.SyncBaseUrl,
                    SyncUsername = data.SyncUsername,
                    SyncEnabled = data.SyncEnabled,
                    HasPassword = !string.IsNullOrEmpty(data.SyncPassword)
                };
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

        /// <summary>Cấp token làm việc tại Supplier được chọn cho ADM.</summary>
        public async Task<ResponseData<string>> SwitchSupplier(int supplierId, int accountId)
        {
            var res = new ResponseData<string>();
            try
            {
                var account = await _context.Accounts.AsNoTracking()
                    .Where(x => x.Id == accountId && x.Status == 1 && x.AccountType == EN_Account_Type.ADM
                        && _context.Suppliers.Any(s => s.Id == x.SupplierId && s.Status == 1))
                    .Select(x => new { x.Id, x.UserName, x.Email, x.Phone, x.AccountType })
                    .FirstOrDefaultAsync();
                if (account == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.Forbidden);
                    res.error.message = "Tài khoản không có quyền truy cập";
                    return res;
                }

                var accountType = account.AccountType?.Trim().ToUpperInvariant();
                var supplier = await Scope().AsNoTracking()
                    .Where(x => x.Id == supplierId && x.Status == 1)
                    .ProjectTo<MRes_Supplier_Min>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (supplier == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.NotFound);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var claims = new[]
                {
                    new Claim(CurrentUser.AccountIdClaimType, account.Id.ToString()),
                    new Claim(ClaimTypes.Email, account.Email ?? ""),
                    new Claim(ClaimTypes.MobilePhone, account.Phone ?? ""),
                    new Claim(ClaimTypes.NameIdentifier, account.UserName),
                    new Claim(CurrentUser.SupplierIdClaimType, supplier.Id.ToString()),
                    new Claim(CurrentUser.AccountTypeClaimType, accountType)
                };
                res.result = 1;
                res.error.code = (int)HttpStatusCode.OK;
                res.error.message = "Chuyển Supplier thành công";
                res.data = _jwtHelper.BuildToken(claims, 30);
                res.data2nd = supplier;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Supplier), nameof(SwitchSupplier));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Tạo mới Supplier.</summary>
        public async Task<ResponseData<MRes_Supplier>> Create(MReq_Supplier request, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<MRes_Supplier>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                request.AddressId = request.AddressId > 0 ? request.AddressId : null;
                if (request.AddressId.HasValue && !await _context.Addresses.AsNoTracking()
                    .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Địa chỉ không tồn tại";
                    return res;
                }

                request.Name = request.Name?.Trim();
                request.RefCode = string.IsNullOrWhiteSpace(request.RefCode) ? null : request.RefCode.Trim().ToUpper();
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var duplicate = await Scope().AsNoTracking()
                        .AnyAsync(x => x.Status != -1 && (x.Name == request.Name || request.RefCode != null && x.RefCode == request.RefCode));
                    if (duplicate)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = "Tên hoặc mã tham chiếu Supplier đã tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var maxId = await Scope().AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var data = _mapper.Map<Supplier>(request);
                    data.Id = checked(maxId + 1);
                    data.CreatedAt = DateTime.Now;
                    data.CreatedBy = _currentUser.AccountId;
                    _context.Suppliers.Add(data);
                    var save = await _context.SaveChangesAsync();
                    if (save == 0)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_CREATE;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = (int)HttpStatusCode.Created;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                    res.data = _mapper.Map<MRes_Supplier>(data);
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
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Supplier), nameof(Create));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Cập nhật Supplier.</summary>
        public async Task<ResponseData<MRes_Supplier>> Update(MReq_Supplier request, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<MRes_Supplier>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                request.AddressId = request.AddressId > 0 ? request.AddressId : null;
                if (request.AddressId.HasValue && !await _context.Addresses.AsNoTracking()
                    .AnyAsync(x => x.Id == request.AddressId && x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Địa chỉ không tồn tại";
                    return res;
                }

                request.Name = request.Name?.Trim();
                request.RefCode = string.IsNullOrWhiteSpace(request.RefCode) ? null : request.RefCode.Trim().ToUpper();
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var data = await Scope().FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1 );
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var duplicate = await Scope().AsNoTracking()
                    .AnyAsync(x => x.Status != -1 && x.Id != request.Id && (x.Name == request.Name || request.RefCode != null && x.RefCode == request.RefCode));
                if (duplicate)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Tên hoặc mã tham chiếu Supplier đã tồn tại";
                    return res;
                }

                _mapper.Map(request, data);
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                var save = await _context.SaveChangesAsync();
                if (save == 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE;
                    return res;
                }

                res.result = 1;
                res.error.code = (int)HttpStatusCode.OK;
                res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                res.data = _mapper.Map<MRes_Supplier>(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Supplier), nameof(Update));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Đổi trạng thái hoặc xóa mềm Supplier.</summary>
        public async Task<ResponseData<MRes_Supplier>> UpdateStatus(int id, short status, int updatedBy, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<MRes_Supplier>();
            try
            {
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var data = await Scope().FirstOrDefaultAsync(x => x.Id == id && (x.Status != -1 || x.Status == 0));
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                if ((status == -1 || status == 0) && await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.SupplierId == id))
                {
                    res.result = 0;
                    res.error.code = (int)HttpStatusCode.BadRequest;
                    res.error.message = "Không thể xóa Supplier vì vẫn còn tài khoản liên kết.";
                    return res;
                }

                if (data.Status != status)
                {
                    data.Status = status;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    var save = await _context.SaveChangesAsync();
                    if (save == 0)
                    {
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE;
                        return res;
                    }
                }

                res.result = 1;
                res.error.code = (int)HttpStatusCode.OK;
                res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
                res.data = _mapper.Map<MRes_Supplier>(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Supplier), nameof(UpdateStatus));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Lấy chi tiết Supplier trong phạm vi Supplier được phép.</summary>
        public async Task<ResponseData<MRes_Supplier>> GetById(int id, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<MRes_Supplier>();
            try
            {
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: false);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var query = Scope().AsNoTracking();
                var data = await query.Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_Supplier>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Supplier), nameof(GetById));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Lọc và phân trang Supplier tại database.</summary>
        public async Task<ResponseData<List<MRes_Supplier>>> GetListByPaging(MReq_SupplierPaging request, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<List<MRes_Supplier>>();
            try
            {
                if (request == null || (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: false);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var query = Scope().AsNoTracking();
                if (request.Id.HasValue)
                {
                    query = query.Where(x => x.Id == request.Id.Value);
                }

                if (request.FromDate.HasValue)
                {
                    var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.CreatedAt >= from);
                }

                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var until = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.CreatedAt < until);
                }

                query = query.Where(x => x.Status != -1);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = new List<short>();
                    foreach (var value in request.SequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (!short.TryParse(value, out var status))
                        {
                            res.data = [];
                            res.data2nd = 0;
                            res.result = 1;
                            return res;
                        }

                        statuses.Add(status);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var text = request.SearchText.Trim();
                    query = query.Where(x => x.Name.Contains(text) || x.RefCode != null && x.RefCode.StartsWith(text));
                }

                request.Page = request.Page > 0 ? request.Page : 1;
                request.Record = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = (long)(request.Page - 1) * request.Record;
                int count = await query.CountAsync();
                List<MRes_Supplier> data = new List<MRes_Supplier>();
                if (count > 0 && offset < count)
                {
                    data = await query.OrderByDescending(x => x.Id)
                        .Skip((int)offset)
                        .Take(request.Record)
                        .ProjectTo<MRes_Supplier>(_mapper.ConfigurationProvider)
                        .ToListAsync();
                }

                res.data = data;
                res.data2nd = count;
                res.result = 1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_Supplier), nameof(GetListByPaging));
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
