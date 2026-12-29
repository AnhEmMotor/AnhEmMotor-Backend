using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu SupplierConfig.</summary>
    public class MReq_SupplierConfig : BaseModel.History
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        [StringLength(250, ErrorMessage = "Tên hiển thị email không được vượt quá {1} ký tự")]
        public string MailDisplayName { get; set; }

        [StringLength(100, ErrorMessage = "Địa chỉ email gửi không được vượt quá {1} ký tự")]
        public string MailFrom { get; set; }

        [StringLength(250, ErrorMessage = "Mật khẩu email không được vượt quá {1} ký tự")]
        public string MailPassword { get; set; }

        [StringLength(50, ErrorMessage = "Máy chủ email không được vượt quá {1} ký tự")]
        public string MailHost { get; set; }

        public int? MailPort { get; set; }

        [StringLength(100, ErrorMessage = "Địa chỉ email nhận không được vượt quá {1} ký tự")]
        public string MailTo { get; set; }
    }
}
