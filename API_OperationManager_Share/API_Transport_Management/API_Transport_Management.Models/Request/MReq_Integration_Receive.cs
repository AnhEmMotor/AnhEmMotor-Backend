#nullable enable annotations

namespace API_Transport_Management.Models.Request;

/// <summary>Nhận một lô dữ liệu nguồn qua JSON body; JsonData chứa chuỗi JSON mảng đối tượng theo từng API.</summary>
public class MReq_Integration_Receive
{
    public int SupplierId { get; set; }
    public string JsonData { get; set; }
}

/// <summary>Khóa nguồn có thể bằng 0 hoặc âm; ID nội bộ DV được Service tra trong đúng Supplier.</summary>
public class MReq_Integration_Reference
{
    public int? ExternalId { get; set; }
    public string ExternalType { get; set; }
}

/// <summary>Loại mủ sau cân; nhận lại ghi đè tên/trạng thái và giữ ID cùng liên kết phiếu cân DV.</summary>
public class MReq_Integration_TypeLatex : MReq_Integration_Reference
{
    public string Name { get; set; }
    public short Status { get; set; } = 1;
}

/// <summary>Đơn vị nguồn đã chuyển sang bộ loại đơn vị của DV; đồng bộ lại thay toàn bộ field trong model.</summary>
public class MReq_Integration_BusinessUnit : MReq_Integration_Reference
{
    public string Name { get; set; }
    public string? ShortName { get; set; }
    public int Type { get; set; }
    public string? AddressText { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Polygon { get; set; }
    public short Status { get; set; } = 1;
}

/// <summary>Hồ sơ tạo Account CUS; username và mật khẩu được tạo lại từ Phone mỗi lần nhận, không cấp quyền.</summary>
public class MReq_Integration_Account : MReq_Integration_Reference
{
    public DateOnly? Birthday { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Phone { get; set; }
    public string? Email { get; set; }
    public string? AddressText { get; set; }
    public bool IsDriver { get; set; }
    public string? QrCode { get; set; }
    public short? Gender { get; set; }
    public string? IdCard { get; set; }
    public string? TaxNumber { get; set; }
    public string? Position { get; set; }
    public string? Remark { get; set; }
    public short Status { get; set; } = 1;
}

/// <summary>Xe nguồn; BusinessUnitObj bắt buộc, DriverObj null để bỏ tài xế mặc định. Không tạo sự kiện Outbox.</summary>
public class MReq_Integration_TransportVehicle : MReq_Integration_Reference
{
    public string? Code { get; set; }
    public string? LicensePlate { get; set; }
    public short Type { get; set; }
    public string? TypeCar { get; set; }
    public float? VehicleTonnage { get; set; }
    public float? VehicleWeight { get; set; }
    public int? Odometer { get; set; }
    public float? FuelConsumption { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageList { get; set; }
    public string? Remark { get; set; }
    public short Sort { get; set; }
    public short Status { get; set; } = 1;
    public MReq_Integration_Reference BusinessUnitObj { get; set; }
    public MReq_Integration_Reference? DriverObj { get; set; }
}

/// <summary>Toàn phiếu nguồn; SnapshotAt là mốc chụp UTC chính xác mili giây, không phải ngày cân.</summary>
public class MReq_Integration_WeightTicket : MReq_Integration_Reference
{
    public string TicketCode { get; set; }
    public DateTime WeighingDate { get; set; }
    public byte TicketType { get; set; }

    public decimal NetWeight { get; set; }
    public decimal DeductionKg { get; set; }

    public string? Note { get; set; }
    public short Status { get; set; }
    public DateTimeOffset SnapshotAt { get; set; }

    public MReq_Integration_Reference TransportObj { get; set; }
    public MReq_Integration_Reference? TransportVehicleObj { get; set; }

    /// <summary>Bắt buộc gửi đầy đủ và có ít nhất một chi tiết chưa xóa, kể cả gửi lại; null/rỗng bị từ chối.</summary>
    public List<MReq_Integration_WeightTicketDetail> DetailObjs { get; set; }
}

/// <summary>Một lần cân nguồn; giữ số kg VL đã tính và ánh xạ loại mủ riêng tại DV.</summary>
public class MReq_Integration_WeightTicketDetail
{
    public int? ExternalId { get; set; }
    public int WeightPhase { get; set; }

    public decimal WeightReadingKg { get; set; }
    public MReq_Integration_Reference? TypeLatexObj { get; set; }

    public decimal GoodsWeightKg { get; set; }
    public DateTime WeighingTime { get; set; }
    public short Status { get; set; }
}
