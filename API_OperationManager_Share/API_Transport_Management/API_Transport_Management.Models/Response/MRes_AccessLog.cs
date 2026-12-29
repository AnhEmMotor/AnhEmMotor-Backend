using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu AccessLog.</summary>
    public class MRes_AccessLog
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        [StringLength(50)]
        public string DeviceName { get; set; }

        [StringLength(10)]
        public string DeviceType { get; set; }

        [StringLength(15)]
        public string BrowserName { get; set; }

        [StringLength(300)]
        public string UserAgent { get; set; }

        [StringLength(40)]
        public string IpPublic { get; set; }

        [StringLength(50)]
        public string LocationAddress { get; set; }

        public short SystemType { get; set; }

        public short Status { get; set; }

        public DateTime Timer { get; set; }
    }
}
