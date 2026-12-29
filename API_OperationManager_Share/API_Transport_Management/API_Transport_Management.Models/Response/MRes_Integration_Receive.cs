namespace API_Transport_Management.Models.Response;

/// <summary>Ánh xạ nguồn sang ID DV sau khi cả lô được lưu thành công; không trả dữ liệu đăng nhập.</summary>
public class MRes_Integration_Receive
{
    public int Id { get; set; }
    public int ExternalId { get; set; }
    public string ExternalType { get; set; }
}

/// <summary>Xác nhận nhận toàn phiếu; không dùng DTO ánh xạ int của dữ liệu nền cho ID phiếu long.</summary>
public class MRes_Integration_WeightTicketReceive
{
    public long Id { get; set; }
    public int ExternalId { get; set; }
    public string ExternalType { get; set; }
    public int TransportVehicleTripId { get; set; }
    public DateTime SnapshotAt { get; set; }
}
