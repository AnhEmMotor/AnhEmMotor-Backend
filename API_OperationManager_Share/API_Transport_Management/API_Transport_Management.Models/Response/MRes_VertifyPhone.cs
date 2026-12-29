using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu VertifyPhone.</summary>
    public class MRes_VertifyPhone : BaseModel.History
    {
        public int Id { get; set; }

        public int ActiveId { get; set; }

        public string ActiveCode { get; set; }

        public int TimesLimitFail { get; set; }

        public int TimesFail { get; set; }

        public string PhoneNumber { get; set; }

        public int VertifyType { get; set; }
    }
}
