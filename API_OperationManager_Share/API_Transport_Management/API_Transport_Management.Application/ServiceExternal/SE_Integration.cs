using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace API_Transport_Management.Application.ServiceExternal;

public interface ISE_Integration
{
    Task<ResponseData<MRes_Integration_Token>> GetToken(MReq_Integration_Connection connection,
        bool forceRenew = false, CancellationToken cancellationToken = default);

    Task<ResponseData<MRes_Integration_Ack>> Send(MReq_Integration_Connection connection,
        MReq_Integration_Event message, CancellationToken cancellationToken = default);
}

/// <summary>
/// Đăng nhập và gửi sự kiện qua HTTP theo cùng định dạng API cho mọi dự án nhận; không truy vấn DB.
/// </summary>
public class SE_Integration : ISE_Integration
{
    public const string CredentialPurpose = "Integration.Credentials.v1";
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IDataProtector _protector;
    private readonly IMemoryCache _cache;
    private readonly ConcurrentDictionary<int, SemaphoreSlim> _tokenLocks = new();

    public SE_Integration(IHttpClientFactory httpClientFactory, IDataProtectionProvider provider, IMemoryCache cache)
    {
        _httpClientFactory = httpClientFactory;
        _protector = provider.CreateProtector(CredentialPurpose);
        _cache = cache;
    }

    /// <summary>
    /// Lấy token đăng nhập và lưu tạm theo từng Supplier; đổi URL, tài khoản hoặc mật khẩu thì đăng nhập lại
    /// thay vì dùng token cũ.
    /// </summary>
    public async Task<ResponseData<MRes_Integration_Token>> GetToken(MReq_Integration_Connection connection,
        bool forceRenew = false, CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<MRes_Integration_Token>();

        try
        {
            var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
                $"{connection.BaseUrl}\n{connection.Username}\n{connection.ProtectedPassword}")));
            var cacheKey = $"Integration.Token:{connection.SupplierId}:{fingerprint}";
            if (!forceRenew && _cache.TryGetValue(cacheKey, out MRes_Integration_Token cached))
            {
                res.data = cached;
                res.result = 1;

                return res;
            }

            var tokenLock = _tokenLocks.GetOrAdd(connection.SupplierId, _ => new SemaphoreSlim(1, 1));
            await tokenLock.WaitAsync(cancellationToken);
            try
            {
                if (!forceRenew && _cache.TryGetValue(cacheKey, out cached))
                {
                    res.data = cached;
                    res.result = 1;

                    return res;
                }

                _cache.Remove(cacheKey);
                var password = _protector.Unprotect(connection.ProtectedPassword);
                var url = QueryHelpers.AddQueryString(connection.BaseUrl.TrimEnd('/') + "/Integration/Login",
                    new Dictionary<string, string>
                    {
                        ["UserName"] = connection.Username,
                        ["Password"] = password
                    });

                using var client = _httpClientFactory.CreateClient(nameof(SE_Integration));
                using var response = await client.PostAsync(url, null, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    res.error.code = 502;
                    res.error.message = $"Đăng nhập hệ thống nhận không thành công (HTTP {(int)response.StatusCode}).";

                    return res;
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                var login = JsonConvert.DeserializeObject<ResponseData<MRes_Integration_Token>>(json);
                if (login == null || login.result != 1 || string.IsNullOrWhiteSpace(login.data?.AccessToken))
                {
                    res.error.code = 502;
                    res.error.message = "Hệ thống nhận chưa xác nhận đăng nhập hoặc không trả AccessToken theo contract.";

                    return res;
                }

                var expiresAt = login.data.ExpiresAt ?? DateTimeOffset.UtcNow.AddMinutes(30);
                var handler = new JwtSecurityTokenHandler();

                if (handler.CanReadToken(login.data.AccessToken))
                {
                    var token = handler.ReadJwtToken(login.data.AccessToken);
                    if (token.Payload.Expiration.HasValue)
                        expiresAt = DateTimeOffset.FromUnixTimeSeconds(token.Payload.Expiration.Value);
                }

                expiresAt = expiresAt.AddSeconds(-30);

                if (expiresAt <= DateTimeOffset.UtcNow)
                {
                    res.error.code = 502;
                    res.error.message = "Hệ thống nhận trả token đã hết hạn hoặc sắp hết hạn.";

                    return res;
                }

                login.data.ExpiresAt = expiresAt;
                _cache.Set(cacheKey, login.data, expiresAt);
                res.data = login.data;
                res.result = 1;
            }
            finally
            {
                tokenLock.Release();
            }
        }
        catch (OperationCanceledException)
        {
            res.error.code = 408;
            res.error.message = "Yêu cầu đăng nhập đã hết thời gian hoặc bị hủy.";
        }
        catch (CryptographicException)
        {
            res.error.code = 400;
            res.error.message = "Không giải mã được mật khẩu tích hợp; vui lòng cấu hình lại mật khẩu.";
        }
        catch (Exception)
        {
            // Lỗi HTTP có thể chứa URL kèm mật khẩu trong query; không trả hoặc ghi log chi tiết lỗi này để tránh lộ mật khẩu.
            res.result = -1;
            res.error.code = 500;
            res.error.message = "Không thể đăng nhập hệ thống nhận; kiểm tra cấu hình kết nối và contract API.";
        }
        return res;
    }

    /// <summary>
    /// Gửi sự kiện bằng JSON body tới Integration/Receive; lỗi 401 thì đăng nhập lại và gửi thêm một lần, giữ nguyên EventId/dữ liệu.
    /// </summary>
    public async Task<ResponseData<MRes_Integration_Ack>> Send(MReq_Integration_Connection connection,
        MReq_Integration_Event message, CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<MRes_Integration_Ack>();

        try
        {
            var url = connection.BaseUrl.TrimEnd('/') + "/Integration/Receive";
            var payload = JsonConvert.SerializeObject(new { JsonData = JsonConvert.SerializeObject(message) });
            using var client = _httpClientFactory.CreateClient(nameof(SE_Integration));
            for (var attempt = 0; attempt < 2; attempt++)
            {
                var token = await GetToken(connection, attempt == 1, cancellationToken);

                if (token.result != 1)
                {
                    res.result = token.result;
                    res.error = token.error;

                    return res;
                }

                using var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.data.AccessToken);
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
                using var response = await client.SendAsync(request, cancellationToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized && attempt == 0)
                    continue;

                if (!response.IsSuccessStatusCode)
                {
                    res.error.code = 502;
                    res.error.message = $"Hệ thống nhận chưa lưu sự kiện (HTTP {(int)response.StatusCode}).";

                    return res;
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                var received = JsonConvert.DeserializeObject<ResponseData<MRes_Integration_Ack>>(json);

                if (received?.error?.code == 401 && attempt == 0)
                    continue;

                if (received != null && received.result != 1)
                {
                    res.result = received.result;
                    res.error.code = received.error != null && received.error.code >= 400 ? received.error.code : 502;
                    res.error.message = string.IsNullOrWhiteSpace(received.error?.message)
                        ? "Hệ thống nhận từ chối đồng bộ sự kiện."
                        : received.error.message;
                    return res;
                }

                if (received == null || received.data?.EventId != message.EventId)
                {
                    res.error.code = 502;
                    res.error.message = "Hệ thống nhận chưa xác nhận lưu thành công đúng EventId theo contract.";

                    return res;
                }

                res.data = received.data;
                res.result = 1;

                return res;
            }
        }
        catch (OperationCanceledException)
        {
            res.error.code = 408;
            res.error.message = "Yêu cầu gửi đã hết thời gian hoặc bị hủy; có thể gửi lại cùng EventId.";
        }
        catch (Exception)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = "Không thể gửi sự kiện; kiểm tra kết nối và contract API của hệ thống nhận.";
        }
        return res;
    }
}
