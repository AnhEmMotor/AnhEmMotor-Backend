using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportRouteLocation")]
public partial class TransportRouteLocation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Tuyến đường mẫu.
    /// </summary>
    [Column("transport_standard_route_id")]
    public int TransportStandardRouteId { get; set; }

    /// <summary>
    /// Địa điểm trong tuyến mẫu.
    /// </summary>
    [Column("transport_location_id")]
    public int TransportLocationId { get; set; }

    /// <summary>
    /// Thứ tự ghé điểm trong tuyến mẫu.
    /// </summary>
    [Column("sort")]
    public int Sort { get; set; }

    [ForeignKey("TransportLocationId")]
    [InverseProperty("TransportRouteLocations")]
    public virtual TransportLocation TransportLocation { get; set; }

    [ForeignKey("TransportStandardRouteId")]
    [InverseProperty("TransportRouteLocations")]
    public virtual TransportStandardRoute TransportStandardRoute { get; set; }
}
