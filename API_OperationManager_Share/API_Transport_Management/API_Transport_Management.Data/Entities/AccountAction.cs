using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("AccountAction")]
public partial class AccountAction
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("account_id")]
    public int AccountId { get; set; }

    [Column("action_id")]
    public int ActionId { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    /// <summary>
    /// 1 Active;  !=1 Deactive
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

    [Column("supplier_id")]
    public int? SupplierId { get; set; }

    [ForeignKey("AccountId")]
    [InverseProperty("AccountActions")]
    public virtual Account Account { get; set; }

    [ForeignKey("ActionId")]
    [InverseProperty("AccountActions")]
    public virtual Action Action { get; set; }
}
