using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("LinkedApp")]
public partial class LinkedApp
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

    [Required]
    [Column("name_slug")]
    [StringLength(150)]
    public string NameSlug { get; set; }

    [Required]
    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    [Required]
    [Column("token")]
    [StringLength(80)]
    public string Token { get; set; }

    [Column("api_uri")]
    [StringLength(50)]
    public string ApiUri { get; set; }

    [Column("webhook_url")]
    [StringLength(50)]
    public string WebhookUrl { get; set; }

    [Column("logo_url")]
    [StringLength(150)]
    public string LogoUrl { get; set; }

    [Column("phone")]
    [StringLength(20)]
    public string Phone { get; set; }

    [Column("email")]
    [StringLength(50)]
    public string Email { get; set; }

    [Column("address")]
    [StringLength(150)]
    public string Address { get; set; }

    /// <summary>
    /// Website
    /// </summary>
    [Column("site_url")]
    [StringLength(100)]
    public string SiteUrl { get; set; }

    /// <summary>
    /// Link điều khoản liên kết
    /// </summary>
    [Column("policy_link")]
    [StringLength(150)]
    public string PolicyLink { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

    [Column("status")]
    public short Status { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public int? UpdatedBy { get; set; }
}
