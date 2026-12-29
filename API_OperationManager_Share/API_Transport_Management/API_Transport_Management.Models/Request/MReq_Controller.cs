using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu quản lý danh mục và nhóm quyền.</summary>
    public class MReq_Controller
    {
        public int Id { get; set; }

        public int FunctionId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã controller")]
        [StringLength(50, ErrorMessage = "Mã controller không được vượt quá {1} ký tự")]
        public string Keycode { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(50, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [StringLength(150, ErrorMessage = "Mô tả không được vượt quá {1} ký tự")]
        public string Description { get; set; }

        public int? Status { get; set; }

        public int? Sort { get; set; }
    }
}
