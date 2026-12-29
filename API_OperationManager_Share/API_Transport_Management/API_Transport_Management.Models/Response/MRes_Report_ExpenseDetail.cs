namespace API_Transport_Management.Models.Response
{
    /// <summary>Số phiếu/tiền theo trạng thái; phân tích tiền đã duyệt theo ngày, chủ xe lịch sử và loại chứng từ.</summary>
    public class MRes_Report_ExpenseDetail
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public bool GroupByMonth { get; set; }
        public long TotalTicketCount { get; set; }
        public long PendingCount { get; set; }
        public long PendingAmount { get; set; }
        public long ApprovedCount { get; set; }
        public long ApprovedAmount { get; set; }
        public long CancelledCount { get; set; }
        public long CancelledAmount { get; set; }
        public long TotalDocumentCount { get; set; }
        public List<MRes_Report_ExpenseByDate> ByDateObjs { get; set; } = [];
        public List<MRes_Report_ExpenseByUnit> ByUnitObjs { get; set; } = [];
        public List<MRes_Report_ExpenseByType> ByExpenseTypeObjs { get; set; } = [];
    }

    /// <summary>Tiền chứng từ theo mã loại; FE quyết định tên loại và cách hiển thị.</summary>
    public class MRes_Report_ExpenseByType
    {
        public byte ExpenseType { get; set; }
        public long Count { get; set; }
        public long Amount { get; set; }
    }

    /// <summary>Phiếu đã duyệt theo chủ xe lưu trên phân công; ID null là dữ liệu lịch sử chưa xác định.</summary>
    public class MRes_Report_ExpenseByUnit
    {
        public int? BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; }
        public long TicketCount { get; set; }
        public long ApprovedAmount { get; set; }
    }
}
