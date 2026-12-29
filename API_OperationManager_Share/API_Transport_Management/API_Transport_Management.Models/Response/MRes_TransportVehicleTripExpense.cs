using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Phiếu chi phí kèm chứng từ và thông tin rút gọn của đơn vị, chuyến, phân công, xe, tài xế.</summary>
    public class MRes_TransportVehicleTripExpense : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Code { get; set; }
        public int TotalAmount { get; set; }
        public string Remark { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        /// <summary>Đơn vị chủ xe đã lưu khi phân công Trip, chịu chi phí; null khi chưa xác định lịch sử.</summary>
        public Res_CustomIdName BusinessUnitObj { get; set; }
        public MRes_TransportVehicle_Trip TripObj { get; set; }
        public MRes_Trip_Vehicle TransportVehicleTripObj { get; set; }
        /// <summary>ID, mã xe và biển số tại Name.</summary>
        public Res_CustomIdName TransportVehicleObj { get; set; }
        /// <summary>Tài xế thực tế của phân công xe.</summary>
        public Res_CustomIdName DriverObj { get; set; }
        public List<MRes_TripExpenseDocument> TripExpenseDocumentObjs { get; set; } = [];
    }

    /// <summary>Chi tiết chứng từ thuộc một phiếu chi phí.</summary>
    public class MRes_TripExpenseDocument
    {
        public int Id { get; set; }
        public int TransportVehicleTripExpenseId { get; set; }
        public byte ExpenseType { get; set; }
        public int Amount { get; set; }
        public string VendorName { get; set; }
        public string ImageUrl { get; set; }
        public string Remark { get; set; }
    }
}
