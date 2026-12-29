using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TripExpenseDocument")]
public partial class TripExpenseDocument
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Phiếu chi phí chứa chứng từ này.
    /// </summary>
    [Column("transport_vehicle_trip_expense_id")]
    public int TransportVehicleTripExpenseId { get; set; }

    /// <summary>
    /// Mã loại chi phí.
    /// </summary>
    [Column("expense_type")]
    public byte ExpenseType { get; set; }

    /// <summary>
    /// Số tiền trên chứng từ.
    /// </summary>
    [Column("amount")]
    public int Amount { get; set; }

    /// <summary>
    /// Nhà cung cấp hàng hóa hoặc dịch vụ.
    /// </summary>
    [Column("vendor_name")]
    [StringLength(150)]
    public string VendorName { get; set; }

    /// <summary>
    /// Đường dẫn ảnh chứng từ chi phí.
    /// </summary>
    [Column("image_url")]
    [StringLength(200)]
    public string ImageUrl { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

    [ForeignKey("TransportVehicleTripExpenseId")]
    [InverseProperty("TripExpenseDocuments")]
    public virtual TransportVehicleTripExpense TransportVehicleTripExpense { get; set; }
}
