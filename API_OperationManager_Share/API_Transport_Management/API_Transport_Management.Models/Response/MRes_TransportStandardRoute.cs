using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Lộ trình kèm các lượt ghé điểm theo Sort tăng dần.</summary>
    public class MRes_TransportStandardRoute : BaseModel.History
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public float Distance { get; set; }

        public string Remark { get; set; }

        public List<MRes_TransportRouteLocation> TransportRouteLocationObjs { get; set; } = [];
    }

    /// <summary>Một lượt ghé địa điểm trong lộ trình, giữ đúng Sort từ FE.</summary>
    public class MRes_TransportRouteLocation
    {
        public int Id { get; set; }

        public int TransportStandardRouteId { get; set; }

        public int TransportLocationId { get; set; }

        public int Sort { get; set; }

        public MRes_TransportLocation TransportLocationObj { get; set; }
    }
}
