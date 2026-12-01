using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

[Table("CommissionPolicyAuditLog")]
public class CommissionPolicyAuditLog : BaseEntity
{
    [Key]
    public int Id { get; set; }

    public int PolicyId { get; set; }

    [ForeignKey("PolicyId")]
    public CommissionPolicy Policy { get; set; } = null!;

    [Column(TypeName = "nvarchar(20)")]
    public string Action { get; set; } = "Updated";

    [Column(TypeName = "nvarchar(200)")]
    public string ChangedByName { get; set; } = string.Empty;

    public Guid ChangedByUserId { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? OldValueSnapshot { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? NewValueSnapshot { get; set; }

    [Column(TypeName = "nvarchar(500)")]
    public string? Description { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
