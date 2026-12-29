using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu LinkedApp.</summary>
    public class MReq_LinkedApp : BaseModel.History
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(150, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã")]
        [StringLength(20, ErrorMessage = "Mã không được vượt quá {1} ký tự")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập token ứng dụng")]
        [StringLength(80, ErrorMessage = "Token ứng dụng không được vượt quá {1} ký tự")]
        public string Token { get; set; }

        [StringLength(50, ErrorMessage = "Địa chỉ API không được vượt quá {1} ký tự")]
        public string ApiUri { get; set; }

        [StringLength(50, ErrorMessage = "Địa chỉ webhook không được vượt quá {1} ký tự")]
        public string WebhookUrl { get; set; }

        [StringLength(150, ErrorMessage = "Đường dẫn logo không được vượt quá {1} ký tự")]
        public string LogoUrl { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string Phone { get; set; }

        [StringLength(50, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        public string Email { get; set; }

        [StringLength(150, ErrorMessage = "Địa chỉ không được vượt quá {1} ký tự")]
        public string Address { get; set; }

        /// <summary>
        /// Website
        /// </summary>
        [StringLength(100, ErrorMessage = "Địa chỉ website không được vượt quá {1} ký tự")]
        public string SiteUrl { get; set; }

        /// <summary>
        /// Link điều khoản liên kết
        /// </summary>
        [StringLength(150, ErrorMessage = "Đường dẫn điều khoản liên kết không được vượt quá {1} ký tự")]
        public string PolicyLink { get; set; }

        [StringLength(150, ErrorMessage = "Ghi chú không được vượt quá {1} ký tự")]
        public string Remark { get; set; }
    }
}
