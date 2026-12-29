using API_Transport_Management.Models.Common;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using static API_Transport_Management.Application.Ultilities.SendSmsVnpt;

namespace API_Transport_Management.Application.Ultilities;

public interface ISendSmsVnpt
{
    Task<bool> SendAccountMessage(string phone, string message);
    Task<ResponseDataESMS> SendSmsList(string reqId, string templateId, List<Params> paramObjs, string mobileList);
}

/// <summary>Gửi SMS bằng HttpClientFactory; không log nội dung hoặc thông tin xác thực.</summary>
public class SendSmsVnpt : ISendSmsVnpt
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptions<Config_EsmsConfig> _options;

    public SendSmsVnpt(IHttpClientFactory httpClientFactory, IOptions<Config_EsmsConfig> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options;
    }

    public const string DEFAULT_SUB_BRANDNAME = "ECOTECH 2A";

    public async Task<bool> SendAccountMessage(string phone, string message)
    {
        if (string.IsNullOrWhiteSpace(message) || string.IsNullOrWhiteSpace(_options.Value.AccountMessageTemplateId))
            return false;
        // The configured template receives the full message; do not infer templates by parsing OTP/password text.
        var result = await SendSmsList(Guid.NewGuid().ToString("N"), _options.Value.AccountMessageTemplateId,
            [new Params { NUM = "1", CONTENT = message }], phone);
        return result.result == 1;
    }

    public async Task<ResponseDataESMS> SendSmsList(string reqId, string templateId, List<Params> paramObjs, string mobileList)
    {
        try
        {
            var config = _options.Value;
            if (!Uri.TryCreate(config.URIAPI, UriKind.Absolute, out var endpoint) ||
                (endpoint.Scheme != Uri.UriSchemeHttp && endpoint.Scheme != Uri.UriSchemeHttps) ||
                !string.IsNullOrEmpty(endpoint.UserInfo) ||
                string.IsNullOrWhiteSpace(config.LABELID) || string.IsNullOrWhiteSpace(config.CONTRACTID) ||
                string.IsNullOrWhiteSpace(config.CONTRACTTYPEID) || string.IsNullOrWhiteSpace(config.AGENTID) ||
                string.IsNullOrWhiteSpace(config.APIUSER) || string.IsNullOrWhiteSpace(config.APIPASS) ||
                string.IsNullOrWhiteSpace(config.USERNAME) || string.IsNullOrWhiteSpace(config.DATACODING))
                return SmsFailure(400, "Chưa cấu hình đầy đủ dịch vụ SMS VNPT.");
            if (string.IsNullOrWhiteSpace(reqId) || string.IsNullOrWhiteSpace(templateId) ||
                paramObjs == null || paramObjs.Count == 0 ||
                paramObjs.Any(x => x == null || !int.TryParse(x.NUM, out var number) || number <= 0 || x.CONTENT == null))
                return SmsFailure(400, "Tham số gửi SMS không hợp lệ.");
            if (paramObjs.Select(x => int.Parse(x.NUM)).Distinct().Count() != paramObjs.Count)
                return SmsFailure(400, "Danh sách tham số SMS bị trùng số thứ tự.");

            var normalizedMobiles = NormalizeMobileList(mobileList, config.CountryCallingCode);
            if (normalizedMobiles == null)
                return SmsFailure(400, "Danh sách số điện thoại nhận SMS không hợp lệ.");

            var request = new Req_SendSmsList
            {
                RQST = new Req_SendSmsList.Req_GetBody
                {
                    name = "send_sms_list", REQID = reqId, LABELID = config.LABELID,
                    CONTRACTTYPEID = config.CONTRACTTYPEID, CONTRACTID = config.CONTRACTID,
                    TEMPLATEID = templateId, PARAMS = paramObjs, SCHEDULETIME = config.SCHEDULETIME,
                    MOBILELIST = normalizedMobiles, ISTELCOSUB = config.ISTELCOSUB, AGENTID = config.AGENTID,
                    APIUSER = config.APIUSER, APIPASS = config.APIPASS, USERNAME = config.USERNAME,
                    DATACODING = config.DATACODING
                }
            };

            using var client = _httpClientFactory.CreateClient(nameof(SendSmsVnpt));
            client.Timeout = TimeSpan.FromMinutes(1);
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint);
            httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpRequest.Content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            using var response = await client.SendAsync(httpRequest);
            if (!response.IsSuccessStatusCode)
                return SmsFailure((int)response.StatusCode, "Dịch vụ SMS trả về lỗi HTTP.");

            var payload = JsonConvert.DeserializeObject<ResSendSmsList>(await response.Content.ReadAsStringAsync());
            if (payload?.RPLY == null || !int.TryParse(payload.RPLY.ERROR, out var providerCode))
                return SmsFailure(502, "Dịch vụ SMS trả về dữ liệu không hợp lệ.");
            return new ResponseDataESMS
            {
                result = providerCode == 0 ? 1 : 0,
                error = new ResponseDataESMS.errorESMS
                {
                    code = providerCode,
                    // Provider descriptions can echo phone numbers or message contents.
                    message = providerCode == 0 ? "Gửi SMS thành công." : "Dịch vụ SMS từ chối yêu cầu gửi."
                }
            };
        }
        catch (TaskCanceledException)
        {
            return SmsFailure(504, "Hết thời gian chờ dịch vụ SMS.", true);
        }
        catch (Exception)
        {
            return SmsFailure(500, "Không thể gửi SMS. Vui lòng kiểm tra cấu hình và kết nối dịch vụ.", true);
        }
    }

    private static string NormalizeMobileList(string mobileList, string callingCode)
    {
        if (string.IsNullOrWhiteSpace(mobileList) || string.IsNullOrWhiteSpace(callingCode) ||
            !callingCode.All(char.IsAsciiDigit) || callingCode.Length > 3)
            return null;
        var numbers = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in mobileList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var mobile = item.Replace(" ", string.Empty).Replace("-", string.Empty);
            if (mobile.StartsWith('+')) mobile = mobile[1..];
            else if (mobile.StartsWith("00", StringComparison.Ordinal)) mobile = mobile[2..];
            else if (mobile.StartsWith('0')) mobile = callingCode + mobile[1..];
            else if (!mobile.StartsWith(callingCode, StringComparison.Ordinal)) mobile = callingCode + mobile;
            if (mobile.Length < 8 || mobile.Length > 15 || !mobile.All(char.IsAsciiDigit)) return null;
            numbers.Add(mobile);
        }
        return numbers.Count == 0 ? null : string.Join(',', numbers);
    }

    private static ResponseDataESMS SmsFailure(int code, string message, bool exception = false) => new()
    {
        result = exception ? -1 : 0,
        error = new ResponseDataESMS.errorESMS { code = code, message = message }
    };

    public static class TemplateId
    {
        public const string NOTICE_EXTENSION_OF_USE = "1288368";
        public const string THANK_CUSTOMER_FEEDBACK = "1288430";
        public const string NOTICE_ORDER_APPROVE = "1270501";
        public const string NOTICE_ACCOUNT_EXTENSION_OF_USE_SUCCESS = "1288432";
        public const string NOTICE_ACCOUNT_CHANGE_PERMISSION = "1288435";
        public const string NOTICE_SYSTEM_UPDATE_NEW_VERSION = "1288437";
        public const string NOTICE_ACCOUNT_LOCK = "1288438";
        public const string NOTICE_ACCOUNT_ACTIVE_SUCCESS = "1270491";
        public const string NOTICE_ACCOUNT_ACTIVE_SUCCESS_CHECK_EMAIL = "1270490";
        public const string NOTICE_NEW_MEMBER_REGISTER = "1270489";
        public const string NOTICE_VERTIFY_CODE = "1270488";
        public const string NOTICE_NEW_ORDER = "1270487";
        public const string NOTICE_INFO_ACCOUNT_LOGIN = "1265376";
        public const string HAPPY_NEW_YEAR = "1288357";
        public const string NOTICE_YOUR_ID = "1288365";
        public const string NOTICE_STATUS_ORDER = "1288366";
        public const string NOTICE_ORDER_NEW = "1273674";
        public const string NOTICE_NEW_PASSWORD = "1273673";
        public const string NOTICE_INFO_LOGIN_USER_PASS = "1288367";
        public const string NOTICE_YOUR_PLOT_ID_SURVEY_SUCCESS = "1273672";
    }

    public class ResSendSmsList
    {
        public ResGetBody RPLY { get; set; }
        public class ResGetBody
        {
            public string name { get; set; }
            public string ERROR { get; set; }
            public string ERROR_DESC { get; set; }
        }
    }

    public class ResponseDataESMS
    {
        public int result { get; set; }
        public long time { get; set; } = Utilities.Utilities.CurrentTimeSeconds();
        public string dataDescription { get; set; } = string.Empty;
        public dynamic data { get; set; }
        public errorESMS error { get; set; } = new();
        public class errorESMS
        {
            public int code { get; set; }
            public string message { get; set; } = string.Empty;
        }
    }

    public class Req_SendSmsList
    {
        public Req_GetBody RQST { get; set; }
        public class Req_GetBody
        {
            public string name { get; set; }
            public string REQID { get; set; }
            public string LABELID { get; set; }
            public string CONTRACTTYPEID { get; set; }
            public string CONTRACTID { get; set; }
            public string TEMPLATEID { get; set; }
            public List<Params> PARAMS { get; set; }
            public string SCHEDULETIME { get; set; }
            public string MOBILELIST { get; set; }
            public string ISTELCOSUB { get; set; }
            public string AGENTID { get; set; }
            public string APIUSER { get; set; }
            public string APIPASS { get; set; }
            public string USERNAME { get; set; }
            public string DATACODING { get; set; }
        }
    }

    public class Params
    {
        public string NUM { get; set; }
        public string CONTENT { get; set; }
    }
    public enum EN_ContractTypeId { CSKH = 1, QC = 2 }
    public enum EN_DataCoding { NoVietnameseAccents = 0, VietnameseAccents = 8 }
}
