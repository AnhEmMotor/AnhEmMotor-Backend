using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportStandardRoute")]
public partial class TransportStandardRoute
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Doanh nghiệp sở hữu tuyến mẫu.
    /// </summary>
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

    /// <summary>
    /// Quãng đường tuyến mẫu (km).
    /// </summary>
    [Column("distance")]
    public float Distance { get; set; }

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

    [ForeignKey("SupplierId")]
    [InverseProperty("TransportStandardRoutes")]
    public virtual Supplier Supplier { get; set; }

    [InverseProperty("TransportStandardRoute")]
    public virtual ICollection<TransportRouteLocation> TransportRouteLocations { get; set; } = new List<TransportRouteLocation>();
}
