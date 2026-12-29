using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("GroupPermitAction")]
public partial class GroupPermitAction
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("group_permit_id")]
    public int GroupPermitId { get; set; }

    [Column("action_id")]
    public int ActionId { get; set; }

    [Column("status")]
    public short Status { get; set; }

    [ForeignKey("GroupPermitId")]
    [InverseProperty("GroupPermitActions")]
    public virtual GroupPermit GroupPermit { get; set; }
}
