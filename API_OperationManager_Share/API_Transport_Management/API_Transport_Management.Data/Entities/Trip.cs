using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("Trip")]
public partial class Trip
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Đơn vị điều phối chuyến.
    /// </summary>
    [Column("business_unit_id")]
    public int BusinessUnitId { get; set; }

    [Required]
    [Column("code")]
    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; }

    /// <summary>
    /// 1: Chở mủ; 2: Công tác; 3: Khác.
    /// </summary>
    [Column("type")]
    public int Type { get; set; }

    /// <summary>
    /// Quãng đường dự kiến của chuyến (km).
    /// </summary>
    [Column("distance")]
    public float Distance { get; set; }

    /// <summary>
    /// Thời điểm bắt đầu Trip theo kế hoạch.
    /// </summary>
    [Column("from_date", TypeName = "datetime")]
    public DateTime FromDate { get; set; }

    /// <summary>
    /// Thời điểm kết thúc Trip theo kế hoạch.
    /// </summary>
    [Column("to_date", TypeName = "datetime")]
    public DateTime ToDate { get; set; }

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
    /// 0: Tạo từ Request có sẵn; 1: Tạo trực tiếp.
    /// </summary>
    [Column("is_direct")]
    public bool IsDirect { get; set; }

    [Column("external_id")]
    public int? ExternalId { get; set; }

    [Column("external_type")]
    [StringLength(128)]
    public string ExternalType { get; set; }

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("Trips")]
    public virtual BusinessUnit BusinessUnit { get; set; }

    [InverseProperty("Trip")]
    public virtual ICollection<TransportRequestTrip> TransportRequestTrips { get; set; } = new List<TransportRequestTrip>();

    [InverseProperty("Trip")]
    public virtual ICollection<TransportTripLocation> TransportTripLocations { get; set; } = new List<TransportTripLocation>();

    [InverseProperty("Trip")]
    public virtual ICollection<TransportVehicleTrip> TransportVehicleTrips { get; set; } = new List<TransportVehicleTrip>();
}
