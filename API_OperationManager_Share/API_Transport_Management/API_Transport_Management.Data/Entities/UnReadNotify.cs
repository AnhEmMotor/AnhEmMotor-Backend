using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("UnReadNotify")]
public partial class UnReadNotify
{
    [Key]
    [Column("account_id")]
    public int AccountId { get; set; }

    [Column("count_unread")]
    public int CountUnread { get; set; }
}
