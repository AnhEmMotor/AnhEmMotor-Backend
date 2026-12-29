using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Phiếu cân nguồn và các lần cân chưa xóa; liên kết tài xế thực tế của phân công.</summary>
    public class MRes_WeightTicket : BaseModel.History
    {
        public long Id { get; set; }
        public int SupplierId { get; set; }
        public int TransportVehicleTripId { get; set; }
        public int ExternalId { get; set; }
        public string ExternalType { get; set; }

        public string TicketCode { get; set; }
        public DateTime WeighingDate { get; set; }
        public byte TicketType { get; set; }

        public decimal NetWeight { get; set; }
        public decimal DeductionKg { get; set; }

        public string Note { get; set; }
        public DateTime ReceivedAt { get; set; }
        public DateTime? ExternalUpdatedAt { get; set; }

        public MRes_TransportVehicle_Trip TripObj { get; set; }
        public Res_CustomIdName BusinessUnitObj { get; set; }
        public Res_CustomIdName TransportVehicleObj { get; set; }
        public Res_CustomIdName DriverObj { get; set; }
        public List<MRes_WeightTicketDetail> DetailObjs { get; set; } = new List<MRes_WeightTicketDetail>();
    }

    /// <summary>Chi tiết cân tại DV; ID dòng/phiếu là long, ExternalId là ID nguồn int.</summary>
    public class MRes_WeightTicketDetail : BaseModel.History
    {
        public long Id { get; set; }
        public long WeightTicketId { get; set; }
        public int ExternalId { get; set; }
        public int WeightPhase { get; set; }

        public decimal WeightReadingKg { get; set; }
        public int? TypeLatexId { get; set; }
        public Res_CustomIdName TypeLatexObj { get; set; }

        public decimal GoodsWeightKg { get; set; }
        public DateTime WeighingTime { get; set; }
    }
}
