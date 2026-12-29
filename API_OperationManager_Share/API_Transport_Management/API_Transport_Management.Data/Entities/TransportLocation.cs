using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportLocation")]
public partial class TransportLocation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Đơn vị quản lý địa điểm.
    /// </summary>
    [Column("business_unit_id")]
    public int BusinessUnitId { get; set; }

    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

    /// <summary>
    /// 1: Nhà máy; 2: Nông trường; 3: Văn phòng
    /// </summary>
    [Column("type")]
    public int Type { get; set; }

    [Column("address_text")]
    [StringLength(255)]
    public string AddressText { get; set; }

    /// <summary>
    /// Vĩ độ tâm địa điểm.
    /// </summary>
    [Column("latitude")]
    public double Latitude { get; set; }

    /// <summary>
    /// Kinh độ tâm địa điểm.
    /// </summary>
    [Column("longitude")]
    public double Longitude { get; set; }

    /// <summary>
    /// Bán kính nhận diện địa điểm (mét).
    /// </summary>
    [Column("radius_meters")]
    public int RadiusMeters { get; set; }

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

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("TransportLocations")]
    public virtual BusinessUnit BusinessUnit { get; set; }

    [InverseProperty("TransportLocation")]
    public virtual ICollection<TransportRouteLocation> TransportRouteLocations { get; set; } = new List<TransportRouteLocation>();

    [InverseProperty("TransportLocation")]
    public virtual ICollection<TransportTripLocation> TransportTripLocations { get; set; } = new List<TransportTripLocation>();

    [ForeignKey("TransportLocationId")]
    [InverseProperty("TransportLocations")]
    public virtual ICollection<TransportRequest> TransportRequests { get; set; } = new List<TransportRequest>();
}
