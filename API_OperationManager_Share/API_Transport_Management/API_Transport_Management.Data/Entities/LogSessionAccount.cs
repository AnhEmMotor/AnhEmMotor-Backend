using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("LogSessionAccount")]
public partial class LogSessionAccount
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("account_id")]
    public int AccountId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }
}
