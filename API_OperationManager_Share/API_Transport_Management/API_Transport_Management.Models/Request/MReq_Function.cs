using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Yêu cầu quản lý phân hệ.</summary>
    public class MReq_Function
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã chức năng")]
        [StringLength(20, ErrorMessage = "Mã chức năng không được vượt quá {1} ký tự")]
        public string Keycode { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(50, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [StringLength(150, ErrorMessage = "Mô tả không được vượt quá {1} ký tự")]
        public string Description { get; set; }

        public int? Status { get; set; } = 1;

        public int? Sort { get; set; }
    }
}
