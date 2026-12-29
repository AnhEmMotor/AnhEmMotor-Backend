namespace API_Transport_Management.Models.Request
{
    /// <summary>Một mẫu GPS của phân công xe đã Start; thời gian đo dùng thẳng giờ Việt Nam.</summary>
    public class MReq_TransportVehicleTripLog
    {
        public int SupplierId { get; set; }
        public int TransportVehicleTripId { get; set; }
        public DateTime RecordedAt { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    /// <summary>Xử lý một lô GPS đang chờ của phân công xe; FE gọi tiếp khi còn mẫu và xe chưa kết thúc.</summary>
    public class MReq_TransportVehicleTripLog_ProcessPendingGps
    {
        public int SupplierId { get; set; }
        public int TransportVehicleTripId { get; set; }
    }

    /// <summary>Toàn bộ mẫu GPS của các phân công xe trong Supplier, sắp theo thời gian và không phân trang.</summary>
    public class MReq_TransportVehicleTripLog_FullParam
    {
        /// <summary>Mảng JSON ID phân công xe, ví dụ [1,2]; bỏ trống hoặc [] trả danh sách rỗng.</summary>
        public string TransportVehicleTripIds { get; set; }
        public int SupplierId { get; set; }
    }
}
