using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

/// <summary>
/// Danh sách đơn vị quản lý theo phân công tài khoản.
/// </summary>
[Table("AccountBusinessUnitManagement")]
[Index("AccountBusinessUnitId", "BusinessUnitId", Name = "IX_AccountBusinessUnitManagement_AccountBusinessUnitId_BusinessUnitId")]
[Index("BusinessUnitId", Name = "IX_AccountBusinessUnitManagement_BusinessUnitId")]
public partial class AccountBusinessUnitManagement
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Phân công tài khoản vào đơn vị.
    /// </summary>
    [Column("account_business_unit_id")]
    public int AccountBusinessUnitId { get; set; }

    /// <summary>
    /// Đơn vị được quản lý theo phân công.
    /// </summary>
    [Column("business_unit_id")]
    public int BusinessUnitId { get; set; }

    [ForeignKey("AccountBusinessUnitId")]
    [InverseProperty("AccountBusinessUnitManagements")]
    public virtual AccountBusinessUnit AccountBusinessUnit { get; set; }

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("AccountBusinessUnitManagements")]
    public virtual BusinessUnit BusinessUnit { get; set; }
}
