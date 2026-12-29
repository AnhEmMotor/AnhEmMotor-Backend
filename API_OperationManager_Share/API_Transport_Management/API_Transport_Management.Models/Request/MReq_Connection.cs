using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu Connection.</summary>
    public class MReq_Connection
    {
        [StringLength(30, ErrorMessage = "ID không được vượt quá {1} ký tự")]
        public string Id { get; set; }

        public int AccountId { get; set; }
    }

    /// <summary>Dữ liệu Connection.</summary>
    public class MReq_ConnectionPaging : PagingRequestBase
    {
        public int? AccountId { get; set; }
    }
}
