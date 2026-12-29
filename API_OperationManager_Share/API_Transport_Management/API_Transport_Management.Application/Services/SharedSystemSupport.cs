using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using Microsoft.EntityFrameworkCore;
using API_Transport_Management.Utilities.Constants;
using System.Net;

namespace API_Transport_Management.Application.Services
{
    /// <summary>Kiểm tra quyền truy cập dùng chung giữa các Service.</summary>
    internal static class SharedSystemSupport
    {
        /// <summary>
        /// Kiểm tra quyền thao tác thống nhất. Trả null khi được phép, ngược lại trả lỗi cho Service.
        /// SupplierId null dùng Supplier trong JWT; CUS chỉ được thao tác Supplier của mình, ADM được chọn Supplier khác.
        /// </summary>
        public static async Task<ErrorResponseBase> CheckAccess(
            MainDbContext context,
            ICurrentUser currentUser,
            int? supplierId = null,
            bool requireAdmin = false)
        {
            if (currentUser == null
                || !currentUser.IsAuthenticated
                || currentUser.AccountId <= 0
                || currentUser.SupplierId <= 0)
            {
                return new ErrorResponseBase
                {
                    StatusCode = (int)HttpStatusCode.Unauthorized,
                    Message = "Thông tin tài khoản trong token không hợp lệ"
                };
            }

            var selectedSupplierId = supplierId ?? currentUser.SupplierId;

            if (selectedSupplierId <= 0)
            {
                return new ErrorResponseBase
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "SupplierId: phải lớn hơn 0."
                };
            }

            if (currentUser.AccountType != EN_Account_Type.ADM
                && selectedSupplierId != currentUser.SupplierId)
            {
                return new ErrorResponseBase
                {
                    StatusCode = (int)HttpStatusCode.Forbidden,
                    Message = MessageErrorConstants.ACCESS_DENIED
                };
            }

            var accountType = await context.Accounts
                .AsNoTracking()
                .Where(x =>
                    x.Id == currentUser.AccountId
                    && x.Status == 1
                    && x.AccountType == currentUser.AccountType
                    && (x.AccountType == EN_Account_Type.ADM || x.AccountType == EN_Account_Type.CUS)
                    && (x.SupplierId == selectedSupplierId || x.AccountType == EN_Account_Type.ADM)
                    && context.Suppliers.Any(s =>
                        s.Id == x.SupplierId && s.Status == 1)
                    && context.Suppliers.Any(s =>
                        s.Id == selectedSupplierId && s.Status == 1))
                .Select(x => x.AccountType)
                .FirstOrDefaultAsync();

            if (accountType == null || (requireAdmin && accountType != EN_Account_Type.ADM))
            {
                return new ErrorResponseBase
                {
                    StatusCode = (int)HttpStatusCode.Forbidden,
                    Message = MessageErrorConstants.ACCESS_DENIED
                };
            }

            return null;
        }
    }
}
