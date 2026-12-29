using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin địa điểm điều vận và đơn vị quản lý trong Supplier hiện tại.</summary>
    public class MRes_TransportLocation : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        /// <summary>1: Nhà máy; 2: Điểm gom mủ; 3: Văn phòng.</summary>
        public int Type { get; set; }

        public string AddressText { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int RadiusMeters { get; set; }
        public string Remark { get; set; }
        public Res_CustomIdName BusinessUnitObj { get; set; }
    }
}
