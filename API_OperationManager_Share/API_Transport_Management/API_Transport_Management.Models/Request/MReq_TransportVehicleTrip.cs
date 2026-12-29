namespace API_Transport_Management.Models.Request
{
    /// <summary>Định danh phân công xe trong Supplier; thời gian thực tế do server gán.</summary>
    public class MReq_TransportVehicleTrip
    {
        /// <summary>ID của TransportVehicleTrip, không phải ID xe hoặc Trip.</summary>
        public int Id { get; set; }
        public int SupplierId { get; set; }
    }

    /// <summary>Bắt đầu thủ công; ODO đầu bắt buộc khi phân công chưa bắt đầu.</summary>
    public class MReq_TransportVehicleTrip_Start : MReq_TransportVehicleTrip
    {
        public int? StartOdo { get; set; }
    }

    /// <summary>Kết thúc thủ công; ODO đầu chỉ dùng bổ sung cho phân công cũ chưa ghi nhận.</summary>
    public class MReq_TransportVehicleTrip_Complete : MReq_TransportVehicleTrip
    {
        public int? StartOdo { get; set; }
        public int? EndOdo { get; set; }
    }
}
