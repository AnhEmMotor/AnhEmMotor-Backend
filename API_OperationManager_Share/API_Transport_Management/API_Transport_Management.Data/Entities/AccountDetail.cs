using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("AccountDetail")]
public partial class AccountDetail
{
    [Key]
    [Column("account_id")]
    public int AccountId { get; set; }

    [Column("first_name_slug")]
    [StringLength(50)]
    public string FirstNameSlug { get; set; }

    [Column("last_name_slug")]
    [StringLength(60)]
    public string LastNameSlug { get; set; }

    [Column("qr_code")]
    [StringLength(50)]
    public string QrCode { get; set; }

    [Column("birthday")]
    public DateOnly? Birthday { get; set; }

    [Column("gender")]
    public short? Gender { get; set; }

    [Column("id_card")]
    [StringLength(50)]
    public string IdCard { get; set; }

    [Column("tax_number")]
    [StringLength(20)]
    public string TaxNumber { get; set; }

    [Column("image_id")]
    public int? ImageId { get; set; }

    [Column("position")]
    [StringLength(50)]
    public string Position { get; set; }

    [Column("folk_id")]
    public int? FolkId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

    [ForeignKey("AccountId")]
    [InverseProperty("AccountDetail")]
    public virtual Account Account { get; set; }

    [ForeignKey("ImageId")]
    [InverseProperty("AccountDetails")]
    public virtual Image Image { get; set; }
}
