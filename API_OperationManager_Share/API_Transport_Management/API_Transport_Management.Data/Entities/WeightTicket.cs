using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Đầu phiếu cân nguồn nhận trọn sau hoàn thành, gắn đúng phân công xe DV.
/// </summary>
[Table("WeightTicket")]
[Index("SupplierId", "WeighingDate", "Id", Name = "IX_WeightTicket_Supplier_WeighingDate")]
[Index("TransportVehicleTripId", "Id", Name = "IX_WeightTicket_VehicleTrip")]
[Index("SupplierId", "ExternalType", "ExternalId", Name = "UX_WeightTicket_Source", IsUnique = true)]
public partial class WeightTicket
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Scope Supplier nhận phiếu; Service kiểm khớp Supplier phân công.
    /// </summary>
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    /// <summary>
    /// Phân công xe/tài xế DV. Không UNIQUE theo phân công, không ghép theo biển số/ngày.
    /// </summary>
    [Column("transport_vehicle_trip_id")]
    public int TransportVehicleTripId { get; set; }

    /// <summary>
    /// Loại phiếu nguồn; dùng cùng Supplier và ExternalId chống nhận trùng.
    /// </summary>
    [Required]
    [Column("external_type")]
    [StringLength(128)]
    public string ExternalType { get; set; }

    /// <summary>
    /// WeightTicket.Id nguồn VL, giữ độc lập ID đầu phiếu DV.
    /// </summary>
    [Column("external_id")]
    public int ExternalId { get; set; }

    /// <summary>
    /// Mã phiếu nguồn, giữ varchar(28) như VL; không ép UNIQUE toàn DV.
    /// </summary>
    [Required]
    [Column("ticket_code")]
    [StringLength(28)]
    [Unicode(false)]
    public string TicketCode { get; set; }

    /// <summary>
    /// Ngày cân nguồn; không dùng thay EndedAt của xe khi tính kỳ km.
    /// </summary>
    [Column("weighing_date", TypeName = "datetime")]
    public DateTime WeighingDate { get; set; }

    /// <summary>
    /// Loại phiếu nguồn: 0 nhập mủ công ty, 1 nhập mủ mua ngoài, 2 nhập hàng, 3 xuất hàng.
    /// </summary>
    [Column("ticket_type")]
    public byte TicketType { get; set; }

    /// <summary>
    /// Khối lượng sau tính của nguồn (kg); không thay GoodsWeightKg khi tổng hợp tài xế.
    /// </summary>
    [Column("net_weight", TypeName = "decimal(18, 3)")]
    public decimal NetWeight { get; set; }

    /// <summary>
    /// Khối lượng bù trừ nguồn (kg); DV không tự trừ lần nữa.
    /// </summary>
    [Column("deduction_kg", TypeName = "decimal(18, 3)")]
    public decimal DeductionKg { get; set; }

    [Column("note")]
    [StringLength(500)]
    public string Note { get; set; }

    /// <summary>
    /// Trạng thái phiếu nguồn; không mặc định là trạng thái hoạt động danh mục.
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// Thời điểm DV nhận bản dữ liệu; thời gian DV theo quy ước hệ thống.
    /// </summary>
    [Column("received_at")]
    [Precision(3)]
    public DateTime ReceivedAt { get; set; }

    /// <summary>
    /// Mốc cập nhật nguồn nếu contract cung cấp; cơ chế version/thứ tự nhận chốt khi tích hợp.
    /// </summary>
    [Column("external_updated_at")]
    [Precision(3)]
    public DateTime? ExternalUpdatedAt { get; set; }

    /// <summary>
    /// Thời điểm ghi nhận tại DV theo quy ước thời gian hệ thống.
    /// </summary>
    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Account ghi nhận tại DV; không gán trực tiếp ID tài khoản VL.
    /// </summary>
    [Column("created_by")]
    public int CreatedBy { get; set; }

    /// <summary>
    /// Thời điểm cập nhật tại DV.
    /// </summary>
    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Account cập nhật tại DV; lấy từ JWT/server.
    /// </summary>
    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("WeightTickets")]
    public virtual Supplier Supplier { get; set; }

    [ForeignKey("TransportVehicleTripId")]
    [InverseProperty("WeightTickets")]
    public virtual TransportVehicleTrip TransportVehicleTrip { get; set; }

    [InverseProperty("WeightTicket")]
    public virtual ICollection<WeightTicketDetail> WeightTicketDetails { get; set; } = new List<WeightTicketDetail>();
}
