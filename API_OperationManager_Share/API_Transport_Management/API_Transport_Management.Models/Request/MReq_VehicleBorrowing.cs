using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Tạo/sửa phiếu chờ duyệt; chỉ mượn xe, không thay tài xế mặc định hoặc đơn vị quản lý.</summary>
    public class MReq_VehicleBorrowing : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int TransportVehicleId { get; set; }
        public int BorrowerId { get; set; }
        public int LenderId { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime ExpectedAt { get; set; }
        public string Reason { get; set; }
    }

    /// <summary>Gia hạn phiếu đã duyệt; ExpectedAt mới phải lớn hơn hạn hiện tại.</summary>
    public class MReq_VehicleBorrowing_ExpectedAt
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateTime ExpectedAt { get; set; }
    }

    /// <summary>Lọc lịch sử phiếu theo đơn vị mượn hoặc cho mượn, không phân trang.</summary>
    public class MReq_VehicleBorrowing_FullParam
    {
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        /// <summary>Mảng JSON ID đơn vị; lọc cả hai phía, bỏ trống/[] trả rỗng.</summary>
        public string BusinessUnitIds { get; set; }
        public int? TransportVehicleId { get; set; }
        /// <summary>Lọc bên mượn; nếu truyền cả LenderId thì khớp một trong hai phía (OR).</summary>
        public int? BorrowerId { get; set; }
        /// <summary>Lọc bên cho mượn; nếu truyền cả BorrowerId thì khớp một trong hai phía (OR).</summary>
        public int? LenderId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public string SearchText { get; set; }
    }
}
