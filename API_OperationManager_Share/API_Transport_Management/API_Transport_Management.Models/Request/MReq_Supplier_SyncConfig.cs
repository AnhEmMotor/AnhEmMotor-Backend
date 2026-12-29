namespace API_Transport_Management.Models.Request;

/// <summary>
/// Cấu hình gửi đồng bộ của Supplier; URL/tài khoản không truyền hoặc mật khẩu trống thì giữ giá trị hiện có.
/// </summary>
public class MReq_Supplier_SyncConfig
{
    public int SupplierId { get; set; }
    public bool SyncEnabled { get; set; }
    public string SyncBaseUrl { get; set; }
    public string SyncUsername { get; set; }
    public string SyncPassword { get; set; }
}
