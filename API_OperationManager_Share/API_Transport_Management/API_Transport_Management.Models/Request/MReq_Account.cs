using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Thông tin tài khoản và hồ sơ theo schema tích hợp.</summary>
    public class MReq_Account : BaseModel.History
    {
        public MReq_Account() { Status = 1; }
        /// <summary>Chuỗi JSON ghi đè đơn vị trực thuộc/quản lý; bỏ trống giữ nguyên, [] hoặc JSON null gỡ hết.</summary>
        public string AccountBusinessUnitObjs { get; set; }
        public int Id { get; set; }

        public int SupplierId { get; set; }

        public int? ExternalId { get; set; }

        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá {1} ký tự")]
        public string UserName { get; set; }

        [StringLength(100, ErrorMessage = "Mật khẩu không được vượt quá {1} ký tự")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(10, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ")]
        [StringLength(50, ErrorMessage = "Họ không được vượt quá {1} ký tự")]
        public string LastName { get; set; }

        [StringLength(50, ErrorMessage = "Loại tài khoản không được vượt quá {1} ký tự")]
        public string AccountType { get; set; }

        /// <summary>Có phải tài xế hay không; không truyền khi tạo tài khoản mặc định là false.</summary>
        public bool IsDriver { get; set; } = false;

        public int? AddressId { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ không được vượt quá {1} ký tự")]
        public string AddressText { get; set; }

        [StringLength(100, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(50, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string Phone { get; set; }

        [StringLength(50, ErrorMessage = "Mã QR không được vượt quá {1} ký tự")]
        public string QrCode { get; set; }

        public DateOnly? Birthday { get; set; }

        public short? Gender { get; set; }

        [StringLength(50, ErrorMessage = "Số giấy tờ tùy thân không được vượt quá {1} ký tự")]
        public string IdCard { get; set; }

        [StringLength(20, ErrorMessage = "Mã số thuế không được vượt quá {1} ký tự")]
        public string TaxNumber { get; set; }

        public int? ImageId { get; set; }

        [StringLength(50, ErrorMessage = "Chức vụ không được vượt quá {1} ký tự")]
        public string Position { get; set; }

        public int? FolkId { get; set; }

        [StringLength(150, ErrorMessage = "Ghi chú không được vượt quá {1} ký tự")]
        public string Remark { get; set; }
    }

    /// <summary>Tạo tài khoản kèm nhóm quyền; ID do DB sinh.</summary>
    public class MReq_AccountCreate : MReq_Account
    {
        public string JsonGroupPermitId { get; set; }
    }

    /// <summary>Cập nhật hồ sơ tài khoản và thành viên nhóm quyền.</summary>
    public class MReq_AccountUpdate : MReq_Account
    {
        public string JsonGroupPermitId { get; set; }
    }

    /// <summary>Một tài khoản trong danh sách tạo hàng loạt.</summary>
    public class MReq_AccountCreate_List
    {
        /// <summary>Đơn vị trực thuộc và các đơn vị quản lý của tài khoản trong batch.</summary>
        public List<MReq_Account_BusinessUnit_Object> AccountBusinessUnitObjs { get; set; } = [];

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá {1} ký tự")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, ErrorMessage = "Mật khẩu không được vượt quá {1} ký tự")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(10, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ")]
        [StringLength(50, ErrorMessage = "Họ không được vượt quá {1} ký tự")]
        public string LastName { get; set; }

        /// <summary>Có phải tài xế hay không; không truyền mặc định là false.</summary>
        public bool IsDriver { get; set; } = false;

        [StringLength(100, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(50, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string Phone { get; set; }

        public DateTime? Birthday { get; set; }

        public short? Gender { get; set; }

        [StringLength(50, ErrorMessage = "Chức vụ không được vượt quá {1} ký tự")]
        public string Position { get; set; }

        [StringLength(150, ErrorMessage = "Ghi chú không được vượt quá {1} ký tự")]
        public string Remark { get; set; }
    }

    /// <summary>Đăng nhập bằng username, email hoặc điện thoại.</summary>
    public class MReq_AccountLogin
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(100, ErrorMessage = "Tên đăng nhập không được vượt quá {1} ký tự")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, ErrorMessage = "Mật khẩu không được vượt quá {1} ký tự")]
        public string Password { get; set; }

        public int IntervalTime { get; set; } = 30;
        [StringLength(50, ErrorMessage = "Tên thiết bị không được vượt quá {1} ký tự")]
        public string DeviceName { get; set; }

        [StringLength(50, ErrorMessage = "Loại thiết bị không được vượt quá {1} ký tự")]
        public string DeviceType { get; set; }

        [StringLength(50, ErrorMessage = "Tên trình duyệt không được vượt quá {1} ký tự")]
        public string BrowserName { get; set; }

        [StringLength(300, ErrorMessage = "Thông tin trình duyệt không được vượt quá {1} ký tự")]
        public string UserAgent { get; set; }

        [StringLength(40, ErrorMessage = "Địa chỉ IP công khai không được vượt quá {1} ký tự")]
        public string IpPublic { get; set; }
    }

    /// <summary>Contract đăng nhập Transport được giữ tương thích.</summary>
    public class MReq_Account_Login : MReq_AccountLogin { }

    /// <summary>Bộ lọc và phân trang tài khoản tại database.</summary>
    public class MReq_AccountPaging : PagingRequestBase
    {
        public int? SupplierId { get; set; }

        public string SequenceStatus { get; set; }

        public string AccountType { get; set; }

        public string SearchText { get; set; }

        public bool Desc { get; set; } = true;
        public string Column { get; set; } = "Id";
        /// <summary>Chuỗi JSON ID đơn vị, ví dụ [1,2,3]. GetListByPaging bỏ trống/[] trả rỗng; GetListByFullParam bỏ trống/JSON null/[] thì không lọc BU.</summary>
        public string BusinessUnitIds { get; set; }
    }

    /// <summary>GetListByFullParam trả toàn bộ Account sau lọc, BU tùy chọn. Page/Record giữ tương thích DTO nhưng không dùng tại đầu FullParam này.</summary>
    public class MReq_Account_FullParam : MReq_AccountPaging { }

    /// <summary>Ghi đè đơn vị trực thuộc/quản lý, giữ ID liên kết còn chọn; không xét kỳ hiệu lực.</summary>
    public class MReq_Account_AssignBusinessUnits
    {
        /// <summary>Chuỗi JSON danh sách MReq_Account_BusinessUnit_Object; bỏ trống giữ nguyên, [] hoặc JSON null gỡ hết.</summary>
        public string AccountBusinessUnitObjs { get; set; }

        public int AccountId { get; set; }

        public DateOnly? EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }

    /// <summary>Đơn vị trực thuộc kèm các BusinessUnit được quản lý trong đúng phân công đó.</summary>
    public class MReq_Account_BusinessUnit_Object
    {
        /// <summary>Danh sách quản lý cuối cùng của phân công; thiếu, null hoặc [] gỡ hết quản lý.</summary>
        public List<int> ManagementBusinessUnitIds { get; set; } = [];
        public int BusinessUnitId { get; set; }
    }
}
