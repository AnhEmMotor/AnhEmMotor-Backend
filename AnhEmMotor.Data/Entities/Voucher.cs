using Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Voucher : BaseEntity
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public VoucherApplyFor ApplyFor { get; set; }

    public VoucherChannel Channel { get; set; }

    public VoucherType Type { get; set; }

    public DiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public decimal? MaxDiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MinOrderValue { get; set; } = 0;

    public int UsageLimitPerUser { get; set; } = 1;

    public int TotalUsageLimit { get; set; } = 0;

    public int UsedCount { get; set; } = 0;

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public virtual ICollection<VoucherLead> VoucherLeads { get; set; } = new List<VoucherLead>();

    public virtual ICollection<OrderVoucher> OrderVouchers { get; set; } = new List<OrderVoucher>();
}
