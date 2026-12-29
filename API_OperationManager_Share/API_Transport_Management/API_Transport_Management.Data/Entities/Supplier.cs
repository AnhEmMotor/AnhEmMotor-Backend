using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.Entities;

[Table("Supplier")]
public partial class Supplier
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// ID đối tượng ở hệ thống nguồn.
    /// </summary>
    [Column("external_id")]
    public int? ExternalId { get; set; }

    [Column("ref_code")]
    [StringLength(36)]
    public string RefCode { get; set; }

    [Required]
    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; }

    [Column("name_eng")]
    [StringLength(150)]
    public string NameEng { get; set; }

    [Column("short_name")]
    [StringLength(20)]
    public string ShortName { get; set; }

    [Column("business_number")]
    [StringLength(20)]
    public string BusinessNumber { get; set; }

    [Column("header_full_name")]
    [StringLength(150)]
    public string HeaderFullName { get; set; }

    [Column("description")]
    [StringLength(500)]
    public string Description { get; set; }

    [Column("logo_url")]
    [StringLength(200)]
    public string LogoUrl { get; set; }

    [Column("favicon_url")]
    [StringLength(200)]
    public string FaviconUrl { get; set; }

    /// <summary>
    /// ID địa chỉ.
    /// </summary>
    [Column("address_id")]
    public int? AddressId { get; set; }

    [Column("address")]
    [StringLength(150)]
    public string Address { get; set; }

    [Column("address_eng")]
    [StringLength(150)]
    public string AddressEng { get; set; }

    [Column("country")]
    [StringLength(50)]
    public string Country { get; set; }

    [Column("hotline")]
    [StringLength(20)]
    public string Hotline { get; set; }

    /// <summary>
    /// Chức vụ
    /// </summary>
    [Column("position")]
    [StringLength(50)]
    public string Position { get; set; }

    /// <summary>
    /// Chức vụ
    /// </summary>
    [Column("position_eng")]
    [StringLength(50)]
    public string PositionEng { get; set; }

    /// <summary>
    /// Người đại diện
    /// </summary>
    [Column("representative")]
    [StringLength(50)]
    public string Representative { get; set; }

    /// <summary>
    /// Người đại diện
    /// </summary>
    [Column("representative_eng")]
    [StringLength(50)]
    public string RepresentativeEng { get; set; }

    [Column("fax")]
    [StringLength(20)]
    public string Fax { get; set; }

    [Column("phone")]
    [StringLength(20)]
    public string Phone { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string Email { get; set; }

    [Column("website_url")]
    [StringLength(200)]
    public string WebsiteUrl { get; set; }

    [Column("facebook")]
    [StringLength(200)]
    public string Facebook { get; set; }

    [Column("twitter")]
    [StringLength(200)]
    public string Twitter { get; set; }

    [Column("instagram")]
    [StringLength(200)]
    public string Instagram { get; set; }

    [Column("zalo")]
    [StringLength(200)]
    public string Zalo { get; set; }

    [Column("youtube")]
    [StringLength(200)]
    public string Youtube { get; set; }

    [Column("tiktok_url")]
    [StringLength(200)]
    public string TiktokUrl { get; set; }

    [Column("ministry_industry_trade_url")]
    [StringLength(200)]
    public string MinistryIndustryTradeUrl { get; set; }

    /// <summary>
    /// Ngày cho phép chỉnh sửa dữ liệu nông trường
    /// </summary>
    [Column("time_allow_edit_farm")]
    public int? TimeAllowEditFarm { get; set; }

    /// <summary>
    /// Ngày cho phép chỉnh sửa dữ liệu nhà máy
    /// </summary>
    [Column("time_allow_edit_factory")]
    public int? TimeAllowEditFactory { get; set; }

    /// <summary>
    /// Ngày cho phép chỉnh sửa dữ liệu tiểu điền
    /// </summary>
    [Column("time_allow_edit_small_farm")]
    public int? TimeAllowEditSmallFarm { get; set; }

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
    /// Bật/tắt gửi đồng bộ: 0=Tắt; 1=Bật.
    /// </summary>
    [Column("sync_enabled")]
    public bool SyncEnabled { get; set; }

    /// <summary>
    /// URL gốc API hệ thống nhận đồng bộ.
    /// </summary>
    [Column("sync_base_url")]
    [StringLength(500)]
    public string SyncBaseUrl { get; set; }

    /// <summary>
    /// Tài khoản đăng nhập hệ thống nhận đồng bộ.
    /// </summary>
    [Column("sync_username")]
    [StringLength(100)]
    public string SyncUsername { get; set; }

    /// <summary>
    /// Mật khẩu đồng bộ đã mã hóa.
    /// </summary>
    [Column("sync_password")]
    public string SyncPassword { get; set; }

    [InverseProperty("Supplier")]
    public virtual ICollection<BusinessUnit> BusinessUnits { get; set; } = new List<BusinessUnit>();

    [InverseProperty("Supplier")]
    public virtual ICollection<IntegrationOutbox> IntegrationOutboxes { get; set; } = new List<IntegrationOutbox>();

    [InverseProperty("Supplier")]
    public virtual ICollection<MaintenanceCategory> MaintenanceCategories { get; set; } = new List<MaintenanceCategory>();

    [InverseProperty("Supplier")]
    public virtual ICollection<SupplierConfig> SupplierConfigs { get; set; } = new List<SupplierConfig>();

    [InverseProperty("Supplier")]
    public virtual ICollection<TransportStandardRoute> TransportStandardRoutes { get; set; } = new List<TransportStandardRoute>();

    [InverseProperty("Supplier")]
    public virtual ICollection<TypeLatex> TypeLatexes { get; set; } = new List<TypeLatex>();

    [InverseProperty("Supplier")]
    public virtual ICollection<WeightTicket> WeightTickets { get; set; } = new List<WeightTicket>();
}
