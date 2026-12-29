namespace API_Transport_Management.Models.Request
{
    /// <summary>Báo cáo đội xe toàn Supplier; khoảng ngày áp dụng cho chuyến và phát sinh mượn/bàn giao.</summary>
    public class MReq_Report_FleetUsageDetail
    {
        public int SupplierId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }
}
