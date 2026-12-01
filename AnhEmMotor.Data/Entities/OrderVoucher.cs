using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class OrderVoucher : BaseEntity
{
    public int Id { get; set; }

    public int VoucherId { get; set; }

    public virtual Voucher Voucher { get; set; } = null!;

    public int OutputId { get; set; }

    public virtual Output? Output { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountApplied { get; set; }

    public DateTimeOffset AppliedAt { get; set; } = DateTimeOffset.UtcNow;

    public string AppliedBy { get; set; } = string.Empty;
}
