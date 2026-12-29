using System;
using System.Collections.Generic;
using API_Transport_Management.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_Transport_Management.Data.EF;

public partial class MainDbContext : DbContext
{
    public MainDbContext()
    {
    }

    public MainDbContext(DbContextOptions<MainDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccessFail> AccessFails { get; set; }

    public virtual DbSet<AccessLog> AccessLogs { get; set; }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountAction> AccountActions { get; set; }

    public virtual DbSet<AccountBusinessUnit> AccountBusinessUnits { get; set; }

    public virtual DbSet<AccountBusinessUnitManagement> AccountBusinessUnitManagements { get; set; }

    public virtual DbSet<AccountDetail> AccountDetails { get; set; }

    public virtual DbSet<Action> Actions { get; set; }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<BusinessUnit> BusinessUnits { get; set; }

    public virtual DbSet<Connection> Connections { get; set; }

    public virtual DbSet<Controller> Controllers { get; set; }

    public virtual DbSet<Function> Functions { get; set; }

    public virtual DbSet<GroupPermit> GroupPermits { get; set; }

    public virtual DbSet<GroupPermitAccount> GroupPermitAccounts { get; set; }

    public virtual DbSet<GroupPermitAction> GroupPermitActions { get; set; }

    public virtual DbSet<Image> Images { get; set; }

    public virtual DbSet<IntegrationOutbox> IntegrationOutboxes { get; set; }

    public virtual DbSet<LinkedApp> LinkedApps { get; set; }

    public virtual DbSet<LinkedAppConnect> LinkedAppConnects { get; set; }

    public virtual DbSet<LogExportDatum> LogExportData { get; set; }

    public virtual DbSet<LogSessionAccount> LogSessionAccounts { get; set; }

    public virtual DbSet<MaintenanceCategory> MaintenanceCategories { get; set; }

    public virtual DbSet<ManagedAccount> ManagedAccounts { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierConfig> SupplierConfigs { get; set; }

    public virtual DbSet<TransportIncidentReport> TransportIncidentReports { get; set; }

    public virtual DbSet<TransportLocation> TransportLocations { get; set; }

    public virtual DbSet<TransportRequest> TransportRequests { get; set; }

    public virtual DbSet<TransportRequestTrip> TransportRequestTrips { get; set; }

    public virtual DbSet<TransportRouteLocation> TransportRouteLocations { get; set; }

    public virtual DbSet<TransportStandardRoute> TransportStandardRoutes { get; set; }

    public virtual DbSet<TransportTripLocation> TransportTripLocations { get; set; }

    public virtual DbSet<TransportVehicle> TransportVehicles { get; set; }

    public virtual DbSet<TransportVehicleTrip> TransportVehicleTrips { get; set; }

    public virtual DbSet<TransportVehicleTripExpense> TransportVehicleTripExpenses { get; set; }

    public virtual DbSet<TransportVehicleTripLocation> TransportVehicleTripLocations { get; set; }

    public virtual DbSet<TransportVehicleTripLog> TransportVehicleTripLogs { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TripExpenseDocument> TripExpenseDocuments { get; set; }

    public virtual DbSet<TypeLatex> TypeLatexes { get; set; }

    public virtual DbSet<UnReadNotify> UnReadNotifies { get; set; }

    public virtual DbSet<VehicleBorrowing> VehicleBorrowings { get; set; }

    public virtual DbSet<VehicleHandover> VehicleHandovers { get; set; }

    public virtual DbSet<VehicleMaintenance> VehicleMaintenances { get; set; }

    public virtual DbSet<VertifyPhone> VertifyPhones { get; set; }

    public virtual DbSet<WeightTicket> WeightTickets { get; set; }

    public virtual DbSet<WeightTicketDetail> WeightTicketDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccessFail>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<AccessLog>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_Account");

            entity.Property(e => e.AccountType).HasComment("ADM: Admin; CUS: Customer");
            entity.Property(e => e.AddressId).HasComment("ID địa chỉ.");
            entity.Property(e => e.AddressText).HasComment("Địa chỉ dạng văn bản.");
            entity.Property(e => e.ExternalId).HasComment("ID đối tượng ở hệ thống nguồn.");
            entity.Property(e => e.ExternalType).HasComment("Loại đối tượng ở hệ thống nguồn.");
            entity.Property(e => e.Status).HasComment("-1: Deleted; 0: Lock; 1: Active; 2: Wait Approval");
        });

        modelBuilder.Entity<AccountAction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Permissions");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Status)
                .HasDefaultValue((short)1)
                .HasComment("1 Active;  !=1 Deactive");

            entity.HasOne(d => d.Account).WithMany(p => p.AccountActions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountAction_Account");

            entity.HasOne(d => d.Action).WithMany(p => p.AccountActions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountAction_Action");
        });

        modelBuilder.Entity<AccountBusinessUnit>(entity =>
        {
            entity.Property(e => e.AccountId).HasComment("Tài khoản được phân công.");
            entity.Property(e => e.BusinessUnitId).HasComment("Đơn vị trực thuộc của tài khoản.");
            entity.Property(e => e.EffectiveFrom).HasComment("Ngày bắt đầu hiệu lực (tính cả ngày này).");
            entity.Property(e => e.EffectiveTo).HasComment("Ngày hết hiệu lực (tính cả ngày); NULL: chưa chốt.");

            entity.HasOne(d => d.Account).WithMany(p => p.AccountBusinessUnits)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountBusinessUnit_Account");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.AccountBusinessUnits)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountBusinessUnit_BusinessUnit");
        });

        modelBuilder.Entity<AccountBusinessUnitManagement>(entity =>
        {
            entity.ToTable("AccountBusinessUnitManagement", tb => tb.HasComment("Danh sách đơn vị quản lý theo phân công tài khoản."));

            entity.Property(e => e.AccountBusinessUnitId).HasComment("Phân công tài khoản vào đơn vị.");
            entity.Property(e => e.BusinessUnitId).HasComment("Đơn vị được quản lý theo phân công.");

            entity.HasOne(d => d.AccountBusinessUnit).WithMany(p => p.AccountBusinessUnitManagements)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountBusinessUnitManagement_AccountBusinessUnit");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.AccountBusinessUnitManagements)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountBusinessUnitManagement_BusinessUnit");
        });

        modelBuilder.Entity<AccountDetail>(entity =>
        {
            entity.Property(e => e.AccountId).ValueGeneratedNever();

            entity.HasOne(d => d.Account).WithOne(p => p.AccountDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccountDetail_Account");

            entity.HasOne(d => d.Image).WithMany(p => p.AccountDetails).HasConstraintName("FK_AccountDetail_Images");
        });

        modelBuilder.Entity<Action>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Action_1");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Status).HasComment("1: Active; 0: Inactive; -1: Disabled.");

            entity.HasOne(d => d.Controller).WithMany(p => p.Actions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Action_Controllers");
        });

        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_Addresses");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<BusinessUnit>(entity =>
        {
            entity.Property(e => e.ExternalId).HasComment("ID đơn vị ở hệ thống nguồn.");
            entity.Property(e => e.ExternalType).HasComment("Loại đối tượng đơn vị ở hệ thống nguồn.");
            entity.Property(e => e.Latitude).HasComment("Vĩ độ điểm đại diện của đơn vị.");
            entity.Property(e => e.Longitude).HasComment("Kinh độ điểm đại diện của đơn vị.");
            entity.Property(e => e.NameSlug).HasComment("Tên đơn vị dạng slug.");
            entity.Property(e => e.Polygon).HasComment("Ranh giới địa lý của đơn vị.");
            entity.Property(e => e.SupplierId).HasComment("Doanh nghiệp chủ quản.");
            entity.Property(e => e.Type).HasComment("1: Nhà máy; 2: Nông trường; 3: Phòng ban.");

            entity.HasOne(d => d.Supplier).WithMany(p => p.BusinessUnits)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusinessUnit_Supplier");
        });

        modelBuilder.Entity<Controller>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Controller");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Function).WithMany(p => p.Controllers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Controllers_Functions");
        });

        modelBuilder.Entity<Function>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Function");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<GroupPermit>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IsDefault).HasComment("0: Custom Supplier; 1: Admin Owner; 2: Admin Dev");
            entity.Property(e => e.SupplierId).HasDefaultValue(0);
            entity.Property(e => e.Type).HasComment("0: Basic; 1: Department");
        });

        modelBuilder.Entity<GroupPermitAccount>(entity =>
        {
            entity.HasOne(d => d.Account).WithMany(p => p.GroupPermitAccounts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GroupPermitAccount_Account");

            entity.HasOne(d => d.GroupPermit).WithMany(p => p.GroupPermitAccounts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GroupPermitAccount_GroupPermit");
        });

        modelBuilder.Entity<GroupPermitAction>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.GroupPermit).WithMany(p => p.GroupPermitActions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GroupPermitAction_GroupPermit");
        });

        modelBuilder.Entity<Image>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Images__3213E83F47534C37");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<IntegrationOutbox>(entity =>
        {
            entity.Property(e => e.Id).HasComment("ID sự kiện chờ gửi.");
            entity.Property(e => e.AttemptCount).HasComment("Số lần thử gửi.");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetime())")
                .HasComment("Thời điểm tạo sự kiện (giờ Việt Nam).");
            entity.Property(e => e.EntityId).HasComment("ID đối tượng nội bộ DV.");
            entity.Property(e => e.EntityType).HasComment("Loại đối tượng: TransportVehicle hoặc Trip.");
            entity.Property(e => e.EventId)
                .HasDefaultValueSql("(newid())")
                .HasComment("Mã sự kiện dùng chung cho các lần gửi lại.");
            entity.Property(e => e.EventType).HasComment("Loại sự kiện đồng bộ.");
            entity.Property(e => e.LastError).HasComment("Lỗi gửi gần nhất.");
            entity.Property(e => e.LockedUntil).HasComment("Thời hạn giữ lượt xử lý gửi.");
            entity.Property(e => e.NextAttemptAt).HasComment("Thời điểm được thử gửi tiếp.");
            entity.Property(e => e.Payload).HasComment("JSON dữ liệu tại thời điểm phát sinh sự kiện.");
            entity.Property(e => e.PayloadVersion)
                .HasDefaultValue(1)
                .HasComment("Phiên bản cấu trúc payload.");
            entity.Property(e => e.SentAt).HasComment("Thời điểm bên nhận xác nhận lưu thành công.");
            entity.Property(e => e.Status).HasComment("0: Chờ gửi; 1: Đang xử lý; 2: Đã gửi; 3: Tạm dừng.");
            entity.Property(e => e.SupplierId).HasComment("Doanh nghiệp sở hữu dữ liệu đồng bộ.");

            entity.HasOne(d => d.Supplier).WithMany(p => p.IntegrationOutboxes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IntegrationOutbox_Supplier");
        });

        modelBuilder.Entity<LinkedApp>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.PolicyLink).HasComment("Link điều khoản liên kết");
            entity.Property(e => e.SiteUrl).HasComment("Website");
        });

        modelBuilder.Entity<LinkedAppConnect>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasComment("Mã nông hộ");
            entity.Property(e => e.LinkedAppId).HasComment("");
            entity.Property(e => e.TokenAccount).HasComment("Token bên nhận liên kết");
            entity.Property(e => e.TypeCreate).HasComment("0: Internal create; 1: External request");
        });

        modelBuilder.Entity<LogExportDatum>(entity =>
        {
            entity.Property(e => e.Type).HasComment("0: Thống kê khảo sát; 1: Thống kê nông hộ; 2: Dữ liệu địa chính; 3: Export data; 4: Tài khoản; 5: Khảo sát | Thống kê");
        });

        modelBuilder.Entity<MaintenanceCategory>(entity =>
        {
            entity.ToTable("MaintenanceCategory", tb => tb.HasComment("Danh mục hạng mục bảo dưỡng riêng từng Supplier."));

            entity.Property(e => e.CreatedAt).HasComment("Thời điểm ghi nhận tại DV theo quy ước thời gian hệ thống.");
            entity.Property(e => e.CreatedBy).HasComment("Account ghi nhận tại DV; không gán trực tiếp ID tài khoản VL.");
            entity.Property(e => e.Status).HasDefaultValue((short)1);
            entity.Property(e => e.SupplierId).HasComment("Supplier sở hữu danh mục bảo dưỡng.");
            entity.Property(e => e.UpdatedAt).HasComment("Thời điểm cập nhật tại DV.");
            entity.Property(e => e.UpdatedBy).HasComment("Account cập nhật tại DV; lấy từ JWT/server.");

            entity.HasOne(d => d.Supplier).WithMany(p => p.MaintenanceCategories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaintenanceCategory_Supplier");
        });

        modelBuilder.Entity<ManagedAccount>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AddressId).HasComment("ID địa chỉ.");
            entity.Property(e => e.ExternalId).HasComment("ID đối tượng ở hệ thống nguồn.");
            entity.Property(e => e.Position).HasComment("Chức vụ");
            entity.Property(e => e.PositionEng).HasComment("Chức vụ");
            entity.Property(e => e.Representative).HasComment("Người đại diện");
            entity.Property(e => e.RepresentativeEng).HasComment("Người đại diện");
            entity.Property(e => e.SyncBaseUrl).HasComment("URL gốc API hệ thống nhận đồng bộ.");
            entity.Property(e => e.SyncEnabled).HasComment("Bật/tắt gửi đồng bộ: 0=Tắt; 1=Bật.");
            entity.Property(e => e.SyncPassword).HasComment("Mật khẩu đồng bộ đã mã hóa.");
            entity.Property(e => e.SyncUsername).HasComment("Tài khoản đăng nhập hệ thống nhận đồng bộ.");
            entity.Property(e => e.TimeAllowEditFactory).HasComment("Ngày cho phép chỉnh sửa dữ liệu nhà máy");
            entity.Property(e => e.TimeAllowEditFarm).HasComment("Ngày cho phép chỉnh sửa dữ liệu nông trường");
            entity.Property(e => e.TimeAllowEditSmallFarm).HasComment("Ngày cho phép chỉnh sửa dữ liệu tiểu điền");
        });

        modelBuilder.Entity<SupplierConfig>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierConfigs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierConfig_Supplier");
        });

        modelBuilder.Entity<TransportIncidentReport>(entity =>
        {
            entity.Property(e => e.Code).HasComment("Mã báo cáo sự cố.");
            entity.Property(e => e.ImageUrl).HasComment("Đường dẫn ảnh minh chứng cho sự cố.");
            entity.Property(e => e.Latitude).HasComment("Vĩ độ vị trí sự cố.");
            entity.Property(e => e.Longitude).HasComment("Kinh độ vị trí sự cố.");
            entity.Property(e => e.OccurredAt).HasComment("Thời điểm xảy ra sự cố.");
            entity.Property(e => e.ResolutionRemark).HasComment("Kết quả xử lý hoặc lý do hủy chuyến.");
            entity.Property(e => e.TransportVehicleTripId).HasComment("Phân công xe phát sinh sự cố.");

            entity.HasOne(d => d.TransportVehicleTrip).WithMany(p => p.TransportIncidentReports)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportIncidentReport_TransportVehicleTrip");
        });

        modelBuilder.Entity<TransportLocation>(entity =>
        {
            entity.Property(e => e.BusinessUnitId).HasComment("Đơn vị quản lý địa điểm.");
            entity.Property(e => e.Latitude).HasComment("Vĩ độ tâm địa điểm.");
            entity.Property(e => e.Longitude).HasComment("Kinh độ tâm địa điểm.");
            entity.Property(e => e.RadiusMeters).HasComment("Bán kính nhận diện địa điểm (mét).");
            entity.Property(e => e.Type).HasComment("1: Nhà máy; 2: Nông trường; 3: Văn phòng");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.TransportLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportLocation_BusinessUnit");

            entity.HasMany(d => d.TransportRequests).WithMany(p => p.TransportLocations)
                .UsingEntity<Dictionary<string, object>>(
                    "TransportRequestLocation",
                    r => r.HasOne<TransportRequest>().WithMany()
                        .HasForeignKey("TransportRequestId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TransportRequestLocation_TransportRequest"),
                    l => l.HasOne<TransportLocation>().WithMany()
                        .HasForeignKey("TransportLocationId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TransportRequestLocation_TransportLocation"),
                    j =>
                    {
                        j.HasKey("TransportLocationId", "TransportRequestId");
                        j.ToTable("TransportRequestLocation");
                        j.IndexerProperty<int>("TransportLocationId")
                            .HasComment("Địa điểm cần phục vụ.")
                            .HasColumnName("transport_location_id");
                        j.IndexerProperty<int>("TransportRequestId")
                            .HasComment("Yêu cầu điều vận.")
                            .HasColumnName("transport_request_id");
                    });
        });

        modelBuilder.Entity<TransportRequest>(entity =>
        {
            entity.Property(e => e.BusinessUnitId).HasComment("Đơn vị tạo yêu cầu điều vận.");
            entity.Property(e => e.FromDate).HasComment("Thời điểm bắt đầu yêu cầu điều vận.");
            entity.Property(e => e.ToDate).HasComment("Thời điểm kết thúc yêu cầu điều vận.");
            entity.Property(e => e.Type).HasComment("1: Chở mủ; 2: Công tác; 3: Khác.");
            entity.Property(e => e.WeightImpurity).HasComment("Khối lượng mủ tạp dự tính (kg); độc lập với weight_water, không phải sản lượng thực cân.");
            entity.Property(e => e.WeightWater).HasComment("Khối lượng mủ nước dự tính (kg); NULL là chưa khai báo/không áp dụng, không phải sản lượng thực cân.");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.TransportRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportRequest_BusinessUnit");
        });

        modelBuilder.Entity<TransportRequestTrip>(entity =>
        {
            entity.Property(e => e.Status).HasComment("0: Hủy phân công; 1: Còn hiệu lực.");
            entity.Property(e => e.TransportRequestId).HasComment("Yêu cầu được phân vào chuyến.");
            entity.Property(e => e.TripId).HasComment("Chuyến nhận yêu cầu điều vận.");

            entity.HasOne(d => d.TransportRequest).WithMany(p => p.TransportRequestTrips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportRequestTrip_TransportRequest");

            entity.HasOne(d => d.Trip).WithMany(p => p.TransportRequestTrips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportRequestTrip_Trip");
        });

        modelBuilder.Entity<TransportRouteLocation>(entity =>
        {
            entity.Property(e => e.Sort).HasComment("Thứ tự ghé điểm trong tuyến mẫu.");
            entity.Property(e => e.TransportLocationId).HasComment("Địa điểm trong tuyến mẫu.");
            entity.Property(e => e.TransportStandardRouteId).HasComment("Tuyến đường mẫu.");

            entity.HasOne(d => d.TransportLocation).WithMany(p => p.TransportRouteLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportRouteLocation_TransportLocation");

            entity.HasOne(d => d.TransportStandardRoute).WithMany(p => p.TransportRouteLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportRouteLocation_TransportStandardRoute");
        });

        modelBuilder.Entity<TransportStandardRoute>(entity =>
        {
            entity.Property(e => e.Distance).HasComment("Quãng đường tuyến mẫu (km).");
            entity.Property(e => e.SupplierId).HasComment("Doanh nghiệp sở hữu tuyến mẫu.");

            entity.HasOne(d => d.Supplier).WithMany(p => p.TransportStandardRoutes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportStandardRoute_Supplier");
        });

        modelBuilder.Entity<TransportTripLocation>(entity =>
        {
            entity.Property(e => e.Sort).HasComment("Thứ tự ghé điểm trong chuyến.");
            entity.Property(e => e.TransportLocationId).HasComment("Địa điểm trên lộ trình chuyến.");
            entity.Property(e => e.TripId).HasComment("Chuyến điều vận.");

            entity.HasOne(d => d.TransportLocation).WithMany(p => p.TransportTripLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportTripLocation_TransportLocation");

            entity.HasOne(d => d.Trip).WithMany(p => p.TransportTripLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportTripLocation_Trip");
        });

        modelBuilder.Entity<TransportVehicle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TransitCar");

            entity.ToTable("TransportVehicle", tb => tb.HasComment("Danh sách xe"));

            entity.Property(e => e.BusinessUnitId)
                .HasDefaultValue(1)
                .HasComment("Đơn vị quản lý xe.");
            entity.Property(e => e.DriverId).HasComment("Tài xế mặc định; NULL: chưa phân công.");
            entity.Property(e => e.ExternalId).HasComment("ID xe ở hệ thống nguồn.");
            entity.Property(e => e.ExternalType).HasComment("Loại đối tượng xe ở hệ thống nguồn.");
            entity.Property(e => e.FuelConsumption).HasComment("Mức tiêu hao nhiên liệu (lít/100 km).");
            entity.Property(e => e.ImageList).HasComment("Danh sách ảnh khác của xe.");
            entity.Property(e => e.ImageUrl).HasComment("Đường dẫn ảnh đại diện của xe.");
            entity.Property(e => e.InspectionDate).HasComment("Ngày đăng kiểm gần nhất.");
            entity.Property(e => e.InspectionExpiryDate).HasComment("Ngày hết hạn đăng kiểm theo giấy.");
            entity.Property(e => e.InspectionImageUrl).HasComment("Ảnh giấy đăng kiểm gần nhất nếu có.");
            entity.Property(e => e.InspectionRemindBeforeDays).HasComment("Số ngày nhắc trước hạn đăng kiểm; NULL là chưa cấu hình.");
            entity.Property(e => e.LicensePlate).HasComment("Biển số");
            entity.Property(e => e.Odometer).HasComment("Chỉ số công tơ mét hiện tại (km nguyên).");
            entity.Property(e => e.Sort).HasComment("Thứ tự sắp xếp xe trong danh sách.");
            entity.Property(e => e.Type).HasComment("0: Chở mủ; 1: Công tác; 2: Khác.");
            entity.Property(e => e.TypeCar).HasComment("Kiểu hoặc dòng xe.");
            entity.Property(e => e.VehicleTonnage).HasComment("Trọng tải chở (kg)");
            entity.Property(e => e.VehicleWeight).HasComment("Cân nặng xe (kg)");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.TransportVehicles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicle_BusinessUnit");

            entity.HasOne(d => d.Driver).WithMany(p => p.TransportVehicles).HasConstraintName("FK_TransportVehicle_Driver_Account");
        });

        modelBuilder.Entity<TransportVehicleTrip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TransportVehicleTrip_1");

            entity.Property(e => e.BusinessUnitId).HasComment("Đơn vị chủ xe tại thời điểm tạo phân công Trip (BusinessUnit.id), là đơn vị chịu chi phí của phân công. Giữ nguyên khi xe được bàn giao; không lấy đơn vị điều chuyến hoặc đơn vị mượn xe. NULL: chưa có dữ liệu lịch sử được xác nhận; không tự suy từ chủ xe hiện tại.");
            entity.Property(e => e.DriverId).HasComment("Tài xế thực tế của phân công xe.");
            entity.Property(e => e.EndOdo).HasComment("Chỉ số công tơ mét khi kết thúc (km nguyên).");
            entity.Property(e => e.EndedAt).HasComment("Thời điểm xe kết thúc chuyến.");
            entity.Property(e => e.StartOdo).HasComment("Chỉ số công tơ mét khi bắt đầu (km nguyên).");
            entity.Property(e => e.StartedAt).HasComment("Thời điểm xe bắt đầu chuyến.");
            entity.Property(e => e.Status).HasComment("0: Hủy phân công; 1: Còn hiệu lực.");
            entity.Property(e => e.TransportVehicleId).HasComment("Xe được phân công vào Trip.");
            entity.Property(e => e.TripId).HasComment("Trip được xe thực hiện.");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.TransportVehicleTrips).HasConstraintName("FK_TransportVehicleTrip_BusinessUnit");

            entity.HasOne(d => d.Driver).WithMany(p => p.TransportVehicleTrips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTrip_Driver_Account");

            entity.HasOne(d => d.TransportVehicle).WithMany(p => p.TransportVehicleTrips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTrip_TransportVehicle");

            entity.HasOne(d => d.Trip).WithMany(p => p.TransportVehicleTrips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTrip_Trip");
        });

        modelBuilder.Entity<TransportVehicleTripExpense>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TripExpense");

            entity.Property(e => e.ApprovedAt).HasComment("Thời điểm phiếu chi phí được phê duyệt.");
            entity.Property(e => e.ApprovedBy).HasComment("ID người phê duyệt phiếu chi phí.");
            entity.Property(e => e.ExpenseDate).HasComment("Thời điểm phát sinh hoặc ghi nhận chi phí.");
            entity.Property(e => e.TotalAmount).HasComment("Tổng số tiền trên phiếu chi phí.");
            entity.Property(e => e.TransportVehicleTripId).HasComment("Phân công xe phát sinh chi phí.");

            entity.HasOne(d => d.TransportVehicleTrip).WithMany(p => p.TransportVehicleTripExpenses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTripExpense_TransportVehicleTrip");
        });

        modelBuilder.Entity<TransportVehicleTripLocation>(entity =>
        {
            entity.Property(e => e.InTime).HasComment("Thời điểm xe vào địa điểm.");
            entity.Property(e => e.OutTime).HasComment("Thời điểm xe ra khỏi địa điểm.");
            entity.Property(e => e.TransportTripLocationId).HasComment("Điểm dừng trên lộ trình chuyến.");
            entity.Property(e => e.TransportVehicleTripId).HasComment("Phân công xe ghé địa điểm.");

            entity.HasOne(d => d.TransportTripLocation).WithMany(p => p.TransportVehicleTripLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTripLocation_TransportTripLocation");

            entity.HasOne(d => d.TransportVehicleTrip).WithMany(p => p.TransportVehicleTripLocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTripLocation_TransportVehicleTrip");
        });

        modelBuilder.Entity<TransportVehicleTripLog>(entity =>
        {
            entity.Property(e => e.Heading).HasComment("Hướng (độ): 0=Bắc; 90=Đông; 180=Nam; 270=Tây.");
            entity.Property(e => e.Latitude).HasComment("Vĩ độ GPS của xe.");
            entity.Property(e => e.Longitude).HasComment("Kinh độ GPS của xe.");
            entity.Property(e => e.RecordedAt).HasComment("Thời điểm ghi nhận GPS.");
            entity.Property(e => e.Speed).HasComment("Tốc độ GPS của xe.");
            entity.Property(e => e.TransportVehicleTripId).HasComment("Phân công xe ghi nhận GPS.");

            entity.HasOne(d => d.TransportVehicleTrip).WithMany(p => p.TransportVehicleTripLogs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransportVehicleTripLog_TransportVehicleTrip");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.Property(e => e.BusinessUnitId).HasComment("Đơn vị điều phối chuyến.");
            entity.Property(e => e.Distance).HasComment("Quãng đường dự kiến của chuyến (km).");
            entity.Property(e => e.FromDate).HasComment("Thời điểm bắt đầu Trip theo kế hoạch.");
            entity.Property(e => e.IsDirect).HasComment("0: Tạo từ Request có sẵn; 1: Tạo trực tiếp.");
            entity.Property(e => e.ToDate).HasComment("Thời điểm kết thúc Trip theo kế hoạch.");
            entity.Property(e => e.Type).HasComment("1: Chở mủ; 2: Công tác; 3: Khác.");

            entity.HasOne(d => d.BusinessUnit).WithMany(p => p.Trips)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trip_BusinessUnit");
        });

        modelBuilder.Entity<TripExpenseDocument>(entity =>
        {
            entity.Property(e => e.Amount).HasComment("Số tiền trên chứng từ.");
            entity.Property(e => e.ExpenseType).HasComment("Mã loại chi phí.");
            entity.Property(e => e.ImageUrl).HasComment("Đường dẫn ảnh chứng từ chi phí.");
            entity.Property(e => e.TransportVehicleTripExpenseId).HasComment("Phiếu chi phí chứa chứng từ này.");
            entity.Property(e => e.VendorName).HasComment("Nhà cung cấp hàng hóa hoặc dịch vụ.");

            entity.HasOne(d => d.TransportVehicleTripExpense).WithMany(p => p.TripExpenseDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TripExpenseDocument_TransportVehicleTripExpense");
        });

        modelBuilder.Entity<TypeLatex>(entity =>
        {
            entity.ToTable("TypeLatex", tb => tb.HasComment("Danh mục loại mủ sau cân, đổi tên từ TransportRubber; ID DV độc lập ID nguồn."));

            entity.HasIndex(e => new { e.SupplierId, e.ExternalType, e.ExternalId }, "UX_TypeLatex_Source")
                .IsUnique()
                .HasFilter("([external_id] IS NOT NULL AND [external_type] IS NOT NULL)");

            entity.Property(e => e.ExternalId).HasComment("TypeLatex.Id tại hệ thống nguồn; không dùng làm ID DV.");
            entity.Property(e => e.ExternalType).HasComment("Loại đối tượng nguồn dùng cùng Supplier và ExternalId để ánh xạ danh mục.");
            entity.Property(e => e.Status).HasDefaultValue((short)1);

            entity.HasOne(d => d.Supplier).WithMany(p => p.TypeLatexes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TypeLatex_Supplier");
        });

        modelBuilder.Entity<UnReadNotify>(entity =>
        {
            entity.Property(e => e.AccountId).ValueGeneratedNever();
        });

        modelBuilder.Entity<VehicleBorrowing>(entity =>
        {
            entity.Property(e => e.BorrowedAt).HasComment("Thời điểm bắt đầu mượn xe.");
            entity.Property(e => e.BorrowerId).HasComment("BusinessUnit.id của đơn vị mượn xe.");
            entity.Property(e => e.ExpectedAt).HasComment("Thời điểm trả xe dự kiến.");
            entity.Property(e => e.LenderId).HasComment("BusinessUnit.id của đơn vị cho mượn xe.");
            entity.Property(e => e.ReturnedAt).HasComment("Thời điểm trả xe thực tế.");
            entity.Property(e => e.TransportVehicleId).HasComment("Xe được cho mượn.");

            entity.HasOne(d => d.Borrower).WithMany(p => p.VehicleBorrowingBorrowers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleBorrowing_Borrower_BusinessUnit");

            entity.HasOne(d => d.Lender).WithMany(p => p.VehicleBorrowingLenders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleBorrowing_Lender_BusinessUnit");

            entity.HasOne(d => d.TransportVehicle).WithMany(p => p.VehicleBorrowings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleBorrowing_TransportVehicle");
        });

        modelBuilder.Entity<VehicleHandover>(entity =>
        {
            entity.Property(e => e.HandoverDriverId).HasComment("Tài xế bàn giao xe (Account.id).");
            entity.Property(e => e.HandoverUnitId).HasComment("BusinessUnit.id của đơn vị bàn giao xe.");
            entity.Property(e => e.Reason).HasComment("Lý do chuyển giao xe giữa các đơn vị.");
            entity.Property(e => e.ReceivedDriverId).HasComment("Tài xế nhận bàn giao xe (Account.id).");
            entity.Property(e => e.ReceivedUnitId).HasComment("Đơn vị nhận bàn giao xe.");
            entity.Property(e => e.TransportVehicleId).HasComment("Xe được bàn giao giữa các đơn vị.");

            entity.HasOne(d => d.HandoverDriver).WithMany(p => p.VehicleHandoverHandoverDrivers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleHandover_HandoverDriver_Account");

            entity.HasOne(d => d.HandoverUnit).WithMany(p => p.VehicleHandoverHandoverUnits)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleHandover_HandoverUnit_BusinessUnit");

            entity.HasOne(d => d.ReceivedDriver).WithMany(p => p.VehicleHandoverReceivedDrivers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleHandover_ReceivedDriver_Account");

            entity.HasOne(d => d.ReceivedUnit).WithMany(p => p.VehicleHandoverReceivedUnits)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleHandover_ReceivedUnit_BusinessUnit");

            entity.HasOne(d => d.TransportVehicle).WithMany(p => p.VehicleHandovers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleHandover_TransportVehicle");
        });

        modelBuilder.Entity<VehicleMaintenance>(entity =>
        {
            entity.ToTable("VehicleMaintenance", tb => tb.HasComment("Cấu hình chu kỳ bảo dưỡng theo ODO; scope Supplier lấy qua xe và BusinessUnit."));

            entity.Property(e => e.CreatedAt).HasComment("Thời điểm ghi nhận tại DV theo quy ước thời gian hệ thống.");
            entity.Property(e => e.CreatedBy).HasComment("Account ghi nhận tại DV; không gán trực tiếp ID tài khoản VL.");
            entity.Property(e => e.IntervalKm).HasComment("Chu kỳ bảo dưỡng theo km.");
            entity.Property(e => e.LastMaintenanceOdo).HasComment("ODO lúc bảo dưỡng gần nhất; cập nhật mốc này không thay Odometer của xe.");
            entity.Property(e => e.MaintenanceCategoryId).HasComment("Hạng mục bảo dưỡng; Service kiểm Supplier danh mục khớp xe.");
            entity.Property(e => e.RemindBeforeKm).HasComment("Ngưỡng km báo trước; mốc tới hạn = last_maintenance_odo + interval_km.");
            entity.Property(e => e.Status).HasDefaultValue((short)1);
            entity.Property(e => e.TransportVehicleId).HasComment("Xe áp dụng cấu hình; Supplier lấy qua BusinessUnit của xe.");
            entity.Property(e => e.UpdatedAt).HasComment("Thời điểm cập nhật tại DV.");
            entity.Property(e => e.UpdatedBy).HasComment("Account cập nhật tại DV; lấy từ JWT/server.");

            entity.HasOne(d => d.MaintenanceCategory).WithMany(p => p.VehicleMaintenances)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleMaintenance_MaintenanceCategory");

            entity.HasOne(d => d.TransportVehicle).WithMany(p => p.VehicleMaintenances)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleMaintenance_TransportVehicle");
        });

        modelBuilder.Entity<VertifyPhone>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.TimesLimitFail).HasDefaultValue(5);
            entity.Property(e => e.VertifyType).HasComment("0: SMS; 1: Email");
        });

        modelBuilder.Entity<WeightTicket>(entity =>
        {
            entity.ToTable("WeightTicket", tb => tb.HasComment("Đầu phiếu cân nguồn nhận trọn sau hoàn thành, gắn đúng phân công xe DV."));

            entity.Property(e => e.CreatedAt).HasComment("Thời điểm ghi nhận tại DV theo quy ước thời gian hệ thống.");
            entity.Property(e => e.CreatedBy).HasComment("Account ghi nhận tại DV; không gán trực tiếp ID tài khoản VL.");
            entity.Property(e => e.DeductionKg).HasComment("Khối lượng bù trừ nguồn (kg); DV không tự trừ lần nữa.");
            entity.Property(e => e.ExternalId).HasComment("WeightTicket.Id nguồn VL, giữ độc lập ID đầu phiếu DV.");
            entity.Property(e => e.ExternalType).HasComment("Loại phiếu nguồn; dùng cùng Supplier và ExternalId chống nhận trùng.");
            entity.Property(e => e.ExternalUpdatedAt).HasComment("Mốc cập nhật nguồn nếu contract cung cấp; cơ chế version/thứ tự nhận chốt khi tích hợp.");
            entity.Property(e => e.NetWeight).HasComment("Khối lượng sau tính của nguồn (kg); không thay GoodsWeightKg khi tổng hợp tài xế.");
            entity.Property(e => e.ReceivedAt).HasComment("Thời điểm DV nhận bản dữ liệu; thời gian DV theo quy ước hệ thống.");
            entity.Property(e => e.Status).HasComment("Trạng thái phiếu nguồn; không mặc định là trạng thái hoạt động danh mục.");
            entity.Property(e => e.SupplierId).HasComment("Scope Supplier nhận phiếu; Service kiểm khớp Supplier phân công.");
            entity.Property(e => e.TicketCode).HasComment("Mã phiếu nguồn, giữ varchar(28) như VL; không ép UNIQUE toàn DV.");
            entity.Property(e => e.TicketType).HasComment("Loại phiếu nguồn: 0 nhập mủ công ty, 1 nhập mủ mua ngoài, 2 nhập hàng, 3 xuất hàng.");
            entity.Property(e => e.TransportVehicleTripId).HasComment("Phân công xe/tài xế DV. Không UNIQUE theo phân công, không ghép theo biển số/ngày.");
            entity.Property(e => e.UpdatedAt).HasComment("Thời điểm cập nhật tại DV.");
            entity.Property(e => e.UpdatedBy).HasComment("Account cập nhật tại DV; lấy từ JWT/server.");
            entity.Property(e => e.WeighingDate).HasComment("Ngày cân nguồn; không dùng thay EndedAt của xe khi tính kỳ km.");

            entity.HasOne(d => d.Supplier).WithMany(p => p.WeightTickets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeightTicket_Supplier");

            entity.HasOne(d => d.TransportVehicleTrip).WithMany(p => p.WeightTickets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeightTicket_TransportVehicleTrip");
        });

        modelBuilder.Entity<WeightTicketDetail>(entity =>
        {
            entity.ToTable("WeightTicketDetail", tb => tb.HasComment("Chi tiết từng lần cân nguồn; cùng loại mủ có thể có nhiều lần cân."));

            entity.Property(e => e.CreatedAt).HasComment("Thời điểm ghi nhận tại DV theo quy ước thời gian hệ thống.");
            entity.Property(e => e.CreatedBy).HasComment("Account ghi nhận tại DV; không gán trực tiếp ID tài khoản VL.");
            entity.Property(e => e.ExternalId).HasComment("WeightTicketDetail.Id nguồn; duy nhất trong một phiếu DV.");
            entity.Property(e => e.GoodsWeightKg).HasComment("Khối lượng hàng của lần cân do VL tính (kg), dùng tổng hợp theo loại mủ/tài xế.");
            entity.Property(e => e.Status).HasComment("Trạng thái chi tiết nguồn, phục vụ xử lý nhận lại/xóa mềm khi chốt contract.");
            entity.Property(e => e.TypeLatexId).HasComment("Loại mủ DV đã map nguồn, nullable như VL; không dùng thẳng ID nguồn.");
            entity.Property(e => e.UpdatedAt).HasComment("Thời điểm cập nhật tại DV.");
            entity.Property(e => e.UpdatedBy).HasComment("Account cập nhật tại DV; lấy từ JWT/server.");
            entity.Property(e => e.WeighingTime).HasComment("Thời điểm lần cân nguồn, giữ datetime như VL.");
            entity.Property(e => e.WeightPhase).HasComment("Thứ tự lần cân nguồn.");
            entity.Property(e => e.WeightReadingKg).HasComment("Số cân đọc tại lần cân (kg); không cộng làm sản lượng.");
            entity.Property(e => e.WeightTicketId).HasComment("ID đầu phiếu DV, không phải ID đầu phiếu VL.");

            entity.HasOne(d => d.TypeLatex).WithMany(p => p.WeightTicketDetails).HasConstraintName("FK_WeightTicketDetail_TypeLatex");

            entity.HasOne(d => d.WeightTicket).WithMany(p => p.WeightTicketDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WeightTicketDetail_WeightTicket");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
