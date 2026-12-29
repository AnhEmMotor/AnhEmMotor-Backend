using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Danh mục hạng mục bảo dưỡng cùng trạng thái và audit tại DV.</summary>
    public class MRes_MaintenanceCategory : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string Name { get; set; }
        public string Remark { get; set; }
    }
}
