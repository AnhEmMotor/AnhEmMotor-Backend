namespace API_Transport_Management.Models.Response;

/// <summary>
/// Thông tin và trạng thái gửi của một sự kiện; không kèm nội dung JSON để danh sách nhẹ hơn.
/// </summary>
public class MRes_IntegrationOutbox
{
    public long Id { get; set; }
    public Guid EventId { get; set; }
    public int SupplierId { get; set; }
    public int EntityId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? NextAttemptAt { get; set; }
    public DateTime? LockedUntil { get; set; }
    public string EntityType { get; set; }
    public string EventType { get; set; }
    public int PayloadVersion { get; set; }
    public short Status { get; set; }
    public int AttemptCount { get; set; }
    public string LastError { get; set; }
}

/// <summary>
/// Chi tiết một sự kiện, kèm nội dung JSON đã lưu để kiểm tra dữ liệu đồng bộ.
/// </summary>
public class MRes_IntegrationOutbox_Detail : MRes_IntegrationOutbox
{
    public string Payload { get; set; }
}

/// <summary>
/// Kết quả gửi các sự kiện được chọn; sự kiện đã Sent được trả lại mà không gửi HTTP lần nữa.
/// </summary>
public class MRes_IntegrationOutbox_Process
{
    public int ClaimedCount { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public List<MRes_IntegrationOutbox> Results { get; set; } = [];
}
