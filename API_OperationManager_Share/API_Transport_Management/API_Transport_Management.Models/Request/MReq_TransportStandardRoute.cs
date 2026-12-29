using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Lộ trình và danh sách lượt ghé điểm; thông tin lịch sử lấy từ JWT.</summary>
    public class MReq_TransportStandardRoute : BaseModel.History
    {
        public MReq_TransportStandardRoute() => Status = 1;

        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        [StringLength(20, ErrorMessage = "Mã không được vượt quá {1} ký tự")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(150, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        /// <summary>Tổng quãng đường do FE truyền, đơn vị km, không âm.</summary>
        [Range(0d, float.MaxValue, ErrorMessage = "Quãng đường phải lớn hơn hoặc bằng 0 km và không vượt quá giới hạn cho phép")]
        public float Distance { get; set; }

        [StringLength(150, ErrorMessage = "Ghi chú không được vượt quá {1} ký tự")]
        public string Remark { get; set; }

        /// <summary>JSON chứa ít nhất hai lượt ghé: TransportLocationId và Sort dương, không trùng Sort.</summary>
        [Required(ErrorMessage = "Vui lòng nhập dữ liệu danh sách")]
        public string JsonData { get; set; }
    }

    /// <summary>Một lượt ghé điểm trên lộ trình; một địa điểm có thể có nhiều lượt ghé.</summary>
    public class MReq_TransportStandardRoute_Object
    {
        public int TransportLocationId { get; set; }

        public int Sort { get; set; }
    }

    /// <summary>Bộ lọc lộ trình theo Supplier, ngày tạo và các điều kiện khác; không phân trang.</summary>
    public class MReq_TransportStandardRoute_FullParam
    {
        public string SequenceStatus { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "ID phải lớn hơn hoặc bằng 0")]
        public int? Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID công ty phải lớn hơn 0")]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "ID điểm phải lớn hơn 0")]
        public int? TransportLocationId { get; set; }

        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }

        [StringLength(20, ErrorMessage = "Mã không được vượt quá {1} ký tự")]
        public string Code { get; set; }

        public string SearchText { get; set; }
    }
}
