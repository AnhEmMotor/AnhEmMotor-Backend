namespace API_Transport_Management.Models.Request
{
    /// <summary>Lọc tài khoản và kiểm tra lịch tài xế; CUS theo Supplier JWT, ADM xem xuyên Supplier.</summary>
    public class MReq_Account_FullParamAndResponse
    {
        public string SequenceStatus { get; set; }
        /// <summary>Chuỗi JSON danh sách ID đơn vị trực thuộc, ví dụ [1,2,3]; bỏ trống hoặc [] trả danh sách rỗng.</summary>
        public string BusinessUnitIds { get; set; }
        /// <summary>Giữ tương thích query cũ; phạm vi Supplier được quyết định bởi JWT, không dùng field này để giới hạn.</summary>
        public int SupplierId { get; set; }
        /// <summary>Bắt đầu khoảng kiểm tra lịch; truyền đủ hai mốc hoặc bỏ trống cả hai.</summary>
        public DateTime? FromDate { get; set; }
        /// <summary>Kết thúc khoảng kiểm tra lịch; nếu truyền phải sau FromDate.</summary>
        public DateTime? ToDate { get; set; }
        public string AccountType { get; set; }
        /// <summary>True: tài xế; false: không phải tài xế; null: không lọc theo cờ này.</summary>
        public bool? IsDriver { get; set; }
    }
}
