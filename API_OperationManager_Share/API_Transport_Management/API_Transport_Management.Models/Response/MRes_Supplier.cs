using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin Supplier theo schema hiện tại.</summary>
    public class MRes_Supplier : BaseModel.History
    {
        public int Id { get; set; }
        public int? ExternalId { get; set; }
        public int? AddressId { get; set; }
        public string RefCode { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public string ShortName { get; set; }
        public string BusinessNumber { get; set; }
        public string HeaderFullName { get; set; }
        public string Description { get; set; }
        public string LogoUrl { get; set; }
        public string FaviconUrl { get; set; }
        public string Address { get; set; }
        public string AddressEng { get; set; }
        public string Country { get; set; }
        public string Hotline { get; set; }
        public string Position { get; set; }
        public string PositionEng { get; set; }
        public string Representative { get; set; }
        public string RepresentativeEng { get; set; }
        public string Fax { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string WebsiteUrl { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string Instagram { get; set; }
        public string Zalo { get; set; }
        public string Youtube { get; set; }
        public string TiktokUrl { get; set; }
        public string MinistryIndustryTradeUrl { get; set; }
        public int? TimeAllowEditFarm { get; set; }
        public int? TimeAllowEditFactory { get; set; }
        public int? TimeAllowEditSmallFarm { get; set; }
    }

    /// <summary>Thông tin Supplier rút gọn cho quan hệ của BusinessUnit.</summary>
    public class MRes_Supplier_Min
    {
        public int Id { get; set; }
        public string RefCode { get; set; }
        public string Name { get; set; }
        public MRes_Address addressObj { get; set; }
    }
}
