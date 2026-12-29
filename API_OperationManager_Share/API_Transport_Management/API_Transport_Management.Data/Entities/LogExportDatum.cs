using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

public partial class LogExportDatum
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// 0: Thống kê khảo sát; 1: Thống kê nông hộ; 2: Dữ liệu địa chính; 3: Export data; 4: Tài khoản; 5: Khảo sát | Thống kê
    /// </summary>
    [Column("type")]
    public short Type { get; set; }

    [Column("remark")]
    [StringLength(150)]
    public string Remark { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("created_by")]
    public int CreatedBy { get; set; }
}
