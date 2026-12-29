using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu Image.</summary>
    public class MRes_Image : BaseModel.History
    {
        public int Id { get; set; }

        public string RefId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string RelativeUrl { get; set; }

        public string SmallUrl { get; set; }

        public string MediumUrl { get; set; }
    }
}
