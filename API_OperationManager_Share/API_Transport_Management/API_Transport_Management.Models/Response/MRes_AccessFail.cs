using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu AccessFail.</summary>
    public class MRes_AccessFail
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string UserName { get; set; }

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

        public int SystemType { get; set; }

        public int TimeActive { get; set; }

        public DateTime Timer { get; set; }
    }
}
