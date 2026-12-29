using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("LinkedAppConnect")]
public partial class LinkedAppConnect
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// 0: Internal create; 1: External request
    /// </summary>
    [Column("type_create")]
    public short TypeCreate { get; set; }

    [Column("linked_app_id")]
    public int LinkedAppId { get; set; }

    /// <summary>
    /// Token bên nhận liên kết
    /// </summary>
    [Required]
    [Column("token_account")]
    [StringLength(80)]
    public string TokenAccount { get; set; }

    /// <summary>
    /// Mã nông hộ
    /// </summary>
    [Column("code")]
    [StringLength(20)]
    public string Code { get; set; }

    [Column("last_name")]
    [StringLength(50)]
    public string LastName { get; set; }

    [Column("first_name")]
    [StringLength(10)]
    public string FirstName { get; set; }

    [Column("phone")]
    [StringLength(20)]
    public string Phone { get; set; }

    [Column("email")]
    [StringLength(50)]
    public string Email { get; set; }

    [Column("remark")]
    [StringLength(50)]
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
