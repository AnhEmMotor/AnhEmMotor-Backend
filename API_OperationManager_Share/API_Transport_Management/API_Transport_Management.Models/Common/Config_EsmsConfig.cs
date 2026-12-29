namespace API_Transport_Management.Models.Common;

/// <summary>Cấu hình kết nối SMS VNPT; các giá trị bí mật không được trả về API.</summary>
public class Config_EsmsConfig
{
    public string URIAPI { get; set; }
    public string LABELID { get; set; }
    public string CONTRACTID { get; set; }
    public string AGENTID { get; set; }
    public string SCHEDULETIME { get; set; }
    public string ISTELCOSUB { get; set; }
    public string APIUSER { get; set; }
    public string APIPASS { get; set; }
    public string USERNAME { get; set; }
    public string DATACODING { get; set; }
    public string CONTRACTTYPEID { get; set; }

    /// <summary>Template VNPT đã đăng ký, nhận toàn bộ thông báo tại tham số 1.</summary>
    public string AccountMessageTemplateId { get; set; }

    /// <summary>Mã quốc gia khi số điện thoại ở dạng nội địa; mặc định theo BE nguồn.</summary>
    public string CountryCallingCode { get; set; } = "84";
}
