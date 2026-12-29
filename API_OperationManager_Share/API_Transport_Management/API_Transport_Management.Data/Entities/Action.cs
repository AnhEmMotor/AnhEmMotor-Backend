using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("Action")]
public partial class Action
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("controller_id")]
    public int ControllerId { get; set; }

    [Required]
    [Column("name")]
    [StringLength(50)]
    public string Name { get; set; }

    [Required]
    [Column("keycode")]
    [StringLength(20)]
    public string Keycode { get; set; }

    [Column("description")]
    [StringLength(150)]
    public string Description { get; set; }

    /// <summary>
    /// 1: Active; 0: Inactive; -1: Disabled.
    /// </summary>
    [Column("status")]
    public int? Status { get; set; }

    [Column("sort")]
    public int? Sort { get; set; }

    [InverseProperty("Action")]
    public virtual ICollection<AccountAction> AccountActions { get; set; } = new List<AccountAction>();

    [ForeignKey("ControllerId")]
    [InverseProperty("Actions")]
    public virtual Controller Controller { get; set; }
}
