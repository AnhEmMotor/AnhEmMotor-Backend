namespace API_Transport_Management.Models.Request
{
    /// <summary>Báo sự cố của một phân công xe đang chạy; người báo và thời điểm ghi nhận lấy tại BE.</summary>
    public class MReq_TransportIncidentReport
    {
        public int SupplierId { get; set; }
        public int TransportVehicleTripId { get; set; }
        public DateTime OccurredAt { get; set; }
        public string Code { get; set; }
        public string ImageUrl { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>Đóng báo cáo sau khi sửa xong và tiếp tục cùng phân công; không dùng để hủy Trip.</summary>
    public class MReq_TransportIncidentReport_Resolve
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string ResolutionRemark { get; set; }
    }

    /// <summary>Lọc báo cáo sự cố trong Supplier; trả toàn bộ sau lọc, ngày lọc theo OccurredAt.</summary>
    public class MReq_TransportIncidentReport_FullParam
    {
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        public int? TripId { get; set; }
        public int? TransportVehicleTripId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public string SearchText { get; set; }
    }
}
