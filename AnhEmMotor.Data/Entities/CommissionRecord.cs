using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

[Table("CommissionRecord")]
public class CommissionRecord : BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EmployeeProfileId { get; set; }

    [ForeignKey("EmployeeProfileId")]
    public EmployeeProfile EmployeeProfile { get; set; } = null!;

    [Required]
    public int OutputId { get; set; }

    [ForeignKey("OutputId")]
    public Output Output { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public CommissionStatus Status { get; set; } = CommissionStatus.Pending;

    public DateTime DateEarned { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? PolicySnapshot { get; set; }

    [Column(TypeName = "nvarchar(255)")]
    public string? Note { get; set; }
}

