namespace API_Transport_Management.Models.Enums;

/// <summary>
/// Trạng thái gửi sự kiện trong hàng đợi đồng bộ.
/// </summary>
public enum EN_IntegrationOutbox_Status : short
{
    /// <summary>
    /// Đã ghi vào hàng đợi, chờ gửi.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Một request đang giữ quyền xử lý sự kiện.
    /// </summary>
    Processing = 1,

    /// <summary>
    /// Hệ thống nhận đã xác nhận lưu thành công đúng EventId.
    /// </summary>
    Sent = 2,

    /// <summary>
    /// Gửi thất bại hoặc chưa nhận được xác nhận hợp lệ; có thể gửi lại.
    /// </summary>
    Failed = 3
}
