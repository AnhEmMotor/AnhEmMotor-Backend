using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Cấu hình chu kỳ bảo dưỡng theo ODO; scope Supplier lấy qua xe và BusinessUnit.
/// </summary>
[Table("VehicleMaintenance")]
[Index("MaintenanceCategoryId", Name = "IX_VehicleMaintenance_Category")]
[Index("TransportVehicleId", "MaintenanceCategoryId", Name = "IX_VehicleMaintenance_Vehicle_Category")]
public partial class VehicleMaintenance
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Xe áp dụng cấu hình; Supplier lấy qua BusinessUnit của xe.
    /// </summary>
    [Column("transport_vehicle_id")]
    public int TransportVehicleId { get; set; }

    /// <summary>
    /// Hạng mục bảo dưỡng; Service kiểm Supplier danh mục khớp xe.
    /// </summary>
    [Column("maintenance_category_id")]
    public int MaintenanceCategoryId { get; set; }

    /// <summary>
    /// Chu kỳ bảo dưỡng theo km.
    /// </summary>
    [Column("interval_km")]
    public int IntervalKm { get; set; }

    /// <summary>
    /// ODO lúc bảo dưỡng gần nhất; cập nhật mốc này không thay Odometer của xe.
    /// </summary>
    [Column("last_maintenance_odo")]
    public int LastMaintenanceOdo { get; set; }

    /// <summary>
    /// Ngưỡng km báo trước; mốc tới hạn = last_maintenance_odo + interval_km.
    /// </summary>
    [Column("remind_before_km")]
    public int RemindBeforeKm { get; set; }

    [Column("remark")]
    [StringLength(500)]
    public string Remark { get; set; }

    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// Thời điểm ghi nhận tại DV theo quy ước thời gian hệ thống.
    /// </summary>
    [Column("created_at")]
    [Precision(3)]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Account ghi nhận tại DV; không gán trực tiếp ID tài khoản VL.
    /// </summary>
    [Column("created_by")]
    public int CreatedBy { get; set; }

    /// <summary>
    /// Thời điểm cập nhật tại DV.
    /// </summary>
    [Column("updated_at")]
    [Precision(3)]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Account cập nhật tại DV; lấy từ JWT/server.
    /// </summary>
    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [ForeignKey("MaintenanceCategoryId")]
    [InverseProperty("VehicleMaintenances")]
    public virtual MaintenanceCategory MaintenanceCategory { get; set; }

    [ForeignKey("TransportVehicleId")]
    [InverseProperty("VehicleMaintenances")]
    public virtual TransportVehicle TransportVehicle { get; set; }
}
