using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Danh mục loại mủ sau cân, đổi tên từ TransportRubber; ID DV độc lập ID nguồn.
/// </summary>
[Table("TypeLatex")]
[Index("SupplierId", Name = "IX_TypeLatex_SupplierId")]
public partial class TypeLatex
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// TypeLatex.Id tại hệ thống nguồn; không dùng làm ID DV.
    /// </summary>
    [Column("external_id")]
    public int? ExternalId { get; set; }

    /// <summary>
    /// Loại đối tượng nguồn dùng cùng Supplier và ExternalId để ánh xạ danh mục.
    /// </summary>
    [Column("external_type")]
    [StringLength(128)]
    public string ExternalType { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("TypeLatexes")]
    public virtual Supplier Supplier { get; set; }

    [InverseProperty("TypeLatex")]
    public virtual ICollection<WeightTicketDetail> WeightTicketDetails { get; set; } = new List<WeightTicketDetail>();
}
