using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_LinkedApp
    {
        Task<ResponseData<MRes_LinkedApp>> Create(MReq_LinkedApp request);
        Task<ResponseData<MRes_LinkedApp>> Update(MReq_LinkedApp request);
        Task<ResponseData<MRes_LinkedApp>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<List<MRes_LinkedApp>>> UpdateStatusList(string sequenceIds, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_LinkedApp>> GetById(int id);
        Task<ResponseData<List<MRes_LinkedApp>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_LinkedApp>>> GetListBySequenceStatusSearchTextFdateTdate(string sequenceStatus, string searchText, DateTime? fDate, DateTime? tDate);
    }

    public class S_LinkedApp : IS_LinkedApp
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_LinkedApp(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<LinkedApp> Scoped() => _context.LinkedApps.Where(x => _currentUser.AccountType == EN_Account_Type.ADM || _context.Accounts.Any(a => a.Id == x.CreatedBy && a.SupplierId == _currentUser.SupplierId));

        public async Task<ResponseData<MRes_LinkedApp>> Create(MReq_LinkedApp request)
        {
            var res = new ResponseData<MRes_LinkedApp>();
            try
            {
                res = await Save(request, false);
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

        public async Task<ResponseData<MRes_LinkedApp>> Update(MReq_LinkedApp request)
        {
            var res = new ResponseData<MRes_LinkedApp>();
            try
            {
                res = await Save(request, true);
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

        public async Task<ResponseData<MRes_LinkedApp>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_LinkedApp>();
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
                    .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy ứng dụng";
                    return res;
                }

                row.Status = status;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = _mapper.Map<MRes_LinkedApp>(row);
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

        public async Task<ResponseData<List<MRes_LinkedApp>>> UpdateStatusList(string sequenceIds, short status, int updatedBy)
        {
            var res = new ResponseData<List<MRes_LinkedApp>>();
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
                    .Where(x => ids.Contains(x.Id) && x.Status != -1)
                    .ToListAsync();
                if (rows.Count != ids.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy đầy đủ ứng dụng";
                    return res;
                }

                foreach (var row in rows)
                {
                    row.Status = status;
                    row.UpdatedAt = DateTime.Now;
                    row.UpdatedBy = _currentUser.AccountId;
                }

                await _context.SaveChangesAsync();
                res.data = _mapper.Map<List<MRes_LinkedApp>>(rows);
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
                    res.error.message = "Không tìm thấy ứng dụng";
                    return res;
                }

                if (await _context.LinkedAppConnects.AsNoTracking()
                    .AnyAsync(x => x.LinkedAppId == id))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Ứng dụng đang có kết nối";
                    return res;
                }

                _context.LinkedApps.Remove(row);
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

        public async Task<ResponseData<MRes_LinkedApp>> GetById(int id)
        {
            var res = new ResponseData<MRes_LinkedApp>();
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
                    .ProjectTo<MRes_LinkedApp>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy ứng dụng";
                    return res;
                }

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

        public async Task<ResponseData<List<MRes_LinkedApp>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_LinkedApp>>();
            try
            {
                res = await GetListBySequenceStatusSearchTextFdateTdate($"[{status}]", null, null, null);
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

        public async Task<ResponseData<List<MRes_LinkedApp>>> GetListBySequenceStatusSearchTextFdateTdate(string sequenceStatus, string searchText, DateTime? fDate, DateTime? tDate)
        {
            var res = new ResponseData<List<MRes_LinkedApp>>();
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
                        ? [0, 1]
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

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    var text = searchText.Trim();
                    query = query.Where(x => x.Code.StartsWith(text) || x.Name.Contains(text));
                }

                res.data = await query.OrderByDescending(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_LinkedApp>(_mapper.ConfigurationProvider)
                    .ToListAsync();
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

        private async Task<ResponseData<MRes_LinkedApp>> Save(MReq_LinkedApp request, bool update)
        {
            var res = new ResponseData<MRes_LinkedApp>();
            try
            {
                if (((request == null) || (string.IsNullOrWhiteSpace(request.Name))) || (string.IsNullOrWhiteSpace(request.Code)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var code = request.Code.Trim().ToUpperInvariant();
                if ((update) && (request.Id <= 0))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "ID cập nhật không hợp lệ";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    if (await _context.LinkedApps.AsNoTracking()
                        .AnyAsync(x => x.Code == code && x.Status != -1 && (!update || x.Id != request.Id)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã ứng dụng đã tồn tại";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (!string.IsNullOrWhiteSpace(request.ApiUri))
                    {
                        if ((!Uri.TryCreate(request.ApiUri, UriKind.Absolute, out var api)) || (api.Scheme != Uri.UriSchemeHttps))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "API URI phải là địa chỉ HTTPS hợp lệ";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }
                    }

                    LinkedApp row;
                    if (update)
                    {
                        row = await Scoped()
                            .FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
                        if (row == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy ứng dụng";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(request.Token))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Token ứng dụng không được rỗng";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }

                        row = new()
                        {
                            Id = await _context.LinkedApps.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1,
                            CreatedAt = DateTime.Now,
                            CreatedBy = _currentUser.AccountId
                        };
                        _context.LinkedApps.Add(row);
                    }

                    row.Name = request.Name.Trim();
                    row.NameSlug = StringHelper.ToUrlClean(row.Name);
                    row.Code = code;
                    if (!string.IsNullOrWhiteSpace(request.Token))
                    {
                        row.Token = request.Token.Trim();
                    }

                    row.ApiUri = request.ApiUri?.Trim();
                    row.WebhookUrl = request.WebhookUrl?.Trim();
                    row.LogoUrl = request.LogoUrl?.Trim();
                    row.Phone = request.Phone?.Trim();
                    row.Email = request.Email?.Trim();
                    row.Address = request.Address?.Trim();
                    row.SiteUrl = request.SiteUrl?.Trim();
                    row.PolicyLink = request.PolicyLink?.Trim();
                    row.Remark = request.Remark?.Trim();
                    row.Status = request.Status;
                    row.UpdatedAt = DateTime.Now;
                    row.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = _mapper.Map<MRes_LinkedApp>(row);
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    if (_context.Database.CurrentTransaction != null)
                    {
                        await transaction.RollbackAsync();
                    }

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

    }
}
