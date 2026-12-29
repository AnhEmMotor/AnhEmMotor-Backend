using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportVehicleTripLocation")]
public partial class TransportVehicleTripLocation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Phân công xe ghé địa điểm.
    /// </summary>
    [Column("transport_vehicle_trip_id")]
    public int TransportVehicleTripId { get; set; }

    /// <summary>
    /// Điểm dừng trên lộ trình chuyến.
    /// </summary>
    [Column("transport_trip_location_id")]
    public int TransportTripLocationId { get; set; }

    /// <summary>
    /// Thời điểm xe vào địa điểm.
    /// </summary>
    [Column("in_time", TypeName = "datetime")]
    public DateTime? InTime { get; set; }

    /// <summary>
    /// Thời điểm xe ra khỏi địa điểm.
    /// </summary>
    [Column("out_time", TypeName = "datetime")]
    public DateTime? OutTime { get; set; }

    [Column("status")]
    public short Status { get; set; }

    [ForeignKey("TransportTripLocationId")]
    [InverseProperty("TransportVehicleTripLocations")]
    public virtual TransportTripLocation TransportTripLocation { get; set; }

    [ForeignKey("TransportVehicleTripId")]
    [InverseProperty("TransportVehicleTripLocations")]
    public virtual TransportVehicleTrip TransportVehicleTrip { get; set; }
}
