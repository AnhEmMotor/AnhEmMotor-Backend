using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportRequestTrip")]
public partial class TransportRequestTrip
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Chuyến nhận yêu cầu điều vận.
    /// </summary>
    [Column("trip_id")]
    public int TripId { get; set; }

    /// <summary>
    /// Yêu cầu được phân vào chuyến.
    /// </summary>
    [Column("transport_request_id")]
    public int TransportRequestId { get; set; }

    /// <summary>
    /// 0: Hủy phân công; 1: Còn hiệu lực.
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

    [ForeignKey("TransportRequestId")]
    [InverseProperty("TransportRequestTrips")]
    public virtual TransportRequest TransportRequest { get; set; }

    [ForeignKey("TripId")]
    [InverseProperty("TransportRequestTrips")]
    public virtual Trip Trip { get; set; }
}
