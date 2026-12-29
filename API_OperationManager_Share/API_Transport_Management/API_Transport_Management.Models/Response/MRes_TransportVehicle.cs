using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin xe, đơn vị quản lý và tài xế mặc định; DriverObj có thể null.</summary>
    public class MRes_TransportVehicle : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public int? DriverId { get; set; }
        /// <summary>Phiếu dùng khi chọn theo diện xe mượn; xe nhà không gắn phiếu.</summary>
        public int? VehicleBorrowingId { get; set; }
        public DateTime? BorrowedAt { get; set; }
        public DateTime? ExpectedAt { get; set; }
        public string Code { get; set; }
        public string LicensePlate { get; set; }
        public short Type { get; set; }
        public string TypeCar { get; set; }
        public float? VehicleTonnage { get; set; }
        public float? VehicleWeight { get; set; }
        public int? Odometer { get; set; }
        public float? FuelConsumption { get; set; }
        public string ImageUrl { get; set; }
        public string ImageList { get; set; }
        public string Remark { get; set; }
        public short Sort { get; set; }
        public DateOnly? InspectionDate { get; set; }
        public DateOnly? InspectionExpiryDate { get; set; }
        public int? InspectionRemindBeforeDays { get; set; }
        public string InspectionImageUrl { get; set; }
        /// <summary>Ngày hết hạn - ngày hiện tại của server; âm là quá hạn, null là chưa khai báo hạn. Tính tại GET/UpdateInspection.</summary>
        public int? InspectionRemainingDays { get; set; }
        /// <summary>Đến hoặc quá hạn khi số ngày còn lại nhỏ hơn hoặc bằng 0; null khi chưa khai báo hạn.</summary>
        public bool? InspectionIsDue { get; set; }
        /// <summary>Còn hạn nhưng nằm trong ngưỡng nhắc; null khi thiếu hạn hoặc ngưỡng nhắc.</summary>
        public bool? InspectionIsNearDue { get; set; }
        public Res_CustomIdName BusinessUnitObj { get; set; }
        public Res_CustomIdName DriverObj { get; set; }
        /// <summary>Xe trống theo khoảng thời gian tại GetListByFullParam; không truyền hai mốc thì không kiểm lịch, xe chờ nhận bàn giao luôn false.</summary>
        public bool IsAvailable { get; set; }
        /// <summary>Các chuyến khiến xe bận trong khoảng thời gian được kiểm tra.</summary>
        public List<MRes_TransportVehicle_Trip> TripObjs { get; set; } = [];
    }

    /// <summary>Thông tin rút gọn của chuyến khiến xe không thể nhận lịch điều xe.</summary>
    public class MRes_TransportVehicle_Trip
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public short Status { get; set; }
    }
}
