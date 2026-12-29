namespace API_Transport_Management.Models.Request;

/// <summary>
/// Thông tin kết nối để đăng nhập và gửi sự kiện; chỉ dùng nội bộ, không trả ra API hoặc ghi log.
/// </summary>
public class MReq_Integration_Connection
{
    public int SupplierId { get; set; }
    public string BaseUrl { get; set; }
    public string Username { get; set; }
    public string ProtectedPassword { get; set; }
}

/// <summary>
/// Định dạng sự kiện dùng chung cho các dự án nhận; chuyển thành chuỗi JSON trong field JsonData của JSON body tới
/// Integration/Receive.
/// </summary>
public class MReq_Integration_Event
{
    public Guid EventId { get; set; }
    public int EntityId { get; set; }
    public DateTime OccurredAt { get; set; }
    public string EntityType { get; set; }
    public string EventType { get; set; }
    public int PayloadVersion { get; set; }
    public object Data { get; set; }
}
