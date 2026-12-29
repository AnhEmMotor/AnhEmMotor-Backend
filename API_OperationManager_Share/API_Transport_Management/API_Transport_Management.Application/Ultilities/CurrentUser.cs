using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace API_Transport_Management.Application.Ultilities
{
    public interface ICurrentUser
    {
        bool IsAuthenticated { get; }
        int AccountId { get; }
        int SupplierId { get; }
        string AccountType { get; }
        string UserName { get; }
        string Email { get; }
        string Phone { get; }
    }

    /// <summary>Đọc thông tin tài khoản và Supplier đang làm việc từ JWT đã xác thực.</summary>
    public class CurrentUser : ICurrentUser
    {
        public const string AccountIdClaimType = "AccountId";
        public const string SupplierIdClaimType = "SupplierId";
        public const string AccountTypeClaimType = "AccountType";

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClaimsPrincipal _principal;

        public CurrentUser(IHttpContextAccessor httpContextAccessor, ClaimsPrincipal principal = null)
        {
            _httpContextAccessor = httpContextAccessor;
            _principal = principal;
        }

        private ClaimsPrincipal User => _principal ?? _httpContextAccessor?.HttpContext?.User;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;
        public int AccountId => int.TryParse(User?.FindFirstValue(AccountIdClaimType), out var id) ? id : 0;
        public int SupplierId => int.TryParse(User?.FindFirstValue(SupplierIdClaimType), out var id) ? id : 0;
        public string AccountType => User?.FindFirstValue(AccountTypeClaimType) ?? string.Empty;
        public string UserName => User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        public string Email => User?.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        public string Phone => User?.FindFirstValue(ClaimTypes.MobilePhone) ?? string.Empty;
    }
}
