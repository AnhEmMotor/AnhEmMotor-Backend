using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu SupplierConfig.</summary>
    public class MRes_SupplierConfig : BaseModel.History
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        public string MailDisplayName { get; set; }

        public string MailFrom { get; set; }

        public string MailPassword { get; set; }

        public string MailHost { get; set; }

        public int? MailPort { get; set; }

        public string MailTo { get; set; }
    }
}
