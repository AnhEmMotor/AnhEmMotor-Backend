using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu quản lý danh mục và nhóm quyền.</summary>
    public class MReq_Action
    {
        public int Id { get; set; }

        public int ControllerId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã thao tác")]
        [StringLength(20, ErrorMessage = "Mã thao tác không được vượt quá {1} ký tự")]
        public string Keycode { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(50, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [StringLength(150, ErrorMessage = "Mô tả không được vượt quá {1} ký tự")]
        public string Description { get; set; }

        public short? Status { get; set; }

        public short? Sort { get; set; }
    }
}
