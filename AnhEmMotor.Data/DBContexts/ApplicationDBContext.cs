using Domain.Constants;
using Domain.Entities;
using Domain.Entities.Logistics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Linq;
using System.Linq.Expressions;
using InventoryReceiptStatus = Domain.Entities.InventoryReceiptStatus;
using ProductStatus = Domain.Entities.ProductStatus;
using SupplierStatus = Domain.Entities.SupplierStatus;

namespace Infrastructure.DBContexts;

public class ApplicationDBContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    private readonly IServiceProvider? _serviceProvider;

    public ApplicationDBContext(
        DbContextOptions<ApplicationDBContext> options,
        IServiceProvider? serviceProvider = null): base(options)
    {
        _serviceProvider = serviceProvider;
    }

    protected ApplicationDBContext(DbContextOptions options, IServiceProvider? serviceProvider = null): base(options)
    {
        _serviceProvider = serviceProvider;
    }

    public new DbSet<IdentityUserRole<Guid>> UserRoles => Set<IdentityUserRole<Guid>>();

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<InventoryReceipt> InventoryReceipts { get; set; }

    public virtual DbSet<InventoryReceiptInfo> InventoryReceiptInfos { get; set; }

    public virtual DbSet<InventoryReceiptStatus> InventoryReceiptStatuses { get; set; }

    public virtual DbSet<OptionValue> OptionValues { get; set; }

    public virtual DbSet<Option> Options { get; set; }

    public virtual DbSet<Output> OutputOrders { get; set; }

    public virtual DbSet<OutputInfo> OutputInfos { get; set; }

    public virtual DbSet<OutputStatus> OutputStatuses { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductCollectionPhoto> ProductCollectionPhotos { get; set; }

    public virtual DbSet<ProductStatus> ProductStatuses { get; set; }

    public virtual DbSet<ProductVariant> ProductVariants { get; set; }

    public virtual DbSet<ProductVariantColor> ProductVariantColors { get; set; }

    public virtual DbSet<ProductView> ProductViews { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierContact> SupplierContacts { get; set; }

    public virtual DbSet<Domain.Entities.PartnerType> PartnerTypes { get; set; }

    public virtual DbSet<SupplierStatus> SupplierStatuses { get; set; }

    public virtual DbSet<VariantOptionValue> VariantOptionValues { get; set; }

    public virtual DbSet<ProductCompatibility> ProductCompatibilities { get; set; }

    public virtual DbSet<MediaFile> MediaFiles { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PredefinedOption> PredefinedOptions { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<InventoryTransaction> InventoryTransactions { get; set; }

    public virtual DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

    public virtual DbSet<CustomerContact> CustomerContacts { get; set; }

    public virtual DbSet<CustomerContactReply> CustomerContactReplies { get; set; }

    public virtual DbSet<BookingAppointment> BookingAppointments { get; set; }

    public virtual DbSet<NewsArticle> NewsArticles { get; set; }

    public virtual DbSet<PromotionBanner> PromotionBanners { get; set; }

    public virtual DbSet<ServiceBooking> ServiceBookings { get; set; }

    public virtual DbSet<SupportTicket> SupportTickets { get; set; }

    public virtual DbSet<OrderLogistics> OrderLogistics { get; set; }

    public virtual DbSet<TechnologyCategory> TechnologyCategories { get; set; }

    public virtual DbSet<Technology> Technologies { get; set; }

    public virtual DbSet<TechnologyImage> TechnologyImages { get; set; }

    public virtual DbSet<ProductTechnology> ProductTechnologies { get; set; }

    public virtual DbSet<News> News { get; set; }

    public virtual DbSet<NewsProduct> NewsProducts { get; set; }

    public virtual DbSet<NewsCategory> NewsCategories { get; set; }

    public virtual DbSet<NewsComment> NewsComments { get; set; }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<BannerAuditLog> BannerAuditLogs { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<ContactReply> ContactReplies { get; set; }

    public virtual DbSet<SupportRequest> SupportRequests { get; set; }

    public virtual DbSet<CustomerFeedback> CustomerFeedbacks { get; set; }

    public virtual DbSet<JobApplication> JobApplications { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Shipment> Shipments { get; set; }

    public virtual DbSet<ShipmentItem> ShipmentItems { get; set; }

    public virtual DbSet<ProductCategoryTranslation> ProductCategoryTranslations { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<ServiceCategory> ServiceCategories { get; set; }

    public virtual DbSet<ChatSession> ChatSessions { get; set; }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<ChatRun> ChatRuns { get; set; }

    public virtual DbSet<ChatRunEvent> ChatRunEvents { get; set; }

    public virtual DbSet<ChatFeedback> ChatFeedbacks { get; set; }

    public virtual DbSet<StoreChatSession> StoreChatSessions { get; set; }

    public virtual DbSet<StoreChatMessage> StoreChatMessages { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Lead> Leads { get; set; }

    public virtual DbSet<LeadActivity> LeadActivities { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<VehicleDocument> VehicleDocuments { get; set; }

    public virtual DbSet<EmployeeProfile> EmployeeProfiles { get; set; }

    public virtual DbSet<CommissionPolicy> CommissionPolicies { get; set; }

    public virtual DbSet<CommissionRecord> CommissionRecords { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<KPI> KPIs { get; set; }

    public virtual DbSet<CommissionPolicyAuditLog> CommissionPolicyAuditLogs { get; set; }

    public virtual DbSet<ProductQuotation> ProductQuotations { get; set; }

    public virtual DbSet<PurchaseRequest> PurchaseRequests { get; set; }

    public virtual DbSet<PurchaseRequestItem> PurchaseRequestItems { get; set; }

    public virtual DbSet<InventoryLedger> InventoryLedgers { get; set; }

    public virtual DbSet<SupplierDebt> SupplierDebts { get; set; }

    public virtual DbSet<InventoryOnHand> InventoryOnHands { get; set; }

    public virtual DbSet<SalesContract> SalesContracts { get; set; }

    public virtual DbSet<FinanceContract> FinanceContracts { get; set; }

    public virtual DbSet<SupplierContract> SupplierContracts { get; set; }

    public virtual DbSet<SupplierContractItem> SupplierContractItems { get; set; }

    public virtual DbSet<SupplierContractAuditLog> SupplierContractAuditLogs { get; set; }

    public virtual DbSet<SupplierFinance> SupplierFinances { get; set; }

    public virtual DbSet<SupplierDebtSettlement> SupplierDebtSettlements { get; set; }

    public virtual DbSet<SupplierDebtLog> SupplierDebtLogs { get; set; }

    public virtual DbSet<SupplierDebtLogImage> SupplierDebtLogImages { get; set; }

    public virtual DbSet<InventoryReceiptAuditLog> InventoryReceiptAuditLogs { get; set; }

    public virtual DbSet<Voucher> Vouchers { get; set; }

    public virtual DbSet<VoucherLead> VoucherLeads { get; set; }

    public virtual DbSet<OrderVoucher> OrderVouchers { get; set; }

    public virtual DbSet<InventoryReceiptInfoAuditLog> InventoryReceiptInfoAuditLogs { get; set; }

    public virtual DbSet<VehicleAuditLog> VehicleAuditLogs { get; set; }

    public virtual DbSet<DepositSettingHistory> DepositSettingHistories { get; set; }

    public virtual DbSet<PurchaseRequestAuditLog> PurchaseRequestAuditLogs { get; set; }

    public virtual DbSet<PurchaseRequestItemAuditLog> PurchaseRequestItemAuditLogs { get; set; }

    public virtual DbSet<ParcelDeliveryOrder> ParcelDeliveryOrders { get; set; }

    public virtual DbSet<ParcelDeliveryOrderItem> ParcelDeliveryOrderItems { get; set; }

    public virtual DbSet<CurrentUnreconciledCod> CurrentUnreconciledCods { get; set; }

    public virtual DbSet<CarrierPartner> CarrierPartners { get; set; }

    public virtual DbSet<ReturnRequest> ReturnRequests { get; set; }

    public virtual DbSet<ReturnRequestItem> ReturnRequestItems { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<ConversionTool> ConversionTools { get; set; }

    public virtual DbSet<MaintenanceHistory> MaintenanceHistory { get; set; } = null!;

    public virtual DbSet<WarrantyTerm> WarrantyTerms { get; set; }

    public virtual DbSet<WarrantyClaim> WarrantyClaims { get; set; }

    public virtual DbSet<WarrantyClaimPart> WarrantyClaimParts { get; set; }

    public virtual DbSet<WorkshopPayment> WorkshopPayments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Expense>().Property(e => e.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>().Property(i => i.VehiclePrice).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>().Property(i => i.RegistrationFee).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>().Property(i => i.InsuranceFee).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>().Property(i => i.TotalAmount).HasPrecision(18, 2);
        modelBuilder.Entity<SupplierFinance>().Property(e => e.CurrentDebt).HasPrecision(18, 2);
        modelBuilder.Entity<CurrentUnreconciledCod>().Property(e => e.Value).HasPrecision(18, 2);
        modelBuilder.Entity<ParcelDeliveryOrder>().Property(e => e.CodAmount).HasPrecision(18, 2);
        modelBuilder.Entity<ParcelDeliveryOrder>().Property(e => e.ShippingCost).HasPrecision(18, 2);
        modelBuilder.Entity<ParcelDeliveryOrder>().Property(e => e.RefundAmount).HasPrecision(18, 2);
        modelBuilder.Entity<ParcelDeliveryOrder>().Property(e => e.ReturnShippingCost).HasPrecision(18, 2);
        modelBuilder.Entity<CarrierPartner>().Property(e => e.MaxParcelWeightKg).HasPrecision(18, 2);
        modelBuilder.Entity<Shipment>().Property(e => e.CodAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Shipment>().Property(e => e.ShippingCost).HasPrecision(18, 2);
        modelBuilder.Entity<Shipment>().HasIndex(e => new { e.DeletedAt, e.Status, e.DeliveredAt, e.Type, e.OutputId });
        modelBuilder.Entity<SupplierDebtLog>().Property(l => l.AmountPaid).HasPrecision(18, 2);
        modelBuilder.Entity<SupplierDebtLog>().Property(l => l.RemainingDebt).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(v => v.DiscountValue).HasPrecision(18, 2);
        modelBuilder.Entity<Voucher>().Property(v => v.MaxDiscountAmount).HasPrecision(18, 2);
        modelBuilder.Entity<ParcelDeliveryOrder>()
            .HasMany(p => p.Items)
            .WithOne(i => i.ParcelDeliveryOrder)
            .HasForeignKey(i => i.ParcelDeliveryOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ApplicationUser>().ToTable("Users");
        modelBuilder.Entity<ApplicationRole>().ToTable("Roles");
        modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        modelBuilder.Entity<Permission>().ToTable("Permissions");
        modelBuilder.Entity<RolePermission>().ToTable("RolePermissions");
        if (string.Compare(Database.ProviderName, "Npgsql.EntityFrameworkCore.PostgreSQL") != 0)
        {
            modelBuilder.Entity<ProductCategory>().HasAnnotation("Relational:Collation", "utf8mb4_unicode_ci");
        }
        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<PredefinedOption>().HasIndex(p => p.Key).IsUnique();
        modelBuilder.Entity<Option>()
            .HasOne<PredefinedOption>()
            .WithMany()
            .HasPrincipalKey(p => p.Key)
            .HasForeignKey(o => o.Name)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductCollectionPhoto>()
            .HasOne(p => p.ProductVariant)
            .WithMany(v => v.ProductCollectionPhotos)
            .HasForeignKey(p => p.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<VariantOptionValue>()
            .HasOne(v => v.ProductVariant)
            .WithMany(pv => pv.VariantOptionValues)
            .HasForeignKey(v => v.VariantId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<InventoryTransaction>()
            .HasOne(i => i.ProductVariant)
            .WithMany(v => v.InventoryTransactions)
            .HasForeignKey(i => i.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryTransaction>()
            .HasOne(i => i.PerformedByUser)
            .WithMany(u => u.InventoryTransactions)
            .HasForeignKey(i => i.PerformedBy)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<InventoryTransaction>().HasIndex(i => new { i.ProductVariantId, i.PerformedAt });
        modelBuilder.Entity<OrderStatusHistory>()
            .HasOne(h => h.Output)
            .WithMany(o => o.StatusHistories)
            .HasForeignKey(h => h.OutputId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderStatusHistory>()
            .HasOne(h => h.ChangedByUser)
            .WithMany(u => u.OrderStatusHistories)
            .HasForeignKey(h => h.ChangedBy)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<OrderStatusHistory>().HasIndex(h => new { h.OutputId, h.ChangedAt });
        modelBuilder.Entity<CustomerContact>()
            .HasOne(c => c.ProcessedByUser)
            .WithMany(u => u.ProcessedContacts)
            .HasForeignKey(c => c.ProcessedBy)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<CustomerContact>().HasIndex(c => new { c.Status, c.CreatedAt });
        modelBuilder.Entity<CustomerContactReply>()
            .HasOne(r => r.CustomerContact)
            .WithMany(c => c.Replies)
            .HasForeignKey(r => r.ContactId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<CustomerContactReply>()
            .HasOne(r => r.RepliedByUser)
            .WithMany(u => u.ContactReplies)
            .HasForeignKey(r => r.RepliedBy)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<CustomerContactReply>().HasIndex(r => new { r.ContactId, r.SentAt });
        modelBuilder.Entity<BookingAppointment>()
            .HasOne(b => b.ProductVariant)
            .WithMany(v => v.BookingAppointments)
            .HasForeignKey(b => b.ProductVariantId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<BookingAppointment>()
            .HasOne(b => b.ConfirmedByUser)
            .WithMany(u => u.ConfirmedBookings)
            .HasForeignKey(b => b.ConfirmedBy)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<BookingAppointment>().HasIndex(b => new { b.Status, b.AppointmentAt });
        modelBuilder.Entity<NewsArticle>()
            .HasOne(n => n.Author)
            .WithMany(u => u.AuthoredNewsArticles)
            .HasForeignKey(n => n.AuthorId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<NewsArticle>()
            .HasOne(n => n.PublishedByUser)
            .WithMany(u => u.PublishedNewsArticles)
            .HasForeignKey(n => n.PublishedBy)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<NewsArticle>().HasIndex(n => n.Slug).IsUnique();
        modelBuilder.Entity<NewsArticle>().HasIndex(n => new { n.Status, n.PublishedAt });
        modelBuilder.Entity<PromotionBanner>()
            .HasOne(b => b.CreatedByUser)
            .WithMany(u => u.CreatedBanners)
            .HasForeignKey(b => b.CreatedBy)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<PromotionBanner>()
            .HasOne(b => b.UpdatedByUser)
            .WithMany(u => u.UpdatedBanners)
            .HasForeignKey(b => b.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PromotionBanner>().HasIndex(b => new { b.IsEnabled, b.StartDate, b.EndDate });
        modelBuilder.Entity<Vehicle>(
            entity =>
            {
                entity.HasOne(v => v.User).WithMany().HasForeignKey(v => v.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(v => v.Product)
                    .WithMany()
                    .HasForeignKey(v => v.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        modelBuilder.Entity<ServiceBooking>(
            entity =>
            {
                entity.HasOne(b => b.Vehicle)
                    .WithMany()
                    .HasForeignKey(b => b.VehicleId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(b => b.Technician)
                    .WithMany()
                    .HasForeignKey(b => b.TechnicianId)
                    .OnDelete(DeleteBehavior.SetNull);
                entity.Property(b => b.Status).HasConversion<string>();
            });
        modelBuilder.Entity<SupportTicket>(
            entity =>
            {
                entity.HasOne(t => t.Customer)
                    .WithMany()
                    .HasForeignKey(t => t.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(t => t.AssignedAdmin)
                    .WithMany()
                    .HasForeignKey(t => t.AssignedAdminId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        modelBuilder.Entity<SupportRequest>(
            entity =>
            {
                entity.HasOne(sr => sr.AssignedUser)
                    .WithMany()
                    .HasForeignKey(sr => sr.AssignedUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        modelBuilder.Entity<ProductVariantColor>()
            .HasOne(pvc => pvc.ProductVariant)
            .WithMany(pv => pv.ProductVariantColors)
            .HasForeignKey(pvc => pvc.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProductTechnology>().HasKey(pt => pt.Id);
        modelBuilder.Entity<ProductTechnology>()
            .HasIndex(pt => new { pt.ProductId, pt.TechnologyId })
            .IsUnique();
        modelBuilder.Entity<ProductStatus>().HasKey(ps => ps.Key);
        modelBuilder.Entity<ProductStatus>()
            .HasData(new ProductStatus { Key = "for-sale" }, new ProductStatus { Key = "out-of-business" });
        modelBuilder.Entity<InventoryReceiptStatus>().HasKey(ins => ins.Key);
        modelBuilder.Entity<Domain.Entities.PartnerType>().HasKey(pt => pt.Key);
        modelBuilder.Entity<Domain.Entities.PartnerType>()
            .HasData(
                new Domain.Entities.PartnerType { Key = Domain.Constants.PartnerType.Supplier },
                new Domain.Entities.PartnerType { Key = Domain.Constants.PartnerType.Financial },
                new Domain.Entities.PartnerType { Key = Domain.Constants.PartnerType.Insurance });
        modelBuilder.Entity<OutputStatus>().HasKey(ous => ous.Key);
        modelBuilder.Entity<Output>()
            .HasOne(o => o.Lead)
            .WithMany()
            .HasForeignKey(o => o.LeadId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductTechnology>()
            .HasOne(pt => pt.Product)
            .WithMany(p => p.ProductTechnologies)
            .HasForeignKey(pt => pt.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProductTechnology>()
            .HasOne(pt => pt.Technology)
            .WithMany(t => t.ProductTechnologies)
            .HasForeignKey(pt => pt.TechnologyId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProductCompatibility>()
            .HasOne(pc => pc.BaseProduct)
            .WithMany(p => p.CompatibleWith)
            .HasForeignKey(pc => pc.BaseProductId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProductCompatibility>()
            .HasOne(pc => pc.CompatibleVehicleModel)
            .WithMany(p => p.SupportedBy)
            .HasForeignKey(pc => pc.CompatibleVehicleModelId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<News>()
            .HasOne(n => n.Category)
            .WithMany(c => c.News)
            .HasForeignKey(n => n.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<News>()
            .HasOne(n => n.Author)
            .WithMany()
            .HasForeignKey(n => n.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<NewsComment>()
            .HasOne(nc => nc.News)
            .WithMany(n => n.Comments)
            .HasForeignKey(nc => nc.NewsId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<NewsComment>()
            .HasOne(nc => nc.User)
            .WithMany()
            .HasForeignKey(nc => nc.UserId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<VehicleDocument>()
            .HasOne(vd => vd.Vehicle)
            .WithMany(v => v.Documents)
            .HasForeignKey(vd => vd.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.InventoryReceiptInfo)
            .WithMany(ii => ii.Vehicles)
            .HasForeignKey(v => v.InventoryReceiptInfoId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.OutputInfo)
            .WithMany(oi => oi.Vehicles)
            .HasForeignKey(v => v.OutputInfoId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.ProductVariant)
            .WithMany()
            .HasForeignKey(v => v.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.ProductVariantColor)
            .WithMany()
            .HasForeignKey(v => v.ProductVariantColorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WarrantyClaim>()
            .HasOne(wc => wc.Vehicle)
            .WithMany()
            .HasForeignKey(wc => wc.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<WarrantyClaimPart>()
            .HasOne(x => x.WarrantyClaim)
            .WithMany(wc => wc.WarrantyClaimParts)
            .HasForeignKey(x => x.WarrantyClaimId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<WarrantyClaim>().Property(e => e.TotalPartsCost).HasPrecision(18, 2);
        modelBuilder.Entity<WarrantyClaim>().Property(e => e.TotalLaborCost).HasPrecision(18, 2);
        modelBuilder.Entity<WarrantyClaimPart>().Property(e => e.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<MaintenanceHistory>()
            .HasOne<Vehicle>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MaintenanceHistory>()
            .HasOne<EmployeeProfile>()
            .WithMany()
            .HasForeignKey(x => x.TechnicianId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<MaintenanceHistory>().Property(e => e.PartsCost).HasPrecision(18, 2);
        modelBuilder.Entity<MaintenanceHistory>().Property(e => e.LaborCost).HasPrecision(18, 2);
        modelBuilder.Entity<MaintenanceHistory>().Property(e => e.TotalCost).HasPrecision(18, 2);
        modelBuilder.Entity<WorkshopPayment>().Property(p => p.SubTotal).HasPrecision(18, 2);
        modelBuilder.Entity<WorkshopPayment>().Property(p => p.DiscountAmount).HasPrecision(18, 2);
        modelBuilder.Entity<WorkshopPayment>().Property(p => p.TotalAmount).HasPrecision(18, 2);
        modelBuilder.Entity<InventoryReceiptInfo>()
            .HasOne(ii => ii.PurchaseRequestItem)
            .WithMany(pri => pri.InventoryReceiptInfos)
            .HasForeignKey(ii => ii.PurchaseRequestItemId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OutputInfo>()
            .HasOne(oi => oi.ProductVariantColor)
            .WithMany()
            .HasForeignKey(oi => oi.ProductVariantColorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductQuotation>()
            .HasOne(oi => oi.ProductVariant)
            .WithMany()
            .HasForeignKey(oi => oi.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductQuotation>()
            .HasOne(oi => oi.ProductVariantColor)
            .WithMany()
            .HasForeignKey(oi => oi.ProductVariantColorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PurchaseRequest>()
            .Property(p => p.Status)
            .HasConversion(
                v => ConvertPurchaseRequestStatusToDb(v),
                v => ConvertPurchaseRequestStatusFromDb(v));
        modelBuilder.Entity<PurchaseRequestItem>()
            .HasOne(oi => oi.PurchaseRequest)
            .WithMany(q => q.PurchaseRequestItems)
            .HasForeignKey(oi => oi.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(false);
        modelBuilder.Entity<PurchaseRequestItem>()
            .HasOne(oi => oi.ProductVariant)
            .WithMany()
            .HasForeignKey(oi => oi.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
        modelBuilder.Entity<PurchaseRequestItem>()
            .HasOne(oi => oi.ProductVariantColor)
            .WithMany()
            .HasForeignKey(oi => oi.ProductVariantColorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryReceipt>()
            .HasOne(oi => oi.PurchaseRequest)
            .WithMany()
            .HasForeignKey(oi => oi.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SupplierDebt>()
            .HasOne(sd => sd.InventoryReceipt)
            .WithMany(ir => ir.SupplierDebts)
            .HasForeignKey(sd => sd.InventoryReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<SupplierDebt>()
            .HasOne(sd => sd.Supplier)
            .WithMany(s => s.SupplierDebts)
            .HasForeignKey(sd => sd.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryReceiptInfo>()
            .HasOne(ii => ii.InventoryReceipt)
            .WithMany(ir => ir.InventoryReceiptInfos)
            .HasForeignKey(ii => ii.InventoryReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<InventoryLedger>()
            .HasOne(il => il.ProductVariant)
            .WithMany()
            .HasForeignKey(il => il.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryLedger>()
            .HasOne(il => il.ProductVariantColor)
            .WithMany()
            .HasForeignKey(il => il.ProductVariantColorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryOnHand>()
            .HasOne(i => i.ProductVariant)
            .WithMany()
            .HasForeignKey(i => i.ProductVariantId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryOnHand>()
            .HasOne(i => i.ProductVariantColor)
            .WithMany()
            .HasForeignKey(i => i.ProductVariantColorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InventoryOnHand>()
            .HasIndex(i => new { i.ProductVariantId, i.ProductVariantColorId, i.Month, i.Year })
            .IsUnique();
        modelBuilder.Entity<InventoryOnHand>().HasIndex(i => i.ProductVariantId);
        var isNotSqlServer = string.Compare(Database.ProviderName, "Microsoft.EntityFrameworkCore.SqlServer") != 0;
        var isPostgres = string.Compare(Database.ProviderName, "Npgsql.EntityFrameworkCore.PostgreSQL") == 0;
        if (isNotSqlServer)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();
                if (string.Compare(tableName, "Roles") == 0)
                {
                    var index = entityType.GetIndexes()
                        .FirstOrDefault(i => string.Compare(i.GetDatabaseName(), "RoleNameIndex") == 0);
                    index?.SetFilter(null);
                }
                if (string.Compare(tableName, "Users") == 0)
                {
                    var index = entityType.GetIndexes()
                        .FirstOrDefault(i => string.Compare(i.GetDatabaseName(), "UserNameIndex") == 0);
                    index?.SetFilter(null);
                }
                foreach (var property in entityType.GetProperties())
                {
                    var columnType = property.GetColumnType();
                    if (columnType is not null &&
                        (columnType.Contains("nvarchar", StringComparison.OrdinalIgnoreCase) ||
                            columnType.Contains("uniqueidentifier", StringComparison.OrdinalIgnoreCase) ||
                            columnType.Contains("datetimeoffset", StringComparison.OrdinalIgnoreCase) ||
                            columnType.Contains("rowversion", StringComparison.OrdinalIgnoreCase) ||
                            columnType.Contains("bit", StringComparison.OrdinalIgnoreCase)))
                    {
                        property.SetColumnType(null);
                    }
                    if (isPostgres &&
                        (property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?)))
                    {
                        property.SetValueConverter(
                            new ValueConverter<DateTimeOffset, DateTimeOffset>(v => v.ToUniversalTime(), v => v));
                    }
                    if (!isPostgres &&
                        (property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?)))
                    {
                        property.SetValueConverter(typeof(DateTimeOffsetToBinaryConverter));
                    }
                }
            }
        }
        modelBuilder.Entity<Voucher>().HasIndex(v => v.Code).IsUnique();
        modelBuilder.Entity<VoucherLead>().HasKey(vl => new { vl.VoucherId, vl.LeadId });
        modelBuilder.Entity<VoucherLead>()
            .HasOne(vl => vl.Voucher)
            .WithMany(v => v.VoucherLeads)
            .HasForeignKey(vl => vl.VoucherId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<VoucherLead>()
            .HasOne(vl => vl.Lead)
            .WithMany()
            .HasForeignKey(vl => vl.LeadId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<VoucherLead>()
            .HasQueryFilter(vl => vl.Lead.DeletedAt == null && vl.Voucher.DeletedAt == null);
        modelBuilder.Entity<OrderVoucher>()
            .HasOne(ov => ov.Output)
            .WithMany(o => o.OrderVouchers)
            .HasForeignKey(ov => ov.OutputId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderVoucher>().HasQueryFilter(ov => ov.Output!.DeletedAt == null);
        modelBuilder.Entity<ChatSession>().HasIndex(c => c.UserId);
        modelBuilder.Entity<ChatSession>().HasIndex(c => c.UpdatedAt);
        modelBuilder.Entity<ChatMessage>().HasIndex(c => c.SessionId);
        modelBuilder.Entity<ChatMessage>().HasIndex(c => c.CreatedAt);
        modelBuilder.Entity<ChatRun>().HasIndex(r => new { r.SessionId, r.Status });
        modelBuilder.Entity<ChatRun>()
            .HasOne(r => r.Session)
            .WithMany()
            .HasForeignKey(r => r.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ChatRunEvent>().HasIndex(e => new { e.RunId, e.Seq }).IsUnique();
        modelBuilder.Entity<ChatRunEvent>()
            .HasOne(e => e.Run)
            .WithMany(r => r.Events)
            .HasForeignKey(e => e.RunId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ChatRunEvent>().HasQueryFilter(e => e.Run!.DeletedAt == null);
        modelBuilder.Entity<ChatFeedback>().HasIndex(f => f.ChatRunId);
        modelBuilder.Entity<ChatFeedback>()
            .HasOne(f => f.ChatRun)
            .WithMany()
            .HasForeignKey(f => f.ChatRunId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ChatFeedback>()
            .HasOne(f => f.ReportedByUser)
            .WithMany()
            .HasForeignKey(f => f.ReportedBy)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StoreChatSession>().HasIndex(s => s.VisitorKey).IsUnique();
        modelBuilder.Entity<StoreChatSession>().HasIndex(s => s.Mode);
        modelBuilder.Entity<ProductView>().HasIndex(v => v.ProductId);
        modelBuilder.Entity<ProductView>().HasIndex(v => new { v.CustomerUserId, v.CreatedAt });
        modelBuilder.Entity<ProductView>().HasIndex(v => new { v.VisitorKey, v.CreatedAt });
        modelBuilder.Entity<StoreChatMessage>().HasIndex(m => m.SessionId);
        modelBuilder.Entity<StoreChatMessage>()
            .HasOne(m => m.Session)
            .WithMany(s => s.Messages)
            .HasForeignKey(m => m.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        // Performance indexes for soft-delete, reporting, and high-traffic lookups
        modelBuilder.Entity<Output>().HasIndex(o => new { o.DeletedAt, o.CreatedAt });
        modelBuilder.Entity<InventoryLedger>().HasIndex(l => new { l.TransactionDate, l.Id });
        modelBuilder.Entity<InventoryLedger>().HasIndex(l => new { l.ProductVariantId, l.ProductVariantColorId, l.Id });
        modelBuilder.Entity<MaintenanceHistory>().HasIndex(m => new { m.DeletedAt, m.CreatedAt, m.TotalCost });
        modelBuilder.Entity<ServiceBooking>().HasIndex(b => new { b.DeletedAt, b.Status, b.CreatedAt });
        modelBuilder.Entity<ServiceBooking>().HasIndex(b => new { b.DeletedAt, b.Status, b.ScheduledDate });
        modelBuilder.Entity<WorkshopPayment>().HasIndex(w => new { w.DeletedAt, w.CreatedAt });
        modelBuilder.Entity<WarrantyClaim>().HasIndex(w => new { w.DeletedAt, w.CreatedAt });
        modelBuilder.Entity<WarrantyClaim>().HasIndex(w => new { w.DeletedAt, w.Status });
        modelBuilder.Entity<Vehicle>().HasIndex(v => new { v.DeletedAt, v.PurchaseDate });
        modelBuilder.Entity<Vehicle>().HasIndex(v => v.LicensePlate);
        modelBuilder.Entity<Vehicle>().HasIndex(v => v.VinNumber);
        modelBuilder.Entity<ProductVariant>().HasIndex(pv => pv.UrlSlug);
        modelBuilder.Entity<ProductVariant>().HasIndex(pv => pv.SKU);
        modelBuilder.Entity<CustomerFeedback>().HasIndex(f => new { f.DeletedAt, f.CreatedAt });
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var deletedAtProperty = Expression.Property(parameter, nameof(BaseEntity.DeletedAt));
                var nullConstant = Expression.Constant(null, typeof(DateTimeOffset?));
                var body = Expression.Equal(deletedAtProperty, nullConstant);
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(body, parameter));
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<DateTime>()
            .HaveConversion<DateTimeUtcConverter>();

        configurationBuilder.Properties<DateTime?>()
            .HaveConversion<NullableDateTimeUtcConverter>();
    }

    private class DateTimeUtcConverter() : ValueConverter<DateTime, DateTime>(
        v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    private class NullableDateTimeUtcConverter() : ValueConverter<DateTime?, DateTime?>(
        v => !v.HasValue ? v : (v.Value.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)),
        v => !v.HasValue ? v : DateTime.SpecifyKind(v.Value, DateTimeKind.Utc));

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAt == null)
                    {
                        entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
                    }
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.DeletedAt = DateTimeOffset.UtcNow;
                    break;
            }
        }
        try
        {
            var result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return result;
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            throw;
        }
    }

    public IQueryable<T> All<T>() where T : class => Set<T>().IgnoreQueryFilters();

    public IQueryable<T> DeletedOnly<T>() where T : BaseEntity => All<T>().Where(e => e.DeletedAt != null);

    public void Restore(BaseEntity entity)
    {
        entity.DeletedAt = null;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        Entry(entity).State = EntityState.Modified;
    }

    public void SoftDeleteUsingSetColumn<T>(T entity) where T : BaseEntity
    {
        entity.DeletedAt = DateTimeOffset.UtcNow;
        Entry(entity).State = EntityState.Modified;
    }

    public void RestoreDeleteUsingSetColumn<T>(T entity) where T : BaseEntity
    {
        entity.DeletedAt = null;
        Entry(entity).State = EntityState.Modified;
    }

    public void SoftDeleteUsingSetColumnRange<T>(IEnumerable<T> entities) where T : BaseEntity
    {
        foreach (var entity in entities)
        {
            entity.DeletedAt = DateTimeOffset.UtcNow;
            Entry(entity).State = EntityState.Modified;
        }
    }

    public void RestoreDeleteUsingSetColumnRange<T>(IEnumerable<T> entities) where T : BaseEntity
    {
        foreach (var entity in entities)
        {
            entity.DeletedAt = null;
            Entry(entity).State = EntityState.Modified;
        }
    }

    public IQueryable<T> GetQuery<T>(DataFetchMode mode) where T : BaseEntity
    {
        return mode switch
        {
            DataFetchMode.ActiveOnly => Set<T>(),
            DataFetchMode.DeletedOnly => DeletedOnly<T>(),
            DataFetchMode.All => All<T>(),
            _ => Set<T>()
        };
    }

    private static string ConvertPurchaseRequestStatusToDb(short status) => status switch
    {
        0 => "draft",
        1 => "sent",
        2 => "approve",
        3 => "reject",
        _ => status.ToString()
    };

    private static short ConvertPurchaseRequestStatusFromDb(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return 0;
        return status.Trim().ToLowerInvariant() switch
        {
            "draft" => 0,
            "sent" => 1,
            "approve" => 2,
            "approved" => 2,
            "reject" => 3,
            "rejected" => 3,
            _ => short.TryParse(status, out short parsed) ? parsed : (short)0
        };
    }
}
