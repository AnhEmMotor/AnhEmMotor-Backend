using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("GroupPermit")]
public partial class GroupPermit
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    /// <summary>
    /// 0: Basic; 1: Department
    /// </summary>
    [Column("type")]
    public byte Type { get; set; }

    [Column("code")]
    [StringLength(10)]
    [Unicode(false)]
    public string Code { get; set; }

    [Required]
    [Column("name")]
    [StringLength(50)]
    public string Name { get; set; }

    [Column("description")]
    [StringLength(250)]
    public string Description { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; }

    [Column("status")]
    public short Status { get; set; }

    /// <summary>
    /// 0: Custom Supplier; 1: Admin Owner; 2: Admin Dev
    /// </summary>
    [Column("is_default")]
    public short IsDefault { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [InverseProperty("GroupPermit")]
    public virtual ICollection<GroupPermitAccount> GroupPermitAccounts { get; set; } = new List<GroupPermitAccount>();

    [InverseProperty("GroupPermit")]
    public virtual ICollection<GroupPermitAction> GroupPermitActions { get; set; } = new List<GroupPermitAction>();
}
