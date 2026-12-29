using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("SupplierConfig")]
public partial class SupplierConfig
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Column("mail_display_name")]
    [StringLength(250)]
    public string MailDisplayName { get; set; }

    [Column("mail_from")]
    [StringLength(100)]
    public string MailFrom { get; set; }

    [Column("mail_password")]
    [StringLength(250)]
    public string MailPassword { get; set; }

    [Column("mail_host")]
    [StringLength(50)]
    public string MailHost { get; set; }

    [Column("mail_port")]
    public int? MailPort { get; set; }

    [Column("mail_to")]
    [StringLength(100)]
    public string MailTo { get; set; }

    [Column("status")]
    public short Status { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("SupplierId")]
    [InverseProperty("SupplierConfigs")]
    public virtual Supplier Supplier { get; set; }
}
