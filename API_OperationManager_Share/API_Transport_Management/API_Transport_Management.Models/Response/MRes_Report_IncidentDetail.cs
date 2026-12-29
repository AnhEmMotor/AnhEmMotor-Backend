namespace API_Transport_Management.Models.Response
{
    /// <summary>Sự cố phát sinh trong kỳ và trạng thái xử lý hiện tại; không suy trạng thái từ ghi chú.</summary>
    public class MRes_Report_IncidentDetail
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public long TotalIncidents { get; set; }
        public long OpenIncidents { get; set; }
        public long ResolvedIncidents { get; set; }
        public List<MRes_Report_IncidentRow> IncidentRowObjs { get; set; } = [];
    }

    /// <summary>Thông tin sự cố, chuyến, xe/tài xế thực tế; ResolvedAt lấy UpdatedAt khi Status=Resolved.</summary>
    public class MRes_Report_IncidentRow
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime OccurredAt { get; set; }
        public string BusinessUnitName { get; set; }
        public int TripId { get; set; }
        public string TripCode { get; set; }
        public string VehiclePlate { get; set; }
        public MRes_Report_Driver DriverObj { get; set; }
        public string Remark { get; set; }
        public short Status { get; set; }
        public string ResolutionRemark { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    /// <summary>Tài xế rút gọn; trả nguyên họ/tên từ dữ liệu, không ghép chuỗi hiển thị.</summary>
    public class MRes_Report_Driver
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
