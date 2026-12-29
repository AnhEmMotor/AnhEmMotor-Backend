using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Chi tiết từng lần cân nguồn; cùng loại mủ có thể có nhiều lần cân.
/// </summary>
[Table("WeightTicketDetail")]
[Index("TypeLatexId", "WeightTicketId", Name = "IX_WeightTicketDetail_TypeLatex")]
[Index("WeightTicketId", "ExternalId", Name = "UX_WeightTicketDetail_Source", IsUnique = true)]
public partial class WeightTicketDetail
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// ID đầu phiếu DV, không phải ID đầu phiếu VL.
    /// </summary>
    [Column("weight_ticket_id")]
    public long WeightTicketId { get; set; }

    /// <summary>
    /// WeightTicketDetail.Id nguồn; duy nhất trong một phiếu DV.
    /// </summary>
    [Column("external_id")]
    public int ExternalId { get; set; }

    /// <summary>
    /// Thứ tự lần cân nguồn.
    /// </summary>
    [Column("weight_phase")]
    public int WeightPhase { get; set; }

    /// <summary>
    /// Số cân đọc tại lần cân (kg); không cộng làm sản lượng.
    /// </summary>
    [Column("weight_reading_kg", TypeName = "decimal(18, 3)")]
    public decimal WeightReadingKg { get; set; }

    /// <summary>
    /// Loại mủ DV đã map nguồn, nullable như VL; không dùng thẳng ID nguồn.
    /// </summary>
    [Column("type_latex_id")]
    public int? TypeLatexId { get; set; }

    /// <summary>
    /// Khối lượng hàng của lần cân do VL tính (kg), dùng tổng hợp theo loại mủ/tài xế.
    /// </summary>
    [Column("goods_weight_kg", TypeName = "decimal(18, 3)")]
    public decimal GoodsWeightKg { get; set; }

    /// <summary>
    /// Thời điểm lần cân nguồn, giữ datetime như VL.
    /// </summary>
    [Column("weighing_time", TypeName = "datetime")]
    public DateTime WeighingTime { get; set; }

    /// <summary>
    /// Trạng thái chi tiết nguồn, phục vụ xử lý nhận lại/xóa mềm khi chốt contract.
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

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

    [ForeignKey("TypeLatexId")]
    [InverseProperty("WeightTicketDetails")]
    public virtual TypeLatex TypeLatex { get; set; }

    [ForeignKey("WeightTicketId")]
    [InverseProperty("WeightTicketDetails")]
    public virtual WeightTicket WeightTicket { get; set; }
}
