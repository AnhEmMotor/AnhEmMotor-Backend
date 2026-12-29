using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Entities
{
    [Table("Supplier")]
    public class Supplier : BaseEntity
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name", TypeName = "nvarchar(100)")]
        public string? Name { get; set; }

        [Column("Phone", TypeName = "nvarchar(15)")]
        public string? Phone { get; set; }

        [Column("Email", TypeName = "nvarchar(50)")]
        public string? Email { get; set; }

        [Column("Status")]
        public short Status { get; set; } = (short)EN_Supplier_Status.Active;

        [Column("Notes", TypeName = "nvarchar(MAX)")]
        public string? Notes { get; set; }

        [Column("Address", TypeName = "nvarchar(255)")]
        public string? Address { get; set; }

        [Column("TaxIdentificationNumber", TypeName = "varchar(20)")]
        public string? TaxIdentificationNumber { get; set; }

        [Column("PartnerTypeId", TypeName = "nvarchar(50)")]
        [ForeignKey("PartnerType")]
        public string? PartnerTypeId { get; set; }

        public PartnerType? PartnerType { get; set; }

        public ICollection<SupplierContact> SupplierContacts { get; set; } = [];

        public ICollection<SupplierDebt> SupplierDebts { get; set; } = [];
    }
}
