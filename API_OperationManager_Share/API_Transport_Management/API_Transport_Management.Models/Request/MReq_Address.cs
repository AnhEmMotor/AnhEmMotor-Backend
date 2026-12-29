using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu Address.</summary>
    public class MReq_Address
    {
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "Địa chỉ không được vượt quá {1} ký tự")]
        public string AddressText { get; set; }

        public int? CountryId { get; set; }

        public int? ProvinceId { get; set; }

        public int? DistrictId { get; set; }

        public int? WardId { get; set; }

        public int? TownId { get; set; }

        public short Status { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }
    }
}
