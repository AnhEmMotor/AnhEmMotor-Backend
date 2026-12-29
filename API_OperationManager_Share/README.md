# API_OperationManager - Hệ Thống Quản Lý Điều Vận & Đội Xe Cao Su (EcoTech 2A)

> **Tài liệu hướng dẫn tổng quan dự án, kiến trúc hệ thống và quy chuẩn phát triển dành cho lập trình viên kế thừa và tiếp tục phát triển.**

---

## 1. Giới Thiệu Dự Án (Project Overview)

**API_OperationManager** là hệ sinh thái Backend Web API xây dựng trên nền tảng **ASP.NET Core (.NET)**, phục vụ công tác số hóa toàn diện quy trình điều hành và quản lý đội xe chuyên dụng vận chuyển mủ cao su cho công ty/nông trường (từ các nông trường, đội cạo mủ, điểm tập kết đến trạm cân và các nhà máy chế biến cao su).

### Mục tiêu cốt lõi:
- **Quản lý chuỗi vận chuyển mủ khép kín**: Từ khâu tạo phiếu yêu cầu vận chuyển, phê duyệt, ghép chuyến điều xe đến xác nhận giao nhận hàng tại nhà máy.
- **Kiểm soát định mức & chi phí hành trình**: Giám sát quãng đường thực tế (ODO), lộ trình GPS chuẩn hóa (Waypoints), định mức tiêu hao nhiên liệu (dầu) và các khoản phụ phí phát sinh trên từng chuyến đi.
- **Quản lý phương tiện & bảo dưỡng**: Theo dõi hồ sơ xe (tải trọng, loại xe bồn/xe tải), tình trạng hoạt động, biên bản bàn giao xe/đổi ca, báo cáo sự cố đường dài và lịch bảo dưỡng định kỳ tại gara.
- **Quản lý nhân sự & phân quyền vận hành**: Phân định vai trò tài xế, lơ xe (phụ xe), thủ kho, bảo vệ, người nghiệm thu mủ và ban quản lý điều vận.

---

## 2. Kiến Trúc Hệ Thống (Architecture & Solution Structure)

Dự án áp dụng mô hình **N-Tier Architecture (Kiến trúc phân tầng)** nhằm phân tách rành mạch trách nhiệm (Separation of Concerns), giúp hệ thống dễ mở rộng, bảo trì và kiểm thử:

```
API_OperationManager/
│
├── API_Transport_Management/                      # Solution chính (.sln)
│   ├── API_Transport_Management.WebApi/           # Presentation Layer (API Gateway / Controllers)
│   ├── API_Transport_Management.Application/      # Business Logic Layer (Services, Mapper, Logic)
│   ├── API_Transport_Management.Data/             # Data Access Layer (EF Core, DbContext, Entities)
│   ├── API_Transport_Management.Models/           # DTO Layer (Request, Response, Common Models)
│   └── API_Transport_Management.Utilities/        # Shared Utilities (Constants, Helpers, Extensions)
│
├── SQL Scripts/                                   # Kịch bản khởi tạo & cập nhật CSDL
└── README.md                                      # Tài liệu dự án
```

### Chi tiết các tầng:
1. **`API_Transport_Management.WebApi`**:
   - Chịu trách nhiệm nhận HTTP Request, xác thực Token JWT, kiểm tra quyền hạn (`[Authorize]`), kiểm soát tần suất truy cập (`AspNetCoreRateLimit`), tích hợp tài liệu Swagger UI.
   - Hoạt động theo mô hình **Thin Controller**: Controller chỉ trích xuất thông tin người dùng từ Claims (qua `User.GetAccountId()`), chuyển tiếp dữ liệu vào tầng Application và trả về phản hồi chuẩn `ResponseData<T>`. Tuyệt đối không viết logic nghiệp vụ hay truy vấn database tại Controller.

2. **`API_Transport_Management.Application`**:
   - Chứa toàn bộ Business Logic, xử lý giao dịch dữ liệu qua `MainDbContext`.
   - Các Service đều kế thừa từ `BaseService<TService>` để chuẩn hóa việc quản lý Database Transaction, bắt lỗi tự động (`CatchException`) và trả lỗi logic chuẩn (`Error(...)`).
   - Sử dụng **AutoMapper** (`AutoMapperProfile.cs`) để chuyển đổi tự động giữa Entity và DTO (Request/Response), tối ưu hóa câu lệnh SQL bằng `.ProjectTo<T>()`.

3. **`API_Transport_Management.Data`**:
   - Sử dụng **Entity Framework Core (Database-First Scaffold)**.
   - Chứa `MainDbContext` và toàn bộ các thực thể CSDL (Entities) với Data Annotations và Fluent API cấu hình quan hệ bảng.

4. **`API_Transport_Management.Models`**:
   - Tổ chức DTO thành 2 thư mục riêng biệt:
     - `Request/`: Chứa các Model đầu vào nhận từ Client (`MReq_*`).
     - `Response/`: Chứa các Model dữ liệu đầu ra gửi về Client (`MRes_*`).
     - `Common/`: Chứa cấu trúc đóng gói kết quả `ResponseData<T>`, `BaseModel`, `PagingRequestBase`.

5. **`API_Transport_Management.Utilities`**:
   - Chứa các thư viện hỗ trợ tái sử dụng độc lập: cấu hình chuỗi mã hóa, định dạng thời gian, hằng số thông báo lỗi (`MessageErrorConstants`), xử lý chuỗi và gửi email SMTP.

---

## 3. Các Phân Hệ Nghiệp Vụ Cốt Lõi (Core Business Modules)

### 3.1. Phân hệ Địa điểm & Tuyến đường quy chuẩn (HubLocation & StandardRoute)
- **HubLocation (Điểm nút trung chuyển)**:
  - Định nghĩa vị trí các Nông trường, Đội cạo mủ, Trạm cân trung tâm, Kho chứa, Nhà máy chế biến mủ.
  - Lưu trữ kinh độ / vĩ độ GPS (`latitude`, `longitude`) phục vụ định vị và tính toán cự ly.
- **StandardRoute (Tuyến đường vận chuyển tiêu chuẩn)**:
  - Tuyến kết nối giữa điểm xuất phát (`start_hub_id`) và điểm kết thúc (`end_hub_id`).
  - Quy định cự ly quy chuẩn (`standard_distance_km`) và loại chuyến khứ hồi/một chiều (`isRoundTrip`).
  - Trường **`waypoints`** (định dạng JSON): Lưu trữ toàn bộ lộ trình chi tiết bao gồm danh sách các điểm dừng (`stops` với loại `ORIGIN`, `WAYPOINT`, `DESTINATION`), cự ly từng chặng (`legDistanceKm`) và mảng tọa độ GPS đa điểm nối tuyến (`coordinates`).

### 3.2. Phân hệ Quản lý Đội xe & Chủng loại xe (TransportVehicle & VehicleCategory)
- **VehicleCategory**: Phân loại xe (xe bồn hút mủ nước, xe tải thùng chở mủ đông/tạp, xe cẩu, xe kéo...), cài đặt nhóm tiêu thụ nhiên liệu.
- **TransportVehicle**: Thông tin cụ thể từng phương tiện (biển số, số khung, tải trọng xe, trọng lượng bì, tài xế chính `driver_id`, lơ xe đi cùng `escort_id`, trạng thái khả dụng).

### 3.3. Phân hệ Phiếu yêu cầu vận chuyển (TransportRequest)
- Các Nông trường/Đội tạo yêu cầu cần xe vận chuyển mủ về nhà máy: ngày giờ mong muốn, điểm đi/đến, khối lượng mủ ước tính (`estimated_weight_kg`), số giờ hoạt động dự kiến.
- Cấp quản lý/Điều vận duyệt hoặc từ chối phiếu (`approved_by_id`, `approved_at`, `rejection_reason`).

### 3.4. Phân hệ Điều vận chuyến xe thực tế (HaulageTrip)
- **Ghép chuyến**: Nhiều yêu cầu `TransportRequest` có thể được gom vào cùng một chuyến `HaulageTrip` qua bảng trung gian `TripRequestMapping`.
- **Theo dõi hành trình**:
  - Ghi nhận chỉ số đồng hồ ODO lúc xuất phát (`start_odo`) và lúc về trạm (`end_odo`) để tính quãng đường xe chạy thực tế (`total_distance_km`).
  - Ghi nhận thời gian thực tế: giờ nhận chuyến, giờ xe đến điểm thu mủ, giờ hàng cập nhà máy.
- **Kiểm soát sản lượng mủ vận chuyển**:
  - Khối lượng mủ nước loại 1 (`weight_latex_1_kg`), mủ loại 2 (`weight_latex_2_kg`), mủ loại 3 (`weight_latex_3_kg`), mủ tạp (`weight_latex_tap_kg`) và tổng tải trọng quy đổi ra tấn (`total_weight_tons`).
- **Giám sát định mức tiêu hao nhiên liệu**:
  - Hệ thống tính toán lượng dầu định mức theo cự ly (`calculated_fuel_liters`).
  - Đối chiếu với lượng dầu thực cấp cho tài xế (`actual_fuel_supplied_liters`) để phát hiện chênh lệch thừa/thiếu (`fuel_variance_liters`).

### 3.5. Phân hệ Bàn giao xe, Sự cố & Bảo dưỡng (Handover, Incidents & Maintenance)
- **VehicleHandoverRecord**: Biên bản bàn giao xe giữa các tài xế hoặc bàn giao khi xe gặp sự cố cần xe cứu hộ điều động thay thế (`replacing_vehicle_id`), ghi nhận mức xăng dầu và tình trạng xe tại thời điểm giao nhận.
- **IncidentReport**: Báo cáo sự cố phát sinh trên đường (thủng lốp, hỏng máy, va chạm giao thông, thời tiết chậm trễ).
- **MaintenanceRecord & MaintenanceType**: Quản lý lịch bảo dưỡng định kỳ xe theo mốc ODO hoặc thời gian, thông tin gara thực hiện, vật tư thay thế và chi phí sửa chữa.

### 3.6. Phân hệ Chi phí chuyến xe & Đối soát (TripExpense)
- Cho phép tài xế chụp ảnh chứng từ/hóa đơn (`receipt_image_url`) và kê khai các chi phí dọc đường: vé trạm thu phí BOT, bến bãi, mua nhiên liệu khẩn cấp.
- Bộ phận kế toán/kiểm toán kiểm tra và phê duyệt chi phí (`audited_by`, `audit_status`).

### 3.7. Phân hệ Tài khoản & Nhân sự (Account & HumanResourceFactory)
- Quản lý tài khoản đăng nhập hệ thống, mã hóa mật khẩu qua BCrypt.
- Hồ sơ nhân sự phân xưởng/đội xe đa nhiệm: Gắn các cờ phân quyền thực tế: `is_driver` (tài xế), `is_escort` (phụ xe), `is_warehouser` (thủ kho), `is_guard` (bảo vệ trạm), `is_confimer_material` (nghiệm thu vật liệu/mủ).

---

## 4. Chuẩn Quy Tắc Phát Triển Bắt Buộc (Coding Standards)

Mọi lập trình viên tham gia dự án **bắt buộc tuân thủ 100% các quy ước sau** để đảm bảo tính đồng nhất:

### 4.1. Quy tắc đặt tên (Naming Conventions)
1. **Tên Solution / Project**: `API_[Tên dự án]` (Hiện tại: `API_Transport_Management`).
2. **Model DTO**:
   - Model Request: Phải có tiền tố `MReq_[Tên table]` và nằm trong thư mục `Models/Request` (VD: `MReq_Account.cs`, `MReq_HaulageTrip.cs`).
   - Model Response: Phải có tiền tố `MRes_[Tên table]` và nằm trong thư mục `Models/Response` (VD: `MRes_Account.cs`, `MRes_HaulageTrip.cs`).
3. **Controller**: `[Tên table]Controller.cs` (VD: `AccountController.cs`, `HaulageTripController.cs`).
4. **Service**:
   - File và Class Service: `S_[Tên table].cs` (VD: `S_Account.cs`, `S_HaulageTrip.cs`).
   - **Interface**: Luôn bắt đầu bằng `IS_[Tên table]` và **bắt buộc phải khai báo ở đầu file** trước Class Service.
5. **Middleware**: `[Tên]Middleware.cs` (VD: `SecurityHeadersMiddleware.cs`).
6. **Extension Method**: `[Tên]ExtensionMethod.cs` đặt trong thư mục `ExtensionMethods` (VD: `ControllerBaseExtensionMethod.cs`).
7. **Quy tắc hoa / thường**:
   - Thuộc tính trong Model: **PascalCase** (Viết hoa chữ cái đầu: `UserName`, `StandardDistanceKm`, `StartOdo`).
   - Tham số trong Service method: **camelCase** (Viết thường chữ cái đầu: `request`, `id`, `status`, `updatedBy`).

### 4.2. Quy tắc Cơ sở dữ liệu (Database Conventions)
1. **Tên bảng**: Tiếng Anh, PascalCase, không chứa dấu cách (VD: `TransportVehicle`, `HaulageTrip`, `HubLocation`).
2. **Tên cột**: Chữ thường, dùng dấu gạch dưới `_` để ngăn cách các từ (snake_case), ví dụ: `user_name`, `account_type`, `created_at`. Khi scaffold lên C#, EF Core tự động ánh xạ sang PascalCase (`UserName`, `AccountType`).
3. **Khóa chính**: Luôn đặt tên là **`id`**, kiểu dữ liệu bắt buộc là **`INT`** (tự tăng hoặc cấp phát kiểm soát) để tối ưu index và tốc độ truy vấn.
4. **Khóa ngoại**: Theo cấu trúc `{tên bảng liên kết}_id` (VD: `factory_id`, `standard_route_id`). Đối với các bảng có nhiều khóa ngoại trỏ về cùng 1 bảng thì đặt theo vai trò nghiệp vụ (VD: `requester_id` và `approved_by_id` cùng trỏ về `Account`).
5. **Kiểu dữ liệu chuỗi (String)**:
   - Dùng `VARCHAR(...)` cho các chuỗi không dấu (mã code, username, sđt, token, status).
   - Dùng `NVARCHAR(...)` cho văn bản tiếng Việt (họ tên, ghi chú, địa chỉ).
   - Luôn đặt độ dài tối đa cụ thể phù hợp (`20`, `50`, `100`, `255`), tuyệt đối không dùng `NVARCHAR(MAX)` tùy tiện.

### 4.3. Chuẩn hóa Phản hồi API (Standardized Response Envelope)
Mọi API đều trả về định dạng JSON thống nhất qua lớp `ResponseData<T>`:

```csharp
public class ResponseData<T>
{
    public int result { get; set; }           // 1: Thành công | 0: Thất bại (Logic Error) | -1: Lỗi ngoại lệ hệ thống
    public long time { get; set; }            // Unix Timestamp hiện tại (giây)
    public string dataDescription { get; set; }
    public T data { get; set; }               // Payload dữ liệu chính
    public dynamic data2nd { get; set; }      // Dữ liệu bổ trợ (phân trang, meta data)
    public error error { get; set; }          // Thông tin lỗi: { code, message }
}
```

- **Quy tắc HTTP Status Code**: 
  - Các Controller luôn bọc phản hồi trong `Ok(res)` (HTTP 200). Trạng thái xử lý thật sự nằm ở trường `result` (1, 0, -1) bên trong JSON payload.
  - Lỗi `ModelState` tự động được bắt tại Middleware/Behavior options trong `Program.cs` và format thành `ResponseData` với `result = 0`.
- **Tối ưu hóa EF Core trong Service**:
  - Luôn sử dụng `.AsNoTracking()` cho các truy vấn chỉ đọc (Get/Select).
  - Sử dụng `.ProjectTo<T>(_mapper.ConfigurationProvider)` để EF Core chỉ query đúng các cột DTO cần lấy.
  - Cập nhật trạng thái xóa mềm dùng cờ `Status = -1` (Soft Delete).

---

## 5. Hướng Dẫn Cài Đặt & Chạy Môi Trường (Setup & Getting Started)

### 5.1. Yêu cầu môi trường
- **.NET SDK**: Phiên bản .NET 8.0 trở lên.
- **Hệ quản trị CSDL**: Microsoft SQL Server 2019 / 2022 hoặc Azure SQL Edge.
- **IDE khuyên dùng**: Visual Studio 2022 (với Workload ASP.NET and web development) hoặc JetBrains Rider / VS Code.

### 5.2. Khởi tạo Cơ sở dữ liệu
Chạy các file script SQL theo thứ tự:
1. `01_Init_DB.sql`: Khởi tạo database `OperationManagementDB` và toàn bộ các bảng cơ sở.
2. `09_Company.sql`: Cập nhật cấu trúc bảng `Company`, `Factory` và `HumanResourceFactory`.
3. `insert_All_Data.sql` (hoặc các file dữ liệu tương ứng trong thư mục dự án): Nạp dữ liệu ban đầu cho các bảng danh mục (Trạm cân, nông trường, loại xe, tài khoản).

### 5.3. Cấu hình ứng dụng
Chỉnh sửa chuỗi kết nối Database và cấu hình JWT trong file `API_Transport_Management.WebApi/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "MainConnectString": "Server=localhost;Database=OperationManagementDB;User=sa;Password=REPLACE_WITH_YOUR_DB_PASSWORD;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Issuer": "https://website.com/",
    "Audience": "https://website.com/",
    "Key": "SecretKeyDoNotSharePublicly..."
  }
}
```

### 5.4. Lệnh Scaffold CSDL khi thay đổi DB (Database-First)
Mỗi khi có cập nhật bảng hoặc cột mới trong SQL Server, mở **Package Manager Console** (hoặc Terminal tại thư mục `API_Transport_Management.Data`) và chạy lệnh sau để cập nhật lại Entity:

```powershell
Scaffold-DbContext "Server=localhost;Database=OperationManagementDB;User=sa;Password=REPLACE_WITH_YOUR_DB_PASSWORD;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -outputdir Entities -context MainDbContext -contextdir EF -DataAnnotations -Force
```

### 5.5. Khởi chạy ứng dụng
Chạy ứng dụng bằng lệnh:
```bash
cd API_Transport_Management/API_Transport_Management.WebApi
dotnet run
```
Truy cập Swagger UI để test API tại địa chỉ:
`https://localhost:<port>/swagger/index.html`

---

## 6. Lộ Trình & Hạng Mục Cần Tiếp Tục Phát Triển (Roadmap)

Dành cho các lập trình viên tiếp tục hoàn thiện dự án:

1. **Hoàn thiện các Controller & Service còn thiếu**:
   - Hiện thực hóa đầy đủ CRUD cho các thực thể đã có sẵn bảng trong DB: `Company`, `HumanResourceFactory`, `TripExpense` (kê khai & duyệt chi phí), `VehicleHandoverRecord` (bàn giao xe), `IncidentReport` (báo cáo sự cố) và `MaintenanceRecord` (bảo dưỡng xe).
2. **Nâng cấp tính năng Tuyến đường & Bản đồ (Waypoints/GPS)**:
   - Xây dựng module tính toán khoảng cách tự động qua bản đồ số (Google Maps Distance Matrix API / OSRM) dựa trên danh sách trạm dừng `stops` và `coordinates` đã lưu trong `StandardRoute`.
3. **Module Thông báo & Thời gian thực (Real-time tracking)**:
   - Tích hợp SignalR hoặc Webhook để thông báo lập tức khi có sự cố phát sinh (`IncidentReport`) hoặc khi phiếu điều xe được phê duyệt.
4. **Chuẩn hóa cấu trúc thư mục Utilities**:
   - Chuyển file `QueryableExtensions.cs` từ thư mục `Ultilities` sang thư mục `ExtensionMethods` và đổi tên thành `QueryableExtensionMethod.cs` để đồng nhất với quy chuẩn dự án.

---
*Dự án thuộc hệ sinh thái EcoTech 2A. Mọi thắc mắc về nghiệp vụ và kiến trúc xin vui lòng tham khảo thêm file `architecture_rules.md` hoặc liên hệ Lead Developer phụ trách.*


## Cấu hình bản chia sẻ

Bản này đã loại cấu hình môi trường, Git, log, output build và tài liệu nội bộ. Tạo appsettings riêng trước khi chạy. Các khóa trong Encryptor.cs chỉ là giá trị mẫu; cần thay bằng khóa riêng, không dùng để giải mã dữ liệu hệ thống gốc.
