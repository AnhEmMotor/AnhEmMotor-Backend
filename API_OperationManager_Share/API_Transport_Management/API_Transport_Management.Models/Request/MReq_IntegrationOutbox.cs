namespace API_Transport_Management.Models.Request;

/// <summary>
/// Dữ liệu để Service nghiệp vụ tạo sự kiện trong hàng đợi; không nhận trực tiếp từ API.
/// </summary>
public class MReq_IntegrationOutbox_Create
{
    public int SupplierId { get; set; }
    public int EntityId { get; set; }
    public string EntityType { get; set; }
    public string EventType { get; set; } = "Created";
    public int PayloadVersion { get; set; } = 1;
    public string JsonData { get; set; }
}

/// <summary>
/// Bộ lọc hàng đợi đồng bộ; trả tất cả sự kiện thuộc Supplier được phép xem và khớp bộ lọc, không kèm nội
/// dung JSON đã gửi.
/// </summary>
public class MReq_IntegrationOutbox_FullParam
{
    public string SequenceStatus { get; set; }
    public long? Id { get; set; }
    public int SupplierId { get; set; }
    public int? EntityId { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public string EntityType { get; set; }
    public string EventType { get; set; }
}

/// <summary>
/// Gửi các sự kiện được chọn bằng ID Outbox phân tách dấu phẩy, ví dụ 1,2,3; tối đa 20 ID khác nhau.
/// </summary>
public class MReq_IntegrationOutbox_SendPending
{
    public string SequenceIds { get; set; }
    public int SupplierId { get; set; }
}
