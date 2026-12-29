namespace API_Transport_Management.Models.Response;

/// <summary>
/// Cấu hình đồng bộ được phép hiển thị; chỉ báo đã có mật khẩu hay chưa, không trả mật khẩu hoặc token.
/// </summary>
public class MRes_Supplier_SyncConfig
{
    public int SupplierId { get; set; }
    public bool SyncEnabled { get; set; }
    public string SyncBaseUrl { get; set; }
    public string SyncUsername { get; set; }
    public bool HasPassword { get; set; }
}
