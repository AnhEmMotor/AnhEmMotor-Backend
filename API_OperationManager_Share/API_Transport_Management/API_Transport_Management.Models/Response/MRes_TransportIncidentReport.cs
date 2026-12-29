using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Báo cáo và kết quả xử lý sự cố, kèm ID xe/tài xế/Trip để FE hiển thị đúng phân công.</summary>
    public class MRes_TransportIncidentReport : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public int TripId { get; set; }
        public short TripStatus { get; set; }
        public int TransportVehicleTripId { get; set; }
        public int TransportVehicleId { get; set; }
        public int DriverId { get; set; }
        public DateTime OccurredAt { get; set; }
        /// <summary>Vĩ độ vị trí sự cố.</summary>
        public double? Latitude { get; set; }
        /// <summary>Kinh độ vị trí sự cố.</summary>
        public double? Longitude { get; set; }
        public string Code { get; set; }
        public string ImageUrl { get; set; }
        public string Remark { get; set; }
        public string ResolutionRemark { get; set; }
    }
}
