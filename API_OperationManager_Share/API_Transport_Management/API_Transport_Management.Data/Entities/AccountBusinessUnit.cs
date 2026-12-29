using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("AccountBusinessUnit")]
public partial class AccountBusinessUnit
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Tài khoản được phân công.
    /// </summary>
    [Column("account_id")]
    public int AccountId { get; set; }

    /// <summary>
    /// Đơn vị trực thuộc của tài khoản.
    /// </summary>
    [Column("business_unit_id")]
    public int BusinessUnitId { get; set; }

    /// <summary>
    /// Ngày bắt đầu hiệu lực (tính cả ngày này).
    /// </summary>
    [Column("effective_from")]
    public DateOnly EffectiveFrom { get; set; }

    /// <summary>
    /// Ngày hết hiệu lực (tính cả ngày); NULL: chưa chốt.
    /// </summary>
    [Column("effective_to")]
    public DateOnly? EffectiveTo { get; set; }

    [ForeignKey("AccountId")]
    [InverseProperty("AccountBusinessUnits")]
    public virtual Account Account { get; set; }

    [InverseProperty("AccountBusinessUnit")]
    public virtual ICollection<AccountBusinessUnitManagement> AccountBusinessUnitManagements { get; set; } = new List<AccountBusinessUnitManagement>();

    [ForeignKey("BusinessUnitId")]
    [InverseProperty("AccountBusinessUnits")]
    public virtual BusinessUnit BusinessUnit { get; set; }
}
