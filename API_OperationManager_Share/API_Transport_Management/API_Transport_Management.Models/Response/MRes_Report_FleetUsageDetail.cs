using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Bốn thẻ và bốn bảng của tab đội xe; danh mục/khả dụng là hiện tại, lượt chuyến theo kỳ.</summary>
    public class MRes_Report_FleetUsageDetail
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public long ActiveVehicles { get; set; }
        public long ActiveDrivers { get; set; }
        public long ActiveBorrowingCount { get; set; }
        public long CompletedHandoverInPeriodCount { get; set; }
        public List<MRes_Report_VehiclePerfRow> VehiclePerfObjs { get; set; } = [];
        public List<MRes_Report_DriverPerfRow> DriverPerfObjs { get; set; } = [];
        public List<MRes_Report_BorrowingRow> BorrowingRowObjs { get; set; } = [];
        public List<MRes_Report_HandoverRow> HandoverRowObjs { get; set; } = [];
    }

    /// <summary>Xe hiện có và tổng lượt phân công Active; Odometer là đồng hồ hiện tại, PlannedKm là km kế hoạch.</summary>
    public class MRes_Report_VehiclePerfRow
    {
        public int VehicleId { get; set; }
        public string LicensePlate { get; set; }
        public string Code { get; set; }
        public string BusinessUnitName { get; set; }
        public short Type { get; set; }
        public int? Odometer { get; set; }
        public short Status { get; set; }
        public bool IsAvailable { get; set; }
        public long TotalTrips { get; set; }
        public double PlannedKm { get; set; }
    }

    /// <summary>Tài xế hiện có và lượt phân công Active trong kỳ; không thống kê lượt hủy.</summary>
    public class MRes_Report_DriverPerfRow
    {
        public int DriverId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public List<Res_CustomIdName> BusinessUnitObjs { get; set; } = [];
        /// <summary>Các xe đang gán tài xế này làm mặc định; Name là biển số theo model rút gọn hiện có.</summary>
        public List<Res_CustomIdName> DefaultVehicleObjs { get; set; } = [];
        public short Status { get; set; }
        public long TotalTrips { get; set; }
        public long CompletedTrips { get; set; }
        public double PlannedKm { get; set; }
    }

    /// <summary>Phiếu mượn đang mở hoặc có ngày mượn/trả trong kỳ; giữ tên các đơn vị trên phiếu.</summary>
    public class MRes_Report_BorrowingRow
    {
        public int Id { get; set; }
        public string VehiclePlate { get; set; }
        public string BorrowerName { get; set; }
        public string LenderName { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime ExpectedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public short Status { get; set; }
        public bool IsOverdue { get; set; }
        public string Reason { get; set; }
    }

    /// <summary>Phiếu bàn giao chờ nhận, lập trong kỳ hoặc hoàn tất trong kỳ; CreatedAt luôn là ngày lập.</summary>
    public class MRes_Report_HandoverRow
    {
        public int Id { get; set; }
        public string VehiclePlate { get; set; }
        public string HandoverUnitName { get; set; }
        public string ReceivedUnitName { get; set; }
        public MRes_Report_Driver HandoverDriverObj { get; set; }
        public MRes_Report_Driver ReceivedDriverObj { get; set; }
        public DateTime CreatedAt { get; set; }
        public short Status { get; set; }
        public string Reason { get; set; }
    }
}
