namespace API_Transport_Management.Models.Response
{
    /// <summary>Hồ sơ tài khoản theo bảng AccountDetail.</summary>
    public class MRes_AccountDetail
    {
        public int AccountId { get; set; }
        public string FirstNameSlug { get; set; }
        public string LastNameSlug { get; set; }
        public string QrCode { get; set; }
        public DateOnly? Birthday { get; set; }
        public short? Gender { get; set; }
        public string IdCard { get; set; }
        public string TaxNumber { get; set; }
        public int? ImageId { get; set; }
        public string Position { get; set; }
        public int? FolkId { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public MRes_AccountImage imageObj { get; set; }
    }

    /// <summary>Ảnh hồ sơ rút gọn.</summary>
    public class MRes_AccountImage
    {
        public int Id { get; set; }
        public string RelativeUrl { get; set; }
        public string SmallUrl { get; set; }
        public string MediumUrl { get; set; }
    }
}
