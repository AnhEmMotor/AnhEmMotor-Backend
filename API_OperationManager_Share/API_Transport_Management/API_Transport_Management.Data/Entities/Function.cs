using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

public partial class Function
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("keycode")]
    [StringLength(20)]
    public string Keycode { get; set; }

    [Required]
    [Column("name")]
    [StringLength(50)]
    public string Name { get; set; }

    [Column("description")]
    [StringLength(150)]
    public string Description { get; set; }

    [Column("status")]
    public int? Status { get; set; }

    [Column("sort")]
    public int? Sort { get; set; }

    [InverseProperty("Function")]
    public virtual ICollection<Controller> Controllers { get; set; } = new List<Controller>();
}
