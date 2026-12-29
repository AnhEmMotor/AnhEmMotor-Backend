using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("Connection")]
public partial class Connection
{
    [Key]
    [Column("id")]
    [StringLength(30)]
    public string Id { get; set; }

    [Column("account_id")]
    public int AccountId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }
}
