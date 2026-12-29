using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu LogSessionAccount.</summary>
    public class MReq_LogSessionAccount
    {
        public int AccountId { get; set; }
    }

    /// <summary>Dữ liệu LogSessionAccount.</summary>
    public class MReq_LogSessionAccountPaging : PagingRequestBase
    {
        public int? AccountId { get; set; }

        public DateTime? FDate { get; set; }

        public DateTime? TDate { get; set; }

        public bool Desc { get; set; }

        public string Column { get; set; }
    }
}
