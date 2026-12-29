using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("VehicleHandover")]
public partial class VehicleHandover
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Xe được bàn giao giữa các đơn vị.
    /// </summary>
    [Column("transport_vehicle_id")]
    public int TransportVehicleId { get; set; }

    /// <summary>
    /// BusinessUnit.id của đơn vị bàn giao xe.
    /// </summary>
    [Column("handover_unit_id")]
    public int HandoverUnitId { get; set; }

    /// <summary>
    /// Đơn vị nhận bàn giao xe.
    /// </summary>
    [Column("received_unit_id")]
    public int ReceivedUnitId { get; set; }

    /// <summary>
    /// Tài xế bàn giao xe (Account.id).
    /// </summary>
    [Column("handover_driver_id")]
    public int HandoverDriverId { get; set; }

    /// <summary>
    /// Tài xế nhận bàn giao xe (Account.id).
    /// </summary>
    [Column("received_driver_id")]
    public int ReceivedDriverId { get; set; }

    /// <summary>
    /// Lý do chuyển giao xe giữa các đơn vị.
    /// </summary>
    [Column("reason")]
    [StringLength(255)]
    public string Reason { get; set; }

    [Column("remark")]
    [StringLength(200)]
    public string Remark { get; set; }

    [Column("image_url")]
    [StringLength(200)]
    public string ImageUrl { get; set; }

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

    [ForeignKey("HandoverDriverId")]
    [InverseProperty("VehicleHandoverHandoverDrivers")]
    public virtual Account HandoverDriver { get; set; }

    [ForeignKey("HandoverUnitId")]
    [InverseProperty("VehicleHandoverHandoverUnits")]
    public virtual BusinessUnit HandoverUnit { get; set; }

    [ForeignKey("ReceivedDriverId")]
    [InverseProperty("VehicleHandoverReceivedDrivers")]
    public virtual Account ReceivedDriver { get; set; }

    [ForeignKey("ReceivedUnitId")]
    [InverseProperty("VehicleHandoverReceivedUnits")]
    public virtual BusinessUnit ReceivedUnit { get; set; }

    [ForeignKey("TransportVehicleId")]
    [InverseProperty("VehicleHandovers")]
    public virtual TransportVehicle TransportVehicle { get; set; }
}
