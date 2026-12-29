namespace API_Transport_Management.Models.Response
{
    /// <summary>Ba khối tổng quan: việc đang tồn, chuyến trong kỳ và chi phí trong kỳ.</summary>
    public class MRes_Report_Overview
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public bool GroupByMonth { get; set; }
        public MRes_Report_Pending PendingObj { get; set; } = new();
        public MRes_Report_Trip TripObj { get; set; } = new();
        public MRes_Report_Expense ExpenseObj { get; set; } = new();
        public List<MRes_Report_TripByDate> TripByDateObjs { get; set; } = [];
        public List<MRes_Report_ExpenseByDate> ExpenseByDateObjs { get; set; } = [];
    }

    /// <summary>Việc chưa xử lý hiện tại trong scope đơn vị; không lọc theo khoảng ngày.</summary>
    public class MRes_Report_Pending
    {
        public long PendingRequestCount { get; set; }
        public long OpenIncidentCount { get; set; }
        public long PendingExpenseCount { get; set; }
        public long PendingExpenseAmount { get; set; }
    }

    /// <summary>Trạng thái hiện tại của các chuyến có ngày bắt đầu kế hoạch trong kỳ.</summary>
    public class MRes_Report_Trip
    {
        public long TotalCount { get; set; }
        public long CreatedCount { get; set; }
        public long InTransitCount { get; set; }
        public long CompletedCount { get; set; }
        public long CancelledCount { get; set; }
        public long IncidentCount { get; set; }
    }

    /// <summary>Tổng tiền phiếu theo ExpenseDate trong kỳ; không cộng chứng từ hoặc phiếu đã hủy.</summary>
    public class MRes_Report_Expense
    {
        public long ApprovedAmount { get; set; }
        public long PendingAmount { get; set; }
    }

    /// <summary>Số chuyến theo ngày bắt đầu kế hoạch; Date là đầu tháng nếu gom tháng.</summary>
    public class MRes_Report_TripByDate
    {
        public DateOnly Date { get; set; }
        public long TotalCount { get; set; }
    }

    /// <summary>Tiền đã duyệt theo ExpenseDate; Date là đầu tháng nếu gom tháng.</summary>
    public class MRes_Report_ExpenseByDate
    {
        public DateOnly Date { get; set; }
        public long ApprovedAmount { get; set; }
    }
}
