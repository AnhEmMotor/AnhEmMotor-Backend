using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("VertifyPhone")]
public partial class VertifyPhone
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("active_id")]
    public int ActiveId { get; set; }

    [Column("active_code")]
    [StringLength(20)]
    public string ActiveCode { get; set; }

    [Column("times_limit_fail")]
    public int TimesLimitFail { get; set; }

    [Column("times_fail")]
    public int TimesFail { get; set; }

    [Column("phone_number")]
    [StringLength(50)]
    public string PhoneNumber { get; set; }

    [Column("status")]
    public short? Status { get; set; }

    /// <summary>
    /// 0: SMS; 1: Email
    /// </summary>
    [Column("vertify_type")]
    public int VertifyType { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }

    [Column("timer", TypeName = "datetime")]
    public DateTime Timer { get; set; }
}
