using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Yêu cầu điều vận, đơn vị tạo, địa điểm và khối lượng dự kiến.</summary>
    public class MRes_TransportRequest : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Type { get; set; }
        public string Remark { get; set; }
        public Res_CustomIdName BusinessUnitObj { get; set; }
        public List<MRes_TransportLocation> TransportLocationObjs { get; set; } = [];
        /// <summary>Khối lượng mủ nước dự tính (kg); không phải sản lượng thực cân.</summary>
        public decimal? WeightWater { get; set; }
        /// <summary>Khối lượng mủ tạp dự tính (kg); null khi chưa khai báo/không áp dụng.</summary>
        public decimal? WeightImpurity { get; set; }
    }
}
