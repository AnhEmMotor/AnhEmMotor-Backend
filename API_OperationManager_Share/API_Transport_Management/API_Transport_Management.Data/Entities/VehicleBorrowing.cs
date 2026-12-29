using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("VehicleBorrowing")]
public partial class VehicleBorrowing
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Xe được cho mượn.
    /// </summary>
    [Column("transport_vehicle_id")]
    public int TransportVehicleId { get; set; }

    /// <summary>
    /// BusinessUnit.id của đơn vị mượn xe.
    /// </summary>
    [Column("borrower_id")]
    public int BorrowerId { get; set; }

    /// <summary>
    /// BusinessUnit.id của đơn vị cho mượn xe.
    /// </summary>
    [Column("lender_id")]
    public int LenderId { get; set; }

    /// <summary>
    /// Thời điểm bắt đầu mượn xe.
    /// </summary>
    [Column("borrowed_at", TypeName = "datetime")]
    public DateTime BorrowedAt { get; set; }

    /// <summary>
    /// Thời điểm trả xe dự kiến.
    /// </summary>
    [Column("expected_at", TypeName = "datetime")]
    public DateTime ExpectedAt { get; set; }

    /// <summary>
    /// Thời điểm trả xe thực tế.
    /// </summary>
    [Column("returned_at", TypeName = "datetime")]
    public DateTime? ReturnedAt { get; set; }

    [Column("reason")]
    [StringLength(255)]
    public string Reason { get; set; }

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

    [ForeignKey("BorrowerId")]
    [InverseProperty("VehicleBorrowingBorrowers")]
    public virtual BusinessUnit Borrower { get; set; }

    [ForeignKey("LenderId")]
    [InverseProperty("VehicleBorrowingLenders")]
    public virtual BusinessUnit Lender { get; set; }

    [ForeignKey("TransportVehicleId")]
    [InverseProperty("VehicleBorrowings")]
    public virtual TransportVehicle TransportVehicle { get; set; }
}
