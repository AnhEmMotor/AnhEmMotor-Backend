using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu LinkedAppConnect.</summary>
    public class MRes_LinkedAppConnect : BaseModel.History
    {
        public int Id { get; set; }

        public short TypeCreate { get; set; }

        public int LinkedAppId { get; set; }

        public string TokenAccount { get; set; }

        public string Code { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Remark { get; set; }

        public MRes_LinkedApp LinkedAppObj { get; set; }
    }
}
