using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Dữ liệu tạo/cập nhật Supplier; lịch sử thao tác được gán từ tài khoản đăng nhập.</summary>
    public class MReq_Supplier : BaseModel.History
    {
        public MReq_Supplier() => Status = 1;

        public int Id { get; set; }

        public int? ExternalId { get; set; }

        public int? AddressId { get; set; }

        [StringLength(36, ErrorMessage = "Mã tham chiếu không được vượt quá {1} ký tự")]
        public string RefCode { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(150, ErrorMessage = "Tên không được vượt quá {1} ký tự")]
        public string Name { get; set; }

        [StringLength(150, ErrorMessage = "Tên tiếng Anh không được vượt quá {1} ký tự")]
        public string NameEng { get; set; }

        [StringLength(20, ErrorMessage = "Tên viết tắt không được vượt quá {1} ký tự")]
        public string ShortName { get; set; }

        [StringLength(20, ErrorMessage = "Số đăng ký kinh doanh không được vượt quá {1} ký tự")]
        public string BusinessNumber { get; set; }

        [StringLength(150, ErrorMessage = "Tên tiêu đề đầy đủ không được vượt quá {1} ký tự")]
        public string HeaderFullName { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá {1} ký tự")]
        public string Description { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn logo không được vượt quá {1} ký tự")]
        public string LogoUrl { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn biểu tượng website không được vượt quá {1} ký tự")]
        public string FaviconUrl { get; set; }

        [StringLength(150, ErrorMessage = "Địa chỉ không được vượt quá {1} ký tự")]
        public string Address { get; set; }

        [StringLength(150, ErrorMessage = "Địa chỉ tiếng Anh không được vượt quá {1} ký tự")]
        public string AddressEng { get; set; }

        [StringLength(50, ErrorMessage = "Quốc gia không được vượt quá {1} ký tự")]
        public string Country { get; set; }

        [StringLength(20, ErrorMessage = "Số hotline không được vượt quá {1} ký tự")]
        public string Hotline { get; set; }

        [StringLength(50, ErrorMessage = "Chức vụ không được vượt quá {1} ký tự")]
        public string Position { get; set; }

        [StringLength(50, ErrorMessage = "Chức vụ tiếng Anh không được vượt quá {1} ký tự")]
        public string PositionEng { get; set; }

        [StringLength(50, ErrorMessage = "Người đại diện không được vượt quá {1} ký tự")]
        public string Representative { get; set; }

        [StringLength(50, ErrorMessage = "Người đại diện tiếng Anh không được vượt quá {1} ký tự")]
        public string RepresentativeEng { get; set; }

        [StringLength(20, ErrorMessage = "Số fax không được vượt quá {1} ký tự")]
        public string Fax { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá {1} ký tự")]
        public string Phone { get; set; }

        [StringLength(100, ErrorMessage = "Địa chỉ email không được vượt quá {1} ký tự")]
        public string Email { get; set; }

        [StringLength(200, ErrorMessage = "Địa chỉ website không được vượt quá {1} ký tự")]
        public string WebsiteUrl { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn Facebook không được vượt quá {1} ký tự")]
        public string Facebook { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn Twitter không được vượt quá {1} ký tự")]
        public string Twitter { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn Instagram không được vượt quá {1} ký tự")]
        public string Instagram { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn Zalo không được vượt quá {1} ký tự")]
        public string Zalo { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn YouTube không được vượt quá {1} ký tự")]
        public string Youtube { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn TikTok không được vượt quá {1} ký tự")]
        public string TiktokUrl { get; set; }

        [StringLength(200, ErrorMessage = "Đường dẫn Bộ Công Thương không được vượt quá {1} ký tự")]
        public string MinistryIndustryTradeUrl { get; set; }

        public int? TimeAllowEditFarm { get; set; }

        public int? TimeAllowEditFactory { get; set; }

        public int? TimeAllowEditSmallFarm { get; set; }
    }

    /// <summary>Bộ lọc Supplier, thứ tự nhóm Sequence, Id, ngày và điều kiện khác.</summary>
    public class MReq_SupplierPaging : PagingRequestBase
    {
        public string SequenceStatus { get; set; }

        public int? Id { get; set; }

        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }

        public string SearchText { get; set; }
    }
}
