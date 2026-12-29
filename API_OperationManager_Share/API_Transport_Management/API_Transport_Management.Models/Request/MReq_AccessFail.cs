using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu AccessFail.</summary>
    public class MReq_AccessFail
    {
        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá {1} ký tự")]
        public string UserName { get; set; }

        [StringLength(50, ErrorMessage = "Tên thiết bị không được vượt quá {1} ký tự")]
        public string DeviceName { get; set; }

        [StringLength(10, ErrorMessage = "Loại thiết bị không được vượt quá {1} ký tự")]
        public string DeviceType { get; set; }

        [StringLength(15, ErrorMessage = "Tên trình duyệt không được vượt quá {1} ký tự")]
        public string BrowserName { get; set; }

        [StringLength(300, ErrorMessage = "Thông tin trình duyệt không được vượt quá {1} ký tự")]
        public string UserAgent { get; set; }

        [StringLength(40, ErrorMessage = "Địa chỉ IP công khai không được vượt quá {1} ký tự")]
        public string IpPublic { get; set; }

        public short SystemType { get; set; }

        public short TimeActive { get; set; }

        public DateTime Timer { get; set; }
    }

    /// <summary>Dữ liệu AccessFail.</summary>
    public class MReq_AccessFailPaging : PagingRequestBase
    {
        public string UserName { get; set; }

        public DateTime? ByDate { get; set; }

        public DateTime? FDate { get; set; }

        public DateTime? TDate { get; set; }
    }
}
