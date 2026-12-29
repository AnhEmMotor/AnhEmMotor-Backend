using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Request
{
    /// <summary>Cấu hình chu kỳ bảo dưỡng xe; SupplierId dùng kiểm quyền, audit lấy từ JWT/server.</summary>
    public class MReq_VehicleMaintenance : BaseModel.History
    {
        public MReq_VehicleMaintenance() => Status = 1;

        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int TransportVehicleId { get; set; }
        public int MaintenanceCategoryId { get; set; }
        public int IntervalKm { get; set; }
        public int LastMaintenanceOdo { get; set; }
        public int RemindBeforeKm { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>Lọc cấu hình trong Supplier; không phân trang hoặc lọc bỏ hạng mục đã khóa/xóa.</summary>
    public class MReq_VehicleMaintenance_FullParam
    {
        public string SequenceStatus { get; set; }
        public int? Id { get; set; }
        public int SupplierId { get; set; }
        public int? BusinessUnitId { get; set; }
        public int? TransportVehicleId { get; set; }
        public int? MaintenanceCategoryId { get; set; }
        public string SearchText { get; set; }
    }
}
