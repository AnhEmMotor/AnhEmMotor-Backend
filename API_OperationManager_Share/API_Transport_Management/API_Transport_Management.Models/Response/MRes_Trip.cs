using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Thông tin chuyến, các phân công còn hiệu lực và lộ trình có thứ tự.</summary>
    public class MRes_Trip : BaseModel.History
    {
        public int Id { get; set; }
        public int? ExternalId { get; set; }
        public string ExternalType { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public Res_CustomIdName BusinessUnitObj { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Code { get; set; }
        /// <summary>True: Trip trực tiếp có Request ngầm; false: Trip ghép Request có sẵn.</summary>
        public bool IsDirect { get; set; }
        public int Type { get; set; }
        public float Distance { get; set; }
        public List<MRes_Trip_Request> TransportRequestTripObjs { get; set; } = [];
        public List<MRes_Trip_Vehicle> TransportVehicleTripObjs { get; set; } = [];
        public List<MRes_Trip_Location> TransportTripLocationObjs { get; set; } = [];
    }

    /// <summary>Phân công Request còn hiệu lực trong chuyến.</summary>
    public class MRes_Trip_Request
    {
        public int Id { get; set; }
        public int TransportRequestId { get; set; }
        /// <summary>Chi tiết Request cùng Supplier, gồm lịch, địa điểm và khối lượng dự kiến; chỉ dùng để đọc.</summary>
        public MRes_TransportRequest TransportRequestObj { get; set; }
        public short Status { get; set; }
    }

    /// <summary>Phân công xe và tài xế thực tế còn hiệu lực.</summary>
    public class MRes_Trip_Vehicle
    {
        public int Id { get; set; }
        public int TransportVehicleId { get; set; }
        public int DriverId { get; set; }
        /// <summary>Đang có báo cáo sự cố chưa xử lý; phân công tạm ngừng GPS/Complete.</summary>
        public bool HasOpenIncident { get; set; }
        /// <summary>Thời điểm thực tế do server ghi khi bắt đầu xe.</summary>
        public DateTime? StartedAt { get; set; }
        /// <summary>Giờ server khi xác nhận hoàn thành thủ công.</summary>
        public DateTime? EndedAt { get; set; }
        /// <summary>ODO khi bắt đầu, km nguyên; null nếu dữ liệu cũ chưa ghi nhận.</summary>
        public int? StartOdo { get; set; }
        /// <summary>ODO khi hoàn thành, km thực chạy bằng EndOdo trừ StartOdo.</summary>
        public int? EndOdo { get; set; }
        public string Code { get; set; }
        public string LicensePlate { get; set; }
        public Res_CustomIdName DriverObj { get; set; }
        public short Status { get; set; }
        /// <summary>Phiếu cân kèm chi tiết, chỉ được tải trong Trip.GetById; rỗng khi chưa có phiếu.</summary>
        public List<MRes_WeightTicket> WeightTicketObjs { get; set; } = [];
    }

    /// <summary>Lượt điểm của chuyến; giữ ID riêng khi cùng địa điểm xuất hiện nhiều lần.</summary>
    public class MRes_Trip_Location
    {
        public int Id { get; set; }
        public int TransportLocationId { get; set; }
        public string Name { get; set; }
        /// <summary>1: Nhà máy; 2: Điểm gom mủ; 3: Văn phòng.</summary>
        public int Type { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Sort { get; set; }
    }
}
