namespace API_Transport_Management.Models.Request
{
    /// <summary>Lọc phiếu cân theo đơn vị điều chuyến và ngày cân nguồn; trả toàn bộ sau lọc.</summary>
    public class MReq_WeightTicket_FullParam
    {
        public string SequenceStatus { get; set; }

        public long? Id { get; set; }
        public int SupplierId { get; set; }
        public int? TripId { get; set; }
        public int? TransportVehicleTripId { get; set; }
        public int? TransportVehicleId { get; set; }

        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }

        public string BusinessUnitIds { get; set; }
        public byte? TicketType { get; set; }
        public string SearchText { get; set; }
    }
}
