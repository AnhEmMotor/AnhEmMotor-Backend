using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("Account")]
public partial class Account
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// ID đối tượng ở hệ thống nguồn.
    /// </summary>
    [Column("external_id")]
    public int? ExternalId { get; set; }

    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Required]
    [Column("user_name")]
    [StringLength(50)]
    public string UserName { get; set; }

    [Required]
    [Column("first_name")]
    [StringLength(10)]
    public string FirstName { get; set; }

    [Required]
    [Column("last_name")]
    [StringLength(50)]
    public string LastName { get; set; }

    [Required]
    [Column("password")]
    [StringLength(100)]
    public string Password { get; set; }

    /// <summary>
    /// ADM: Admin; CUS: Customer
    /// </summary>
    [Column("account_type")]
    [StringLength(50)]
    public string AccountType { get; set; }

    /// <summary>
    /// Địa chỉ dạng văn bản.
    /// </summary>
    [Column("address_text")]
    [StringLength(255)]
    public string AddressText { get; set; }

    /// <summary>
    /// ID địa chỉ.
    /// </summary>
    [Column("address_id")]
    public int? AddressId { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; }

    [Required]
    [Column("phone")]
    [StringLength(50)]
    public string Phone { get; set; }

    /// <summary>
    /// -1: Deleted; 0: Lock; 1: Active; 2: Wait Approval
    /// </summary>
    [Column("status")]
    public short Status { get; set; }

    [Column("is_driver")]
    public bool IsDriver { get; set; }

    /// <summary>
    /// Loại đối tượng ở hệ thống nguồn.
    /// </summary>
    [Column("external_type")]
    [StringLength(128)]
    public string ExternalType { get; set; }

    [InverseProperty("Account")]
    public virtual ICollection<AccountAction> AccountActions { get; set; } = new List<AccountAction>();

    [InverseProperty("Account")]
    public virtual ICollection<AccountBusinessUnit> AccountBusinessUnits { get; set; } = new List<AccountBusinessUnit>();

    [InverseProperty("Account")]
    public virtual AccountDetail AccountDetail { get; set; }

    [InverseProperty("Account")]
    public virtual ICollection<GroupPermitAccount> GroupPermitAccounts { get; set; } = new List<GroupPermitAccount>();

    [InverseProperty("Driver")]
    public virtual ICollection<TransportVehicleTrip> TransportVehicleTrips { get; set; } = new List<TransportVehicleTrip>();

    [InverseProperty("Driver")]
    public virtual ICollection<TransportVehicle> TransportVehicles { get; set; } = new List<TransportVehicle>();

    [InverseProperty("HandoverDriver")]
    public virtual ICollection<VehicleHandover> VehicleHandoverHandoverDrivers { get; set; } = new List<VehicleHandover>();

    [InverseProperty("ReceivedDriver")]
    public virtual ICollection<VehicleHandover> VehicleHandoverReceivedDrivers { get; set; } = new List<VehicleHandover>();
}
