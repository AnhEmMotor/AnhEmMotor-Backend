using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Danh sách xe
/// </summary>
[Table("TransportVehicle")]
public partial class TransportVehicle
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Đơn vị quản lý xe.
    /// </summary>
    [Column("business_unit_id")]
    public int BusinessUnitId { get; set; }

    /// <summary>
    /// Tài xế mặc định; NULL: chưa phân công.
    /// </summary>
    [Column("driver_id")]
    public int? DriverId { get; set; }

    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    /// <summary>
    /// Biển số
    /// </summary>
    [Column("license_plate")]
    [StringLength(20)]
    public string LicensePlate { get; set; }

    /// <summary>
    /// 0: Chở mủ; 1: Công tác; 2: Khác.
    /// </summary>
    [Column("type")]
    public short Type { get; set; }

    /// <summary>
    /// Kiểu hoặc dòng xe.
    /// </summary>
    [Column("type_car")]
    [StringLength(20)]
    public string TypeCar { get; set; }

    /// <summary>
    /// Trọng tải chở (kg)
    /// </summary>
    [Column("vehicle_tonnage")]
    public float? VehicleTonnage { get; set; }

    /// <summary>
    /// Cân nặng xe (kg)
    /// </summary>
    [Column("vehicle_weight")]
    public float? VehicleWeight { get; set; }

    /// <summary>
    /// Chỉ số công tơ mét hiện tại (km nguyên).
    /// </summary>
    [Column("odometer")]
    public int? Odometer { get; set; }

    /// <summary>
    /// Mức tiêu hao nhiên liệu (lít/100 km).
    /// </summary>
    [Column("fuel_consumption")]
    public float? FuelConsumption { get; set; }

    /// <summary>
    /// Đường dẫn ảnh đại diện của xe.
    /// </summary>
    [Column("image_url")]
    [StringLength(200)]
    public string ImageUrl { get; set; }

    /// <summary>
    /// Danh sách ảnh khác của xe.
    /// </summary>
    [Column("image_list")]
    public string ImageList { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

    /// <summary>
    /// Thứ tự sắp xếp xe trong danh sách.
    /// </summary>
    [Column("sort")]
    public short Sort { get; set; }

    [Column("status")]
    public short Status { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    /// <summary>
    /// ID xe ở hệ thống nguồn.
    /// </summary>
    [Column("external_id")]
    public int? ExternalId { get; set; }

    /// <summary>
    /// Loại đối tượng xe ở hệ thống nguồn.
    /// </summary>
    [Column("external_type")]
    [StringLength(128)]
    public string ExternalType { get; set; }

    /// <summary>
    /// Ngày đăng kiểm gần nhất.
    /// </summary>
    [Column("inspection_date")]
    public DateOnly? InspectionDate { get; set; }

    /// <summary>
    /// Ngày hết hạn đăng kiểm theo giấy.
    /// </summary>
    [Column("inspection_expiry_date")]
    public DateOnly? InspectionExpiryDate { get; set; }

    /// <summary>
    /// Số ngày nhắc trước hạn đăng kiểm; NULL là chưa cấu hình.
    /// </summary>
    [Column("inspection_remind_before_days")]
    public int? InspectionRemindBeforeDays { get; set; }

    /// <summary>
    /// Ảnh giấy đăng kiểm gần nhất nếu có.
    /// </summary>
    [Column("inspection_image_url")]
    [StringLength(500)]
    public string InspectionImageUrl { get; set; }

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("TransportVehicles")]
    public virtual BusinessUnit BusinessUnit { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("TransportVehicles")]
    public virtual Account Driver { get; set; }

    [InverseProperty("TransportVehicle")]
    public virtual ICollection<TransportVehicleTrip> TransportVehicleTrips { get; set; } = new List<TransportVehicleTrip>();

    [InverseProperty("TransportVehicle")]
    public virtual ICollection<VehicleBorrowing> VehicleBorrowings { get; set; } = new List<VehicleBorrowing>();

    [InverseProperty("TransportVehicle")]
    public virtual ICollection<VehicleHandover> VehicleHandovers { get; set; } = new List<VehicleHandover>();

    [InverseProperty("TransportVehicle")]
    public virtual ICollection<VehicleMaintenance> VehicleMaintenances { get; set; } = new List<VehicleMaintenance>();
}
