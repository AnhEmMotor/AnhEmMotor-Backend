namespace API_Transport_Management.Models.Request
{
    /// <summary>Phiếu chi phí và toàn bộ chứng từ; Code/TotalAmount do FE truyền, audit do BE ghi.</summary>
    public class MReq_TransportVehicleTripExpense
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int TransportVehicleTripId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Code { get; set; }
        public int TotalAmount { get; set; }
        public string Remark { get; set; }
        /// <summary>JSON mảng MReq_TripExpenseDocument; Update gửi toàn bộ danh sách, [] bỏ hết chứng từ.</summary>
        public string TripExpenseDocuments { get; set; }
    }

    /// <summary>Chứng từ đi cùng phiếu; Id=0 thêm mới, Id>0 cập nhật chứng từ hiện có của chính phiếu.</summary>
    public class MReq_TripExpenseDocument
    {
        public int Id { get; set; }
        public byte ExpenseType { get; set; }
        public int Amount { get; set; }
        public string VendorName { get; set; }
        public string ImageUrl { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>Lọc chi phí theo đơn vị chủ xe đã lưu trên phân công và ExpenseDate; không phân trang.</summary>
    public class MReq_TransportVehicleTripExpense_FullParam
    {
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        /// <summary>JSON mảng ID đơn vị chịu chi phí đã lưu trên phân công; [] trả rỗng, bỏ trống không lọc đơn vị.</summary>
        public string BusinessUnitIds { get; set; }
        public int? TripId { get; set; }
        public int? TransportVehicleTripId { get; set; }
        public int? TransportVehicleId { get; set; }
        public int? DriverId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public string SearchText { get; set; }
    }
}
