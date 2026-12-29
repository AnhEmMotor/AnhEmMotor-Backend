using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Tạo phân công mới; không thay thế lịch sử phân công.</summary>
    public class MReq_AccountBusinessUnit
    {
        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID tài khoản phải lớn hơn 0")]
        public int AccountId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID đơn vị phải lớn hơn 0")]
        public int BusinessUnitId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày bắt đầu hiệu lực")]
        public DateOnly? EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }

    /// <summary>Chỉ cập nhật ngày hiệu lực của dòng phân công theo Id.</summary>
    public class MReq_AccountBusinessUnitUpdate
    {
        [Range(1, int.MaxValue, ErrorMessage = "ID phải lớn hơn 0")]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày bắt đầu hiệu lực")]
        public DateOnly? EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }

    /// <summary>Thêm phân công cho một tài khoản; JsonData là danh sách MReq_AccountBusinessUnit_Object.</summary>
    public class MReq_AccountBusinessUnit_List
    {
        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID tài khoản phải lớn hơn 0")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập dữ liệu danh sách")]
        public string JsonData { get; set; }
    }

    /// <summary>Đơn vị và khoảng ngày của một phân công mới trong danh sách.</summary>
    public class MReq_AccountBusinessUnit_Object
    {
        [Range(1, int.MaxValue, ErrorMessage = "ID đơn vị phải lớn hơn 0")]
        public int BusinessUnitId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày bắt đầu hiệu lực")]
        public DateOnly? EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }
    }

    /// <summary>Lọc lịch sử phân công có khoảng hiệu lực giao với khoảng FromDate/ToDate.</summary>
    public class MReq_AccountBusinessUnitFullParam
    {
        public int? Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        public int? AccountId { get; set; }

        /// <summary>Chuỗi JSON danh sách ID đơn vị, ví dụ: [1,2,3]; bỏ trống hoặc [] trả danh sách rỗng.</summary>
        public string BusinessUnitIds { get; set; }

        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }
    }
}
