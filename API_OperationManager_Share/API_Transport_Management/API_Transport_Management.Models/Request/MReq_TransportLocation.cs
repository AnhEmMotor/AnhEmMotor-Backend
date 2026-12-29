using API_Transport_Management.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Địa điểm điều vận; Supplier nhận từ query, lịch sử thao tác lấy từ JWT.</summary>
    public class MReq_TransportLocation : BaseModel.History
    {
        public MReq_TransportLocation() => Status = 1;

        public int Id { get; set; }

        /// <summary>Supplier thao tác; phải lớn hơn 0, chỉ ADM được chọn khác Supplier trong JWT.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "SupplierId: phải lớn hơn 0.")]
        public int SupplierId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "BusinessUnitId: phải lớn hơn 0.")]
        public int BusinessUnitId { get; set; }

        public string Code { get; set; }

        [Required(ErrorMessage = "Name: không được để trống.")]
        public string Name { get; set; }

        /// <summary>1: Nhà máy; 2: Điểm gom mủ; 3: Văn phòng.</summary>
        [Range(1, 3, ErrorMessage = "Type: chỉ chấp nhận 1, 2 hoặc 3.")]
        public int Type { get; set; }

        public string AddressText { get; set; }

        [Range(-90d, 90d, ErrorMessage = "Latitude: phải nằm trong khoảng -90 đến 90.")]
        public double Latitude { get; set; }

        [Range(-180d, 180d, ErrorMessage = "Longitude: phải nằm trong khoảng -180 đến 180.")]
        public double Longitude { get; set; }

        /// <summary>Bán kính nhận diện địa điểm, tính bằng mét và không âm.</summary>
        [Range(0, int.MaxValue, ErrorMessage = "RadiusMeters: phải lớn hơn hoặc bằng 0 mét.")]
        public int RadiusMeters { get; set; }

        public string Remark { get; set; }
    }

    /// <summary>Bộ lọc địa điểm trong Supplier của request; không phân trang. ID tùy chọn null/0 nghĩa là chưa chọn.</summary>
    public class MReq_TransportLocation_FullParam
    {
        /// <summary>Danh sách trạng thái dạng 0,1 hoặc [0,1]; luôn loại bản ghi đã xóa mềm.</summary>
        public string SequenceStatus { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Id: phải lớn hơn hoặc bằng 0; để trống hoặc 0 khi không lọc.")]
        public int? Id { get; set; }

        /// <summary>Supplier cần lọc; phải lớn hơn 0, chỉ ADM được chọn khác Supplier trong JWT.</summary>
        [Range(1, int.MaxValue, ErrorMessage = "SupplierId: phải lớn hơn 0.")]
        public int SupplierId { get; set; }

        /// <summary>Chuỗi JSON danh sách ID đơn vị, ví dụ: [1,2,3]; bỏ trống hoặc [] trả danh sách rỗng.</summary>
        public string BusinessUnitIds { get; set; }

        /// <summary>1: Nhà máy; 2: Điểm gom mủ; 3: Văn phòng.</summary>
        [Range(1, 3, ErrorMessage = "Type: chỉ chấp nhận 1, 2 hoặc 3; để trống khi không lọc.")]
        public int? Type { get; set; }

        public string Code { get; set; }

        public string SearchText { get; set; }

        /// <summary>Ngày tạo bắt đầu, bao gồm ngày được chọn.</summary>
        public DateOnly? FromDate { get; set; }

        /// <summary>Ngày tạo kết thúc, bao gồm hết ngày được chọn.</summary>
        public DateOnly? ToDate { get; set; }
    }
}
