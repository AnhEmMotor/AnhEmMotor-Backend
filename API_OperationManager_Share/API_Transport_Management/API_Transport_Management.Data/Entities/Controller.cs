using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

public partial class Controller
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("function_id")]
    public int FunctionId { get; set; }

    [Required]
    [Column("name")]
    [StringLength(50)]
    public string Name { get; set; }

    [Required]
    [Column("keycode")]
    [StringLength(50)]
    public string Keycode { get; set; }

    [Column("description")]
    [StringLength(150)]
    public string Description { get; set; }

    [Column("status")]
    public int? Status { get; set; }

    [Column("sort")]
    public int? Sort { get; set; }

    [InverseProperty("Controller")]
    public virtual ICollection<Action> Actions { get; set; } = new List<Action>();

    [ForeignKey("FunctionId")]
    [InverseProperty("Controllers")]
    public virtual Function Function { get; set; }
}
