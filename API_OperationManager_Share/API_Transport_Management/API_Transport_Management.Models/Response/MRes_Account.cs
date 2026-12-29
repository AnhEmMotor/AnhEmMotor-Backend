using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin tài khoản, hồ sơ và đơn vị; không trả mật khẩu.</summary>
    public class MRes_Account
    {
        public int Id { get; set; }
        public int? ExternalId { get; set; }
        public int SupplierId { get; set; }
        public MRes_Supplier_Min Supplier { get; set; }
        public MRes_Supplier_Min supplierObj { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AccountType { get; set; }
        /// <summary>Tài khoản có phải tài xế hay không.</summary>
        public bool IsDriver { get; set; }
        public int? AddressId { get; set; }
        public string AddressText { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public short Status { get; set; }
        public string AccessToken { get; set; }
        public string Avatar { get; set; }
        public MRes_AccountDetail AccountDetailObj { get; set; }
        public List<MRes_GroupPermit> GroupPermitObjs { get; set; } = [];
        public List<MRes_AccountBusinessUnit> AccountBusinessUnitObjs { get; set; } = [];
    }

    /// <summary>Quyền thao tác và phạm vi đơn vị của tài khoản.</summary>
    public class MRes_AccountWithPermission : MRes_Account
    {
        public List<int> businessUnitIds { get; set; } = [];
        public List<string> permissionCodes { get; set; } = [];
        public List<string> groupPermitCodes { get; set; } = [];
        public List<Res_CustomIdName> sessionObjs { get; set; } = [];
    }

    /// <summary>Quyền và đơn vị đang chọn; SessionId là BusinessUnitId.</summary>
    public class MRes_AccountWithPermissionBySession : MRes_AccountWithPermission
    {
        public Res_CustomIdName sessionObj { get; set; }
    }

    /// <summary>Thông tin rút gọn của tài khoản.</summary>
    public class MRes_Account_Min
    {
        public int Id { get; set; }
        /// <summary>Tài khoản có phải tài xế hay không.</summary>
        public bool IsDriver { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
    }

    /// <summary>Tài khoản đang có kết nối trực tuyến.</summary>
    public class MRes_Account_ByOnlineConnection : MRes_Account
    {
    }
}
