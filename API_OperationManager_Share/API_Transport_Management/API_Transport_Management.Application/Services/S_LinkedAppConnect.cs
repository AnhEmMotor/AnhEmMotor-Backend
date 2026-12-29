using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_LinkedAppConnect
    {
        Task<ResponseData<MRes_LinkedAppConnect>> CreateAndSendWebHook(MReq_LinkedAppConnect request);
        Task<ResponseData<object>> AcceptAndSendWebHook(string accessToken, int id);
        Task<ResponseData<object>> RejectAndSendWebHook(string accessToken, int id);
        Task<ResponseData<object>> SyncInfoAndSendWebHook(string accessToken, int id);
        Task<ResponseData<object>> Block(string accessToken, int id);
        Task<ResponseData<object>> Cancel(string accessToken, int id);
        Task<ResponseData<MRes_LinkedAppConnect>> Update(MReq_LinkedAppConnect request);
        Task<ResponseData<object>> CreateLinkedAppConnect(string linkedAppToken, string accountToken, MReq_LinkedAppConnect_WebHook request);
        Task<ResponseData<object>> AcceptConnect(string linkedAppToken, string accountToken, MReq_LinkedAppConnect_WebHook request);
        Task<ResponseData<object>> RejectConnect(string linkedAppToken, string accountToken);
        Task<ResponseData<MRes_LinkedAppConnect>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<List<MRes_LinkedAppConnect>>> UpdateStatusList(string sequenceIds, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_LinkedAppConnect>> GetById(int id);
        Task<ResponseData<List<MRes_LinkedAppConnect>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_LinkedAppConnect>>> GetListBySequenceStatusFdateTdate(string sequenceStatus, DateTime? fDate, DateTime? tDate);
        Task<ResponseData<MRes_LinkedAppConnect>> CheckConnectLinkedApp(string accessToken, string tokenAccountInput);
    }

    public class S_LinkedAppConnect : IS_LinkedAppConnect
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public S_LinkedAppConnect(MainDbContext context, ICurrentUser actor, IHttpClientFactory clients, IConfiguration configuration, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
            _httpClientFactory = clients;
            _configuration = configuration;
        }

        private async Task<List<MRes_LinkedAppConnect>> Hydrate(List<MRes_LinkedAppConnect> rows)
        {
            if (rows.Count == 0)
            {
                return rows;
            }

            var ids = rows.Select(x => x.LinkedAppId)
                .Distinct().ToList();
            var apps = await Apps()
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .ProjectTo<MRes_LinkedApp>(_mapper.ConfigurationProvider)
                .ToDictionaryAsync(x => x.Id);
            foreach (var row in rows)
            {
                row.LinkedAppObj = apps.GetValueOrDefault(row.LinkedAppId);
            }

            return rows;
        }

        private IQueryable<LinkedApp> Apps() => _context.LinkedApps.Where(x => _currentUser.AccountType == EN_Account_Type.ADM || _context.Accounts.Any(a => a.Id == x.CreatedBy && a.SupplierId == _currentUser.SupplierId));
        private IQueryable<LinkedAppConnect> Scoped()
        {
            var apps = Apps();
            return _context.LinkedAppConnects.Where(x => apps.Any(a => a.Id == x.LinkedAppId));
        }

        private async Task<ResponseData<T>> Send<T>(LinkedApp app, string accountToken, string action, HttpMethod method)
        {
            using var client = _httpClientFactory.CreateClient("LinkedAppWebHook");
            client.Timeout = TimeSpan.FromSeconds(30);
            using var message = new HttpRequestMessage(method, new Uri(new Uri(app.ApiUri.TrimEnd('/') + "/"), $"WebHook/{action}"));
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", app.Token);
            message.Headers.Accept.Add(new("application/json"));
            message.Headers.Add("TokenApp", _configuration["TokenValidate"]);
            message.Headers.Add("TokenAccount", accountToken);
            if (method != HttpMethod.Get)
            {
                message.Content = new MultipartFormDataContent();
            }

            using var response = await client.SendAsync(message);
            if (!response.IsSuccessStatusCode)
                return new(0, 400, "Ứng dụng đối tác trả lỗi HTTP");
            var payload = JsonConvert.DeserializeObject<ResponseData<T>>(await response.Content.ReadAsStringAsync());
            if (payload == null)
                return new(0, 400, "Phản hồi ứng dụng đối tác không hợp lệ");
            if (payload.result != 1)
                return new(0, 400, "Ứng dụng đối tác chưa chấp nhận thao tác");
            return payload;
        }

        public async Task<ResponseData<MRes_LinkedAppConnect>> CreateAndSendWebHook(MReq_LinkedAppConnect request)
        {
            var res = new ResponseData<MRes_LinkedAppConnect>();
            var saved = false;
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if ((request == null) || (string.IsNullOrWhiteSpace(request.TokenAccount)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var app = await Apps()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.LinkedAppId && x.Status == 1);
                if (app == null || app.Status != 1)
                    return new(0, 400, "Ứng dụng không tồn tại hoặc đã khóa");

                if (!Uri.TryCreate(app.ApiUri, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                    return new(0, 400, "Ứng dụng chưa có API URI HTTPS hợp lệ");

                if (string.IsNullOrWhiteSpace(app.Token) || string.IsNullOrWhiteSpace(_configuration["TokenValidate"]))
                    return new(0, 400, "Chưa cấu hình token kết nối ứng dụng");
                LinkedAppConnect row;
                using (var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable))
                {
                    try
                    {
                        row = await Scoped()
                            .FirstOrDefaultAsync(x => x.LinkedAppId == request.LinkedAppId && x.TokenAccount == request.TokenAccount);
                        if (row != null)
                        {
                            if (row.Status == -2)
                            {
                                res.result = 0;
                                res.error.code = 400;
                                res.error.message = "Bạn đã chặn kết nối";
                                if (_context.Database.CurrentTransaction != null)
                                {
                                    await tx.RollbackAsync();
                                }

                                return res;
                            }

                            if (row.Status == 1)
                            {
                                res.data = (await Hydrate([_mapper.Map<MRes_LinkedAppConnect>(row)]))[0];
                                res.data2nd = null;
                                res.result = 1;
                                res.error.code = 200;
                                res.error.message = "Thành công";
                                if (_context.Database.CurrentTransaction != null)
                                {
                                    await tx.RollbackAsync();
                                }

                                return res;
                            }

                            row.Status = 0;
                            row.TypeCreate = 0;
                            row.UpdatedAt = DateTime.Now;
                            row.UpdatedBy = _currentUser.AccountId;
                        }
                        else
                        {
                            row = new()
                            {
                                Id = await _context.LinkedAppConnects.AsNoTracking()
                                    .OrderByDescending(x => x.Id)
                                    .Select(x => x.Id)
                                    .FirstOrDefaultAsync() + 1,
                                TypeCreate = 0,
                                LinkedAppId = request.LinkedAppId,
                                TokenAccount = request.TokenAccount.Trim(),
                                Status = 0,
                                CreatedAt = DateTime.Now,
                                CreatedBy = _currentUser.AccountId
                            };
                            _context.LinkedAppConnects.Add(row);
                        }

                        await _context.SaveChangesAsync();
                        await tx.CommitAsync();
                        saved = true;
                    }
                    catch
                    {
                        await tx.RollbackAsync();
                        throw;
                    }
                }

                // The local pending request is committed before remote I/O. A failed delivery can
                // be retried using the same app/account pair without creating another row.
                var remote = await Send<int?>(app, row.TokenAccount, "CreateLinkedAppConnect", HttpMethod.Post);
                if (remote.result != 1)
                {
                    res.result = remote.result;
                    res.error = remote.error;
                    res.data2nd = new { localSaved = true, retryDelivery = true };
                    return res;
                }
                if (remote.data == 1)
                {
                    row.Status = 1;
                    row.UpdatedAt = DateTime.Now;
                    row.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();
                }

                res.data = (await Hydrate([_mapper.Map<MRes_LinkedAppConnect>(row)]))[0];
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                if (saved)
                {
                    res.data2nd = new
                    {
                        localSaved = true,
                        retryDelivery = true
                    };
                }
            }

            return res;
        }

        public async Task<ResponseData<object>> AcceptAndSendWebHook(string accessToken, int id)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await Decide(id, 1, "AcceptConnect");
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<object>> RejectAndSendWebHook(string accessToken, int id)
        {
            var res = new ResponseData<object>();
            try
            {
                res = await Decide(id, 2, "RejectConnect");
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        private async Task<ResponseData<object>> Decide(int id, short status, string action)
        {
            var res = new ResponseData<object>();
            var saved = false;
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                if (row.TypeCreate != 1)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không thể duyệt yêu cầu do chính hệ thống tạo";
                    return res;
                }

                if ((row.Status != 0) && (row.Status != status))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trạng thái không cho phép duyệt kết nối";
                    return res;
                }

                var app = await Apps()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == row.LinkedAppId && x.Status == 1);
                if (app == null || app.Status != 1)
                    return new(0, 400, "Ứng dụng không tồn tại hoặc đã khóa");

                if (!Uri.TryCreate(app.ApiUri, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                    return new(0, 400, "Ứng dụng chưa có API URI HTTPS hợp lệ");

                if (string.IsNullOrWhiteSpace(app.Token) || string.IsNullOrWhiteSpace(_configuration["TokenValidate"]))
                    return new(0, 400, "Chưa cấu hình token kết nối ứng dụng");
                row.Status = status;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                saved = true;
                var remote = await Send<object>(app, row.TokenAccount, action, HttpMethod.Put);
                if (remote.result != 1)
                {
                    res.result = remote.result;
                    res.error = remote.error;
                    res.data2nd = new { localSaved = true, retryDelivery = true };
                    return res;
                }
                res.data = id;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                if (saved)
                {
                    res.data2nd = new
                    {
                        localSaved = true,
                        retryDelivery = true
                    };
                }
            }

            return res;
        }

        public async Task<ResponseData<object>> SyncInfoAndSendWebHook(string accessToken, int id)
        {
            var res = new ResponseData<object>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id && x.Status == 1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Kết nối chưa hoạt động";
                    return res;
                }

                var app = await Apps()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == row.LinkedAppId && x.Status == 1);
                if (app == null || app.Status != 1)
                    return new(0, 400, "Ứng dụng không tồn tại hoặc đã khóa");

                if (!Uri.TryCreate(app.ApiUri, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                    return new(0, 400, "Ứng dụng chưa có API URI HTTPS hợp lệ");

                if (string.IsNullOrWhiteSpace(app.Token) || string.IsNullOrWhiteSpace(_configuration["TokenValidate"]))
                    return new(0, 400, "Chưa cấu hình token kết nối ứng dụng");
                var remote = await Send<MReq_LinkedAppConnect_WebHook>(app, row.TokenAccount, "SyncInfo", HttpMethod.Get);
                if (remote.result != 1)
                {
                    res.result = remote.result;
                    res.error = remote.error;
                    return res;
                }
                if (remote.data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Ứng dụng không trả thông tin tài khoản";
                    return res;
                }

                row.FirstName = remote.data.FirstName;
                row.LastName = remote.data.LastName;
                row.Phone = remote.data.Phone;
                row.Email = remote.data.Email;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = id;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<object>> Block(string accessToken, int id)
        {
            var res = new ResponseData<object>();
            try
            {
                var result = await UpdateStatus(id, -2, _currentUser.AccountId);
                res.result = result.result;
                res.error.code = result.error.code;
                res.error.message = result.error.message;
                res.data = result.data;
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<object>> Cancel(string accessToken, int id)
        {
            var res = new ResponseData<object>();
            try
            {
                var result = await UpdateStatus(id, -1, _currentUser.AccountId);
                res.result = result.result;
                res.error.code = result.error.code;
                res.error.message = result.error.message;
                res.data = result.data;
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_LinkedAppConnect>> Update(MReq_LinkedAppConnect request)
        {
            var res = new ResponseData<MRes_LinkedAppConnect>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                if ((row.LinkedAppId != request.LinkedAppId) || (row.TokenAccount != request.TokenAccount))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không được thay đổi ứng dụng hoặc token của kết nối";
                    return res;
                }

                row.Code = request.Code?.Trim();
                row.FirstName = request.FirstName?.Trim();
                row.LastName = request.LastName?.Trim();
                row.Phone = request.Phone?.Trim();
                row.Email = request.Email?.Trim();
                row.Remark = request.Remark?.Trim();
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = (await Hydrate([_mapper.Map<MRes_LinkedAppConnect>(row)]))[0];
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_LinkedAppConnect>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_LinkedAppConnect>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (!(status is -2 or -1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Duyệt hoặc từ chối phải dùng API đồng bộ đối tác";
                    return res;
                }

                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                row.Status = status;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = (await Hydrate([_mapper.Map<MRes_LinkedAppConnect>(row)]))[0];
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_LinkedAppConnect>>> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = new ResponseData<List<MRes_LinkedAppConnect>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (!(status is -2 or -1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Duyệt hoặc từ chối phải dùng API đồng bộ đối tác";
                    return res;
                }

                List<int> ids;
                try
                {
                    ids = JsonConvert.DeserializeObject<List<int>>(
                        string.IsNullOrWhiteSpace(sequenceIds) ? "[]" :
                        sequenceIds.TrimStart().StartsWith('[') ? sequenceIds : $"[{sequenceIds}]") ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }

                if (ids.Count == 0 || ids.Any(x => x <= 0))
                    return new(0, 400, "Danh sách ID không hợp lệ");

                if (ids.Distinct().Count() != ids.Count)
                    return new(0, 400, "Danh sách ID bị trùng lặp");

                if (ids.Count > 1000)
                    return new(0, 400, "Mỗi lô tối đa 1.000 bản ghi");
                var rows = await Scoped()
                    .Where(x => ids.Contains(x.Id))
                    .ToListAsync();
                if (rows.Count != ids.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy đầy đủ kết nối";
                    return res;
                }

                foreach (var row in rows)
                {
                    row.Status = status;
                    row.UpdatedAt = DateTime.Now;
                    row.UpdatedBy = _currentUser.AccountId;
                }

                await _context.SaveChangesAsync();
                res.data = await Hydrate(_mapper.Map<List<MRes_LinkedAppConnect>>(rows));
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> Delete(int id)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                if (!(row.Status is -2 or -1 or 2))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Phải hủy kết nối trước khi xóa";
                    return res;
                }

                _context.LinkedAppConnects.Remove(row);
                res.data = await _context.SaveChangesAsync();
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_LinkedAppConnect>> GetById(int id)
        {
            var res = new ResponseData<MRes_LinkedAppConnect>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_LinkedAppConnect>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                await Hydrate([row]);
                res.data = row;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_LinkedAppConnect>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_LinkedAppConnect>>();
            try
            {
                res = await GetListBySequenceStatusFdateTdate($"[{status}]", null, null);
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_LinkedAppConnect>>> GetListBySequenceStatusFdateTdate(string sequenceStatus, DateTime? fDate, DateTime? tDate)
        {
            var res = new ResponseData<List<MRes_LinkedAppConnect>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (fDate > tDate)
                    return new(0, 400, "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc");

                List<short> statuses;
                try
                {
                    statuses = string.IsNullOrWhiteSpace(sequenceStatus)
                        ? [-2, 0, 1, 2]
                        : (JsonConvert.DeserializeObject<List<short>>(
                            sequenceStatus.TrimStart().StartsWith('[') ? sequenceStatus : $"[{sequenceStatus}]") ?? []).Distinct().ToList();
                }
                catch (JsonException)
                {
                    return new(0, 400, "Dữ liệu JSON không đúng định dạng");
                }
                var query = Scoped()
                    .AsNoTracking()
                    .Where(x => statuses.Contains(x.Status) && x.Status != -1);
                if (fDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= fDate);
                }

                if (tDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt <= tDate);
                }

                res.data = await Hydrate(await query.OrderByDescending(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_LinkedAppConnect>(_mapper.ConfigurationProvider)
                    .ToListAsync());
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_LinkedAppConnect>> CheckConnectLinkedApp(string accessToken, string tokenAccountInput)
        {
            var res = new ResponseData<MRes_LinkedAppConnect>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (string.IsNullOrWhiteSpace(tokenAccountInput))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Token không được rỗng";
                    return res;
                }

                var separator = tokenAccountInput.IndexOf('-');
                if ((separator <= 0) || (separator >= tokenAccountInput.Length - 1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Token không đúng định dạng";
                    return res;
                }

                var code = tokenAccountInput[..separator];
                var token = tokenAccountInput[(separator + 1)..];
                var app = await Apps()
                    .AsNoTracking()
                    .Where(x => x.Code == code && x.Status == 1)
                    .ProjectTo<MRes_LinkedApp>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (app == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Ứng dụng chưa hỗ trợ kết nối";
                    return res;
                }

                var row = await Scoped()
                    .AsNoTracking()
                    .Where(x => x.LinkedAppId == app.Id && x.TokenAccount == token)
                    .ProjectTo<MRes_LinkedAppConnect>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row != null)
                {
                    await Hydrate([row]);
                }

                res.data = row;
                res.data2nd = row == null ? app : null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<object>> CreateLinkedAppConnect(string linkedAppToken, string accountToken, MReq_LinkedAppConnect_WebHook request)
        {
            var res = new ResponseData<object>();
            try
            {
                if (string.IsNullOrWhiteSpace(linkedAppToken) || string.IsNullOrWhiteSpace(accountToken) || accountToken.Length > 80)
                    return new(0, 400, "Token kết nối không hợp lệ");

                var app = await _context.LinkedApps.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Token == linkedAppToken && x.Status == 1);

                if (app == null)
                    return new(0, 400, "Ứng dụng chưa hỗ trợ kết nối");
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                using var tx = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    var row = await _context.LinkedAppConnects.FirstOrDefaultAsync(x => x.LinkedAppId == app.Id && x.TokenAccount == accountToken);
                    if (row != null)
                    {
                        if (row.Status == -2)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Kết nối đã bị chặn";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await tx.RollbackAsync();
                            }

                            return res;
                        }

                        if (row.Status is 0 or 1)
                        {
                            res.data = row.Status;
                            res.data2nd = null;
                            res.result = 1;
                            res.error.code = 200;
                            res.error.message = "Thành công";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await tx.RollbackAsync();
                            }

                            return res;
                        }

                        row.Status = 0;
                        row.TypeCreate = 1;
                    }
                    else
                    {
                        row = new()
                        {
                            Id = await _context.LinkedAppConnects.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1,
                            TypeCreate = 1,
                            LinkedAppId = app.Id,
                            TokenAccount = accountToken,
                            Status = 0,
                            CreatedAt = DateTime.Now,
                            CreatedBy = app.CreatedBy
                        };
                        _context.LinkedAppConnects.Add(row);
                    }

                    row.FirstName = request.FirstName;
                    row.LastName = request.LastName;
                    row.Phone = request.Phone;
                    row.Email = request.Email;
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    res.data = 0;
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<object>> AcceptConnect(string linkedAppToken, string accountToken, MReq_LinkedAppConnect_WebHook request)
        {
            var res = new ResponseData<object>();
            try
            {
                if (string.IsNullOrWhiteSpace(linkedAppToken) || string.IsNullOrWhiteSpace(accountToken) || accountToken.Length > 80)
                    return new(0, 400, "Token kết nối không hợp lệ");

                var app = await _context.LinkedApps.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Token == linkedAppToken && x.Status == 1);

                if (app == null)
                    return new(0, 400, "Ứng dụng chưa hỗ trợ kết nối");
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var row = await _context.LinkedAppConnects.FirstOrDefaultAsync(x => x.LinkedAppId == app.Id && x.TokenAccount == accountToken);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                if ((row.TypeCreate != 0) || (!(row.Status is 0 or 1)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trạng thái không cho phép duyệt kết nối";
                    return res;
                }

                row.FirstName = request.FirstName;
                row.LastName = request.LastName;
                row.Phone = request.Phone;
                row.Email = request.Email;
                row.Status = 1;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = app.CreatedBy;
                await _context.SaveChangesAsync();
                res.data = 1;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<object>> RejectConnect(string linkedAppToken, string accountToken)
        {
            var res = new ResponseData<object>();
            try
            {
                if (string.IsNullOrWhiteSpace(linkedAppToken) || string.IsNullOrWhiteSpace(accountToken) || accountToken.Length > 80)
                    return new(0, 400, "Token kết nối không hợp lệ");

                var app = await _context.LinkedApps.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Token == linkedAppToken && x.Status == 1);

                if (app == null)
                    return new(0, 400, "Ứng dụng chưa hỗ trợ kết nối");
                var row = await _context.LinkedAppConnects.FirstOrDefaultAsync(x => x.LinkedAppId == app.Id && x.TokenAccount == accountToken);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy kết nối";
                    return res;
                }

                if ((row.TypeCreate != 0) || (!(row.Status is 0 or 2)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trạng thái không cho phép từ chối kết nối";
                    return res;
                }

                row.Status = 2;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = app.CreatedBy;
                await _context.SaveChangesAsync();
                res.data = 2;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

    }
}
