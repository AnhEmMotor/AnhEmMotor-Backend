using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Phiếu mượn/trả và đơn vị lưu trên phiếu; giữ lịch sử sau khi trả hoặc hủy.</summary>
    public class MRes_VehicleBorrowing : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int TransportVehicleId { get; set; }
        public int BorrowerId { get; set; }
        public int LenderId { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime ExpectedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public string Reason { get; set; }
        public Res_CustomIdName TransportVehicleObj { get; set; }
        public Res_CustomIdName BorrowerObj { get; set; }
        public Res_CustomIdName LenderObj { get; set; }
    }
}
