using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Phiếu và lịch sử bàn giao; đơn vị giao/nhận giữ theo phiếu sau khi xe chuyển đơn vị.</summary>
    public class MRes_VehicleHandover : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int TransportVehicleId { get; set; }
        public int HandoverUnitId { get; set; }
        public int ReceivedUnitId { get; set; }
        public int HandoverDriverId { get; set; }
        public int ReceivedDriverId { get; set; }
        public string Reason { get; set; }
        public string Remark { get; set; }
        public string ImageUrl { get; set; }
        public Res_CustomIdName TransportVehicleObj { get; set; }
        public Res_CustomIdName HandoverUnitObj { get; set; }
        public Res_CustomIdName ReceivedUnitObj { get; set; }
        public Res_CustomIdName HandoverDriverObj { get; set; }
        public Res_CustomIdName ReceivedDriverObj { get; set; }
    }
}
