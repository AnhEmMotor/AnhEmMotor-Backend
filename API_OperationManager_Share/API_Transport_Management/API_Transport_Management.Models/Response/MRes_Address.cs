using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Dữ liệu Address.</summary>
    public class MRes_Address
    {
        public int Id { get; set; }

        public string AddressText { get; set; }

        public int? CountryId { get; set; }

        public int? ProvinceId { get; set; }

        public int? DistrictId { get; set; }

        public int? WardId { get; set; }

        public int? TownId { get; set; }

        public int? Status { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public BaseModel.Country countryObj { get; set; }

        public BaseModel.Province provinceObj { get; set; }

        public BaseModel.District districtObj { get; set; }

        public BaseModel.Ward wardObj { get; set; }

    }
}
