using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportVehicleTripLog")]
public partial class TransportVehicleTripLog
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Phân công xe ghi nhận GPS.
    /// </summary>
    [Column("transport_vehicle_trip_id")]
    public int TransportVehicleTripId { get; set; }

    /// <summary>
    /// Thời điểm ghi nhận GPS.
    /// </summary>
    [Column("recorded_at")]
    [Precision(3)]
    public DateTime RecordedAt { get; set; }

    /// <summary>
    /// Vĩ độ GPS của xe.
    /// </summary>
    [Column("latitude")]
    public double Latitude { get; set; }

    /// <summary>
    /// Kinh độ GPS của xe.
    /// </summary>
    [Column("longitude")]
    public double Longitude { get; set; }

    /// <summary>
    /// Tốc độ GPS của xe.
    /// </summary>
    [Column("speed")]
    public float? Speed { get; set; }

    /// <summary>
    /// Hướng (độ): 0=Bắc; 90=Đông; 180=Nam; 270=Tây.
    /// </summary>
    [Column("heading")]
    public float? Heading { get; set; }

    [Column("is_processed")]
    public bool IsProcessed { get; set; }

    [ForeignKey("TransportVehicleTripId")]
    [InverseProperty("TransportVehicleTripLogs")]
    public virtual TransportVehicleTrip TransportVehicleTrip { get; set; }
}
