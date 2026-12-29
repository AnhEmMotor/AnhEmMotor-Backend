using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("AccessFail")]
public partial class AccessFail
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_name")]
    [StringLength(50)]
    public string UserName { get; set; }

    [Column("device_name")]
    [StringLength(50)]
    [Unicode(false)]
    public string DeviceName { get; set; }

    [Column("device_type")]
    [StringLength(50)]
    [Unicode(false)]
    public string DeviceType { get; set; }

    [Column("browser_name")]
    [StringLength(50)]
    [Unicode(false)]
    public string BrowserName { get; set; }

    [Column("user_agent")]
    [StringLength(300)]
    public string UserAgent { get; set; }

    [Column("ip_public")]
    [StringLength(40)]
    [Unicode(false)]
    public string IpPublic { get; set; }

    [Column("system_type")]
    public short SystemType { get; set; }

    [Column("time_active")]
    public short TimeActive { get; set; }

    [Column("timer", TypeName = "datetime")]
    public DateTime Timer { get; set; }
}
