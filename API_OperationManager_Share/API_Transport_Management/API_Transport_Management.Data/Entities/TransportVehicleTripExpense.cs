using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportVehicleTripExpense")]
public partial class TransportVehicleTripExpense
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Phân công xe phát sinh chi phí.
    /// </summary>
    [Column("transport_vehicle_trip_id")]
    public int TransportVehicleTripId { get; set; }

    [Required]
    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    /// <summary>
    /// Thời điểm phát sinh hoặc ghi nhận chi phí.
    /// </summary>
    [Column("expense_date", TypeName = "datetime")]
    public DateTime ExpenseDate { get; set; }

    /// <summary>
    /// Tổng số tiền trên phiếu chi phí.
    /// </summary>
    [Column("total_amount")]
    public int TotalAmount { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// ID người phê duyệt phiếu chi phí.
    /// </summary>
    [Column("approved_by")]
    public int? ApprovedBy { get; set; }

    /// <summary>
    /// Thời điểm phiếu chi phí được phê duyệt.
    /// </summary>
    [Column("approved_at", TypeName = "datetime")]
    public DateTime? ApprovedAt { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [ForeignKey("TransportVehicleTripId")]
    [InverseProperty("TransportVehicleTripExpenses")]
    public virtual TransportVehicleTrip TransportVehicleTrip { get; set; }

    [InverseProperty("TransportVehicleTripExpense")]
    public virtual ICollection<TripExpenseDocument> TripExpenseDocuments { get; set; } = new List<TripExpenseDocument>();
}
