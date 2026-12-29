using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu AccessLog.</summary>
    public class MReq_AccessLog
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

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

        [StringLength(50, ErrorMessage = "Địa chỉ vị trí không được vượt quá {1} ký tự")]
        public string LocationAddress { get; set; }

        public short SystemType { get; set; }

        public short Status { get; set; }

        public DateTime Timer { get; set; }
    }

    /// <summary>Dữ liệu AccessLog.</summary>
    public class MReq_AccessLogPaging : PagingRequestBase
    {
        public string SequenceStatus { get; set; }

        public int AccountId { get; set; }
    }
}
