namespace API_Transport_Management.Models.Request
{
    /// <summary>Yêu cầu tạo và chuyến bắt đầu trong kỳ của toàn Supplier.</summary>
    public class MReq_Report_OperationDetail
    {
        public int SupplierId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }

    /// <summary>Chi phí theo ExpenseDate trong kỳ của toàn Supplier; gom biểu đồ ngày hoặc tháng.</summary>
    public class MReq_Report_ExpenseDetail
    {
        public int SupplierId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public bool GroupByMonth { get; set; }
    }

    /// <summary>Sự cố phát sinh theo OccurredAt trong kỳ của toàn Supplier.</summary>
    public class MReq_Report_IncidentDetail
    {
        public int SupplierId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }
}
