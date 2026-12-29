using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[PrimaryKey("GroupPermitId", "AccountId")]
[Table("GroupPermitAccount")]
public partial class GroupPermitAccount
{
    [Key]
    [Column("group_permit_id")]
    public int GroupPermitId { get; set; }

    [Key]
    [Column("account_id")]
    public int AccountId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [ForeignKey("AccountId")]
    [InverseProperty("GroupPermitAccounts")]
    public virtual Account Account { get; set; }

    [ForeignKey("GroupPermitId")]
    [InverseProperty("GroupPermitAccounts")]
    public virtual GroupPermit GroupPermit { get; set; }
}
