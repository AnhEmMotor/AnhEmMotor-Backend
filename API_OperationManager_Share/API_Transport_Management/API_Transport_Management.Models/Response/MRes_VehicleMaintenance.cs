using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response
{
    /// <summary>Cấu hình và mốc bảo dưỡng tính từ ODO hiện tại; không lưu các giá trị tính toán vào DB.</summary>
    public class MRes_VehicleMaintenance : BaseModel.History
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int BusinessUnitId { get; set; }
        public int TransportVehicleId { get; set; }
        public int MaintenanceCategoryId { get; set; }
        public int IntervalKm { get; set; }
        public int LastMaintenanceOdo { get; set; }
        public int RemindBeforeKm { get; set; }
        public string Remark { get; set; }
        public Res_CustomIdName TransportVehicleObj { get; set; }
        public MRes_MaintenanceCategory MaintenanceCategoryObj { get; set; }
        public int? Odometer { get; set; }
        /// <summary>ODO bảo dưỡng gần nhất + chu kỳ; dùng long để tránh tràn int.</summary>
        public long NextDueOdo { get; set; }
        /// <summary>Mốc tiếp theo - ODO hiện tại; âm là đã quá hạn, null là chưa có ODO.</summary>
        public long? RemainingKm { get; set; }
        /// <summary>Đến hoặc quá hạn khi km còn lại nhỏ hơn hoặc bằng 0; null nếu chưa có ODO.</summary>
        public bool? IsDue { get; set; }
        /// <summary>Chưa đến hạn nhưng km còn lại không vượt ngưỡng báo trước; null nếu chưa có ODO.</summary>
        public bool? IsNearDue { get; set; }
    }
}
