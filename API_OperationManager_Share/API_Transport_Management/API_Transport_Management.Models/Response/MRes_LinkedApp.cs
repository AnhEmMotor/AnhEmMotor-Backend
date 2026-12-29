using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu LinkedApp.</summary>
    public class MRes_LinkedApp : BaseModel.History
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string NameSlug { get; set; }

        public string Code { get; set; }

        public string Token { get; set; }

        public string ApiUri { get; set; }

        public string WebhookUrl { get; set; }

        public string LogoUrl { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string SiteUrl { get; set; }

        public string PolicyLink { get; set; }

        public string Remark { get; set; }
    }
}
