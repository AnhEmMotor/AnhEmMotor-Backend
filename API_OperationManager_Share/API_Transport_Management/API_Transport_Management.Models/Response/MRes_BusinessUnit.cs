using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin BusinessUnit theo schema hiện tại.</summary>
    public class MRes_BusinessUnit : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string Name { get; set; }
        public string NameSlug { get; set; }
        public string ShortName { get; set; }
        public int Type { get; set; }
        public string AddressText { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string Polygon { get; set; }
        public MRes_Supplier_Min SupplierObj { get; set; }
    }
}