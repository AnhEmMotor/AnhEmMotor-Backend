namespace API_Transport_Management.Models.Response
{
    /// <summary>Số yêu cầu theo trạng thái, khối lượng mủ dự kiến và chuyến/phân công trong kỳ.</summary>
    public class MRes_Report_OperationDetail
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public long TotalRequestCount { get; set; }
        public long PendingRequestCount { get; set; }
        public long DispatchedRequestCount { get; set; }
        public long InProgressRequestCount { get; set; }
        public long CompletedRequestCount { get; set; }
        public long CancelledRequestCount { get; set; }
        public decimal TotalEstimatedWaterKg { get; set; }
        public decimal TotalEstimatedImpurityKg { get; set; }
        public decimal TotalEstimatedRubberKg { get; set; }
        public long TotalTripCount { get; set; }
        public long DirectTripCount { get; set; }
        public long FromRequestTripCount { get; set; }
        public long TotalAssignmentCount { get; set; }
    }
}
