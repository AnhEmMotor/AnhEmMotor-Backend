using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportIncidentReport")]
public partial class TransportIncidentReport
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Phân công xe phát sinh sự cố.
    /// </summary>
    [Column("transport_vehicle_trip_id")]
    public int TransportVehicleTripId { get; set; }

    /// <summary>
    /// Mã báo cáo sự cố.
    /// </summary>
    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    /// <summary>
    /// Thời điểm xảy ra sự cố.
    /// </summary>
    [Column("occurred_at", TypeName = "datetime")]
    public DateTime OccurredAt { get; set; }

    /// <summary>
    /// Đường dẫn ảnh minh chứng cho sự cố.
    /// </summary>
    [Column("image_url")]
    [StringLength(200)]
    public string ImageUrl { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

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
    /// Kết quả xử lý hoặc lý do hủy chuyến.
    /// </summary>
    [Column("resolution_remark")]
    [StringLength(500)]
    public string ResolutionRemark { get; set; }

    /// <summary>
    /// Vĩ độ vị trí sự cố.
    /// </summary>
    [Column("latitude")]
    public double? Latitude { get; set; }

    /// <summary>
    /// Kinh độ vị trí sự cố.
    /// </summary>
    [Column("longitude")]
    public double? Longitude { get; set; }

    [ForeignKey("TransportVehicleTripId")]
    [InverseProperty("TransportIncidentReports")]
    public virtual TransportVehicleTrip TransportVehicleTrip { get; set; }
}
