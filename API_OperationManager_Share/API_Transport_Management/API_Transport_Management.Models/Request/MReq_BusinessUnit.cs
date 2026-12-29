using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu tạo/cập nhật BusinessUnit; lịch sử thao tác được gán từ tài khoản đăng nhập.</summary>
    public class MReq_BusinessUnit : BaseModel.History
    {
        public MReq_BusinessUnit() => Status = 1;

        public int Id { get; set; }

        /// <summary>Supplier của đơn vị khi tạo hoặc cập nhật, do FE truyền qua query; phải lớn hơn 0.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "SupplierId: phải lớn hơn 0.")]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(150, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [StringLength(20, ErrorMessage = "Tên viết tắt không được vượt quá {1} ký tự")]
        public string ShortName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập loại")]
        public int Type { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ không được vượt quá {1} ký tự")]
        public string AddressText { get; set; }

        [Range(-90d, 90d, ErrorMessage = "Vĩ độ phải nằm trong khoảng từ {1} đến {2}")]
        public double? Latitude { get; set; }

        [Range(-180d, 180d, ErrorMessage = "Kinh độ phải nằm trong khoảng từ {1} đến {2}")]
        public double? Longitude { get; set; }

        public string Polygon { get; set; }
    }

    /// <summary>Bộ lọc BusinessUnit, thứ tự nhóm Sequence, Id, ngày và điều kiện khác.</summary>
    public class MReq_BusinessUnitPaging : PagingRequestBase
    {
        /// <summary>Supplier cần lấy danh sách đơn vị, do FE truyền qua query; phải lớn hơn 0.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "SupplierId: phải lớn hơn 0.")]
        public int SupplierId { get; set; }

        public string SequenceStatus { get; set; }

        public int? Id { get; set; }

        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }

        public int? Type { get; set; }

        public string SearchText { get; set; }
    }
}
