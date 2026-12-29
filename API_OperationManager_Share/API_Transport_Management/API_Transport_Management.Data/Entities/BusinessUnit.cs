using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("BusinessUnit")]
[Index("SupplierId", "Type", "ExternalId", Name = "IX_BusinessUnit_SupplierId_Type_ExternalId")]
public partial class BusinessUnit
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Doanh nghiệp chủ quản.
    /// </summary>
    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

    /// <summary>
    /// Tên đơn vị dạng slug.
    /// </summary>
    [Required]
    [Column("name_slug")]
    [StringLength(150)]
    public string NameSlug { get; set; }

    [Column("short_name")]
    [StringLength(20)]
    public string ShortName { get; set; }

    /// <summary>
    /// 1: Nhà máy; 2: Nông trường; 3: Phòng ban.
    /// </summary>
    [Column("type")]
    public int Type { get; set; }

    [Column("address_text")]
    [StringLength(255)]
    public string AddressText { get; set; }

    /// <summary>
    /// Vĩ độ điểm đại diện của đơn vị.
    /// </summary>
    [Column("latitude")]
    public double? Latitude { get; set; }

    /// <summary>
    /// Kinh độ điểm đại diện của đơn vị.
    /// </summary>
    [Column("longitude")]
    public double? Longitude { get; set; }

    /// <summary>
    /// Ranh giới địa lý của đơn vị.
    /// </summary>
    [Column("polygon")]
    public string Polygon { get; set; }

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

    /// <summary>
    /// ID đơn vị ở hệ thống nguồn.
    /// </summary>
    [Column("external_id")]
    public int? ExternalId { get; set; }

    /// <summary>
    /// Loại đối tượng đơn vị ở hệ thống nguồn.
    /// </summary>
    [Column("external_type")]
    [StringLength(128)]
    public string ExternalType { get; set; }

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<AccountBusinessUnitManagement> AccountBusinessUnitManagements { get; set; } = new List<AccountBusinessUnitManagement>();

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<AccountBusinessUnit> AccountBusinessUnits { get; set; } = new List<AccountBusinessUnit>();

    [ForeignKey("SupplierId")]
    [InverseProperty("BusinessUnits")]
    public virtual Supplier Supplier { get; set; }

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<TransportLocation> TransportLocations { get; set; } = new List<TransportLocation>();

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<TransportRequest> TransportRequests { get; set; } = new List<TransportRequest>();

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<TransportVehicleTrip> TransportVehicleTrips { get; set; } = new List<TransportVehicleTrip>();

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<TransportVehicle> TransportVehicles { get; set; } = new List<TransportVehicle>();

    [InverseProperty("BusinessUnit")]
    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();

    [InverseProperty("Borrower")]
    public virtual ICollection<VehicleBorrowing> VehicleBorrowingBorrowers { get; set; } = new List<VehicleBorrowing>();

    [InverseProperty("Lender")]
    public virtual ICollection<VehicleBorrowing> VehicleBorrowingLenders { get; set; } = new List<VehicleBorrowing>();

    [InverseProperty("HandoverUnit")]
    public virtual ICollection<VehicleHandover> VehicleHandoverHandoverUnits { get; set; } = new List<VehicleHandover>();

    [InverseProperty("ReceivedUnit")]
    public virtual ICollection<VehicleHandover> VehicleHandoverReceivedUnits { get; set; } = new List<VehicleHandover>();
}
