using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Danh mục hạng mục bảo dưỡng riêng từng Supplier.
/// </summary>
[Table("MaintenanceCategory")]
[Index("SupplierId", "Status", "Id", Name = "IX_MaintenanceCategory_Supplier")]
public partial class MaintenanceCategory
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Supplier sở hữu danh mục bảo dưỡng.
    /// </summary>
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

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

    [ForeignKey("SupplierId")]
    [InverseProperty("MaintenanceCategories")]
    public virtual Supplier Supplier { get; set; }

    [InverseProperty("MaintenanceCategory")]
    public virtual ICollection<VehicleMaintenance> VehicleMaintenances { get; set; } = new List<VehicleMaintenance>();
}
