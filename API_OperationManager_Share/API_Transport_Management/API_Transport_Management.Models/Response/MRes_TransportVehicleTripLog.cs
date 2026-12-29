namespace API_Transport_Management.Models.Response
{
    /// <summary>Vị trí GPS và trạng thái rút gọn của một phân công xe; các mốc thời gian dùng giờ Việt Nam.</summary>
    public class MRes_TransportVehicleTripLog
    {
        public long Id { get; set; }
        public int TransportVehicleTripId { get; set; }
        public int TripId { get; set; }
        public int TransportVehicleId { get; set; }
        public int DriverId { get; set; }
        public DateTime RecordedAt { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public short TripStatus { get; set; }
    }
}
