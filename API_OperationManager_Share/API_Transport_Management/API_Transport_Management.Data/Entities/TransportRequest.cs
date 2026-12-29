using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("TransportRequest")]
public partial class TransportRequest
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Đơn vị tạo yêu cầu điều vận.
    /// </summary>
    [Column("business_unit_id")]
    public int BusinessUnitId { get; set; }

    /// <summary>
    /// 1: Chở mủ; 2: Công tác; 3: Khác.
    /// </summary>
    [Column("type")]
    public int Type { get; set; }

    /// <summary>
    /// Thời điểm bắt đầu yêu cầu điều vận.
    /// </summary>
    [Column("from_date", TypeName = "datetime")]
    public DateTime FromDate { get; set; }

    /// <summary>
    /// Thời điểm kết thúc yêu cầu điều vận.
    /// </summary>
    [Column("to_date", TypeName = "datetime")]
    public DateTime? ToDate { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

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

    /// <summary>
    /// Khối lượng mủ nước dự tính (kg); NULL là chưa khai báo/không áp dụng, không phải sản lượng thực cân.
    /// </summary>
    [Column("weight_water", TypeName = "decimal(12, 3)")]
    public decimal? WeightWater { get; set; }

    /// <summary>
    /// Khối lượng mủ tạp dự tính (kg); độc lập với weight_water, không phải sản lượng thực cân.
    /// </summary>
    [Column("weight_impurity", TypeName = "decimal(12, 3)")]
    public decimal? WeightImpurity { get; set; }

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("TransportRequests")]
    public virtual BusinessUnit BusinessUnit { get; set; }

    [InverseProperty("TransportRequest")]
    public virtual ICollection<TransportRequestTrip> TransportRequestTrips { get; set; } = new List<TransportRequestTrip>();

    [ForeignKey("TransportRequestId")]
    [InverseProperty("TransportRequests")]
    public virtual ICollection<TransportLocation> TransportLocations { get; set; } = new List<TransportLocation>();
}
