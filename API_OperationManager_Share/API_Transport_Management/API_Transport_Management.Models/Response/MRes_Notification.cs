using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu Notification.</summary>
    public class MRes_Notification : BaseModel.History
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ActionUrl { get; set; }
    }
}
