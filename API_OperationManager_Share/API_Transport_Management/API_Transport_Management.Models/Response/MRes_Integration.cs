#nullable enable annotations

using API_Transport_Management.Models.Common;

namespace API_Transport_Management.Models.Response;

/// <summary>
/// Token do API Integration/Login của hệ thống nhận cấp, dùng để gửi sự kiện; không trả ra API quản trị.
/// </summary>
public class MRes_Integration_Token
{
    public string AccessToken { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
}

/// <summary>
/// Xác nhận đúng EventId; khi tạo Trip phải trả ID đích, loại bản ghi và mã do bên nhận cấp.
/// </summary>
public class MRes_Integration_Ack
{
    public Guid EventId { get; set; }
    public string ExternalId { get; set; }
    public string ExternalType { get; set; }
    public string Code { get; set; }
}

/// <summary>
/// Đơn vị kèm theo xe/chuyến; đối chiếu nguồn bằng ExternalId/ExternalType trong Supplier của sự kiện.
/// Type là loại đơn vị DV, độc lập với ExternalType. Khóa nguồn có thể null với dữ liệu tạo tại DV.
/// </summary>
public class MRes_Integration_BusinessUnit
{
    public int Id { get; set; }
    public int? ExternalId { get; set; }
    public string? ExternalType { get; set; }
    public int Type { get; set; }
    public string Name { get; set; }
}

/// <summary>Tài xế với ID DV và khóa nguồn nullable; không gửi thông tin đăng nhập hoặc hồ sơ nhạy cảm.</summary>
public class MRes_Integration_Driver : Res_CustomIdName
{
    public int? ExternalId { get; set; }
    public string? ExternalType { get; set; }
}

/// <summary>
/// Dữ liệu xe tại thời điểm phát sinh sự kiện để gửi đồng bộ; khối lượng tính bằng kg, công-tơ-mét bằng km, mức tiêu hao
/// bằng lít/100 km.
/// </summary>
public class MRes_Integration_Vehicle
{
    public int Id { get; set; }
    public int? ExternalId { get; set; }
    public string? ExternalType { get; set; }
    public int SupplierId { get; set; }
    public int BusinessUnitId { get; set; }
    public int? DriverId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }
    public string Code { get; set; }
    public string LicensePlate { get; set; }
    public short Type { get; set; }
    public string TypeCar { get; set; }
    public float? VehicleTonnage { get; set; }
    public float? VehicleWeight { get; set; }
    public int? Odometer { get; set; }
    public float? FuelConsumption { get; set; }
    public string ImageUrl { get; set; }
    public string ImageList { get; set; }
    public string Remark { get; set; }
    public short Sort { get; set; }
    public short Status { get; set; }
    public MRes_Integration_BusinessUnit BusinessUnitObj { get; set; }
    public MRes_Integration_Driver? DriverObj { get; set; }
}

/// <summary>
/// Dữ liệu chuyến tại thời điểm phát sinh sự kiện; kèm yêu cầu và khối lượng mủ dự kiến theo từng yêu cầu.
/// Các ID là ID phía DV. Không gửi sự kiện riêng cho Request, Location hoặc Account.
/// </summary>
public class MRes_Integration_Trip
{
    public int Id { get; set; }
    /// <summary>Liên kết bản ghi đích; null khi tạo mới, gửi lại trong snapshot Updated.</summary>
    public int? ExternalId { get; set; }
    public string? ExternalType { get; set; }
    public int SupplierId { get; set; }
    public int BusinessUnitId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedBy { get; set; }
    public string Code { get; set; }
    public int Type { get; set; }
    public bool IsDirect { get; set; }
    public float Distance { get; set; }
    public short Status { get; set; }
    public MRes_Integration_BusinessUnit BusinessUnitObj { get; set; }
    public List<MRes_Integration_TripRequest> RequestObjs { get; set; } = [];
    public List<MRes_Integration_TripVehicle> VehicleObjs { get; set; } = [];
    public List<MRes_Integration_TripLocation> LocationObjs { get; set; } = [];
}

/// <summary>Request còn được phân công, kèm hai khối lượng dự tính; bao gồm Request ngầm của Trip trực tiếp.</summary>
public class MRes_Integration_TripRequest
{
    public int TransportRequestId { get; set; }
    public int BusinessUnitId { get; set; }
    public decimal? WeightWater { get; set; }
    public decimal? WeightImpurity { get; set; }
}

/// <summary>
/// Xe và tài xế được phân công cho chuyến; Id là ID phân công DV. TransportVehicleExternalId/ExternalType
/// thuộc xe, không thuộc phân công; khóa nguồn có thể null với dữ liệu tạo tại DV.
/// </summary>
public class MRes_Integration_TripVehicle
{
    public int Id { get; set; }
    public int TransportVehicleId { get; set; }
    public int? TransportVehicleExternalId { get; set; }
    public string? TransportVehicleExternalType { get; set; }
    public int DriverId { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string Code { get; set; }
    public string LicensePlate { get; set; }
    public short Status { get; set; }
    public MRes_Integration_Driver DriverObj { get; set; }
}

/// <summary>
/// Thông tin một điểm trong lộ trình tại thời điểm phát sinh sự kiện, gồm thứ tự và đơn vị quản lý; chỉ gửi kèm
/// chuyến, không đồng bộ danh mục Location riêng.
/// </summary>
public class MRes_Integration_TripLocation
{
    public int Id { get; set; }
    public int TransportLocationId { get; set; }
    public int Sort { get; set; }
    public string Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public MRes_Integration_BusinessUnit BusinessUnitObj { get; set; }
}
