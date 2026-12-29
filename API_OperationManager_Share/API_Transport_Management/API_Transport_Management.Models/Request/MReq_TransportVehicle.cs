using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Thông tin xe; đơn vị quản lý chỉ được thay đổi qua nghiệp vụ bàn giao.</summary>
    public class MReq_TransportVehicle : BaseModel.History
    {
        public MReq_TransportVehicle() => Status = 1;

        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        /// <summary>Tài xế mặc định sau lưu. Update cho gán khi xe chưa có, giữ cùng ID hoặc gỡ bằng null/bỏ trống; đổi trực tiếp sang người khác phải qua bàn giao.</summary>
        public int? DriverId { get; set; }
        public string Code { get; set; }
        public string LicensePlate { get; set; }
        /// <summary>0: Chở mủ; 1: Công tác; 2: Khác.</summary>
        public short Type { get; set; }
        public string TypeCar { get; set; }
        public float? VehicleTonnage { get; set; }
        public float? VehicleWeight { get; set; }
        /// <summary>ODO ban đầu khi Create; Update thông tin xe bỏ qua field này và giữ ODO hiện tại.</summary>
        public int? Odometer { get; set; }
        public float? FuelConsumption { get; set; }
        public string ImageUrl { get; set; }
        public string ImageList { get; set; }
        public string Remark { get; set; }
        public short Sort { get; set; }
    }

    /// <summary>Cập nhật trọn bộ đăng kiểm; field null xóa giá trị cũ, audit lấy từ JWT/server.</summary>
    public class MReq_TransportVehicle_Inspection : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateOnly? InspectionDate { get; set; }
        public DateOnly? InspectionExpiryDate { get; set; }
        public int? InspectionRemindBeforeDays { get; set; }
        public string InspectionImageUrl { get; set; }
    }

    /// <summary>Lọc xe trong Supplier được phép; danh sách đơn vị rỗng trả danh sách xe rỗng, không phân trang.</summary>
    public class MReq_TransportVehicle_FullParam
    {
        /// <summary>Trạng thái dạng 0,1 hoặc [0,1]; bỏ trống lấy mọi trạng thái chưa xóa mềm.</summary>
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        /// <summary>Lọc ngày hết hạn đăng kiểm từ ngày này, bao gồm ngày biên; độc lập với khoảng kiểm xe rảnh.</summary>
        public DateOnly? FromInspectionExpiryDate { get; set; }
        /// <summary>Lọc ngày hết hạn đăng kiểm đến hết ngày này; xe chưa khai báo hạn không khớp bộ lọc.</summary>
        public DateOnly? ToInspectionExpiryDate { get; set; }
        public int SupplierId { get; set; }
        /// <summary>Chuỗi JSON danh sách ID đơn vị, ví dụ: [1,2,3]; bỏ trống hoặc [] trả danh sách rỗng.</summary>
        public string BusinessUnitIds { get; set; }
        /// <summary>1: xe mượn đã duyệt/chưa trả; 0: xe nhà; null: cả hai trong phạm vi BusinessUnitIds.</summary>
        public short? IsBorrowed { get; set; }
        public int? DriverId { get; set; }
        /// <summary>Bắt đầu khoảng kiểm tra xe rảnh; truyền đủ hai mốc hoặc bỏ trống cả hai.</summary>
        public DateTime? FromDate { get; set; }
        /// <summary>Kết thúc khoảng kiểm tra xe rảnh; nếu truyền phải sau FromDate.</summary>
        public DateTime? ToDate { get; set; }
        public short? Type { get; set; }
        public string Code { get; set; }
        public string LicensePlate { get; set; }
        public string SearchText { get; set; }
    }
}
