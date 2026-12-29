using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("Address")]
public partial class Address
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("address_text")]
    [StringLength(100)]
    public string AddressText { get; set; }

    [Column("country_id")]
    public int? CountryId { get; set; }

    [Column("province_id")]
    public int? ProvinceId { get; set; }

    [Column("district_id")]
    public int? DistrictId { get; set; }

    [Column("ward_id")]
    public int? WardId { get; set; }

    [Column("town_id")]
    public int? TownId { get; set; }

    [Column("status")]
    public short Status { get; set; }

    [Column("latitude")]
    public double? Latitude { get; set; }

    [Column("longitude")]
    public double? Longitude { get; set; }
}
