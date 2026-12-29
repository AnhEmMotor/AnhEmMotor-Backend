using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu LinkedAppConnect.</summary>
    public class MReq_LinkedAppConnect : BaseModel.History
    {
        public int Id { get; set; }

        public int LinkedAppId { get; set; }

        /// <summary>
        /// Token bên nhận liên kết
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập token tài khoản kết nối")]
        [StringLength(80, ErrorMessage = "Token tài khoản kết nối không được vượt quá {1} ký tự")]
        public string TokenAccount { get; set; }

        /// <summary>
        /// Mã nông hộ
        /// </summary>
        [StringLength(20, ErrorMessage = "Mã không được vượt quá {1} ký tự")]
        public string Code { get; set; }

        [StringLength(50, ErrorMessage = "Họ không được vượt quá {1} ký tự")]
        public string LastName { get; set; }

        [StringLength(10, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string FirstName { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string Phone { get; set; }

        [StringLength(50, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        public string Email { get; set; }

        [StringLength(50, ErrorMessage = "Ghi chú không được vượt quá {1} ký tự")]
        public string Remark { get; set; }
    }

    /// <summary>Dữ liệu LinkedAppConnect.</summary>
    public class MReq_LinkedAppConnect_WebHook
    {
        [StringLength(80, ErrorMessage = "Token tài khoản kết nối không được vượt quá {1} ký tự")]
        public string TokenAccount { get; set; }

        [StringLength(50, ErrorMessage = "Họ không được vượt quá {1} ký tự")]
        public string LastName { get; set; }

        [StringLength(10, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string FirstName { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string Phone { get; set; }

        [StringLength(50, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        public string Email { get; set; }
    }
}
