using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu VertifyPhone.</summary>
    public class MReq_VertifyPhone : BaseModel.History
    {
        public int Id { get; set; }

        public int ActiveId { get; set; }

        [StringLength(20, ErrorMessage = "Mã xác thực không được vượt quá {1} ký tự")]
        public string ActiveCode { get; set; }

        public int TimesLimitFail { get; set; }

        public int TimesFail { get; set; }

        [StringLength(50, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string PhoneNumber { get; set; }

        public int VertifyType { get; set; }

        public DateTime? Timer { get; set; }
    }
}
