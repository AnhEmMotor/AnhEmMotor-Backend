using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu quản lý danh mục và nhóm quyền.</summary>
    public class MReq_GroupPermit : BaseModel.History
    {
        public MReq_GroupPermit() { Status = 1; }
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        [StringLength(10, ErrorMessage = "Mã không được vượt quá {1} ký tự")]
        public string Code { get; set; }

        public byte Type { get; set; }

        [StringLength(100, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(50, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [StringLength(250, ErrorMessage = "Mô tả không được vượt quá {1} ký tự")]
        public string Description { get; set; }

        public short IsDefault { get; set; } = 0;
    }

    /// <summary>Dữ liệu quản lý danh mục và nhóm quyền.</summary>
    public class MReq_GroupPermitPaging : PagingRequestBase
    {
        public string SequenceStatus { get; set; }

        public int? SupplierId { get; set; }

        public byte? Type { get; set; }

        public string SearchText { get; set; }
    }
}
