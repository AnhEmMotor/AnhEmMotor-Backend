using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportTripLocation")]
public partial class TransportTripLocation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Chuyến điều vận.
    /// </summary>
    [Column("trip_id")]
    public int TripId { get; set; }

    /// <summary>
    /// Địa điểm trên lộ trình chuyến.
    /// </summary>
    [Column("transport_location_id")]
    public int TransportLocationId { get; set; }

    /// <summary>
    /// Thứ tự ghé điểm trong chuyến.
    /// </summary>
    [Column("sort")]
    public int Sort { get; set; }

    [ForeignKey("TransportLocationId")]
    [InverseProperty("TransportTripLocations")]
    public virtual TransportLocation TransportLocation { get; set; }

    [InverseProperty("TransportTripLocation")]
    public virtual ICollection<TransportVehicleTripLocation> TransportVehicleTripLocations { get; set; } = new List<TransportVehicleTripLocation>();

    [ForeignKey("TripId")]
    [InverseProperty("TransportTripLocations")]
    public virtual Trip Trip { get; set; }
}
