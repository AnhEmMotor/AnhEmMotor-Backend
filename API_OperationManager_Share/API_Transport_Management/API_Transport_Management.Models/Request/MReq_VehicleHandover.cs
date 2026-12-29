using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Phiếu bàn giao nhận từ query; FE chọn đơn vị/tài xế, BE quản lý trạng thái và audit.</summary>
    public class MReq_VehicleHandover : BaseModel.History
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
    }

    /// <summary>Lọc theo đơn vị giao hoặc nhận và ngày tạo; không phân trang, không nhận HandoverAt.</summary>
    public class MReq_VehicleHandover_FullParam
    {
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        /// <summary>Chuỗi JSON ID đơn vị; bỏ trống/[] trả rỗng, so với cả đơn vị giao và nhận.</summary>
        public string BusinessUnitIds { get; set; }
        public int? TransportVehicleId { get; set; }
        public int? HandoverDriverId { get; set; }
        public int? ReceivedDriverId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public string SearchText { get; set; }
    }
}
