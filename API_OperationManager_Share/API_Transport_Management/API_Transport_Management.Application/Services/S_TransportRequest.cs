using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportRequest
    {
        Task<ResponseData<MRes_TransportRequest>> Create(MReq_TransportRequest request);
        Task<ResponseData<MRes_TransportRequest>> Update(MReq_TransportRequest request);
        Task<ResponseData<int>> Cancel(int id, int supplierId);
        Task<ResponseData<int>> Delete(int id, int supplierId);
        Task<ResponseData<MRes_TransportRequest>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_TransportRequest>>> GetListByFullParam(MReq_TransportRequest_FullParam request);
    }

    public class S_TransportRequest : IS_TransportRequest
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_TransportRequest(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<TransportRequest> Scoped(bool includeHistory = false)
        {
            return _context.TransportRequests
                .Where(x => (x.BusinessUnit.Status != -1 || (includeHistory
                        && (x.Status == (short)EN_TransportRequest_Status.Completed || x.Status == (short)EN_TransportRequest_Status.Cancelled)))
                    && (_currentUser.AccountType == EN_Account_Type.ADM || x.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo Request chờ điều phối, kèm địa điểm và hai khối lượng mủ dự tính.</summary>
        public async Task<ResponseData<MRes_TransportRequest>> Create(MReq_TransportRequest request)
        {
            var res = new ResponseData<MRes_TransportRequest>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                if (!request.FromDate.HasValue || !request.ToDate.HasValue || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng điền thời gian bắt đầu, kết thúc; thời gian bắt đầu không được sau thời gian kết thúc.";
                    return res;
                }
                // 1. Đọc danh sách địa điểm từ chuỗi JSON.
                var locationIds = new List<int>();
                if (!string.IsNullOrWhiteSpace(request.TransportLocationIds))
                {
                    locationIds = JsonConvert.DeserializeObject<List<int>>(request.TransportLocationIds) ?? new List<int>();
                }
                if (locationIds.Count == 0 || locationIds.Distinct().Count() != locationIds.Count)
                {
                    res.error.code = 400;
                    res.error.message = "Request phải có ít nhất một địa điểm và không được trùng địa điểm.";
                    return res;
                }
                // 2. Kiểm phạm vi Supplier của đơn vị và địa điểm.
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!await _context.BusinessUnits.AsNoTracking().AnyAsync(x => x.Id == request.BusinessUnitId
                    && x.SupplierId == request.SupplierId && x.Status != -1))
                {
                    res.error.code = 403;
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }
                var locations = await _context.TransportLocations.AsNoTracking()
                    .Where(x => locationIds.Contains(x.Id) && x.Status != -1
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)
                    .Select(x => new TransportLocation { Id = x.Id }).ToListAsync();
                if (locations.Count != locationIds.Count)
                {
                    res.error.code = 403;
                    res.error.message = "Danh sách địa điểm có dữ liệu không thuộc phạm vi Supplier được phép sử dụng.";
                    return res;
                }
                // 3. Lưu Request và liên kết địa điểm cùng một transaction.
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Địa điểm đã tồn tại; chỉ gắn liên kết, không tạo địa điểm mới.
                    _context.AttachRange(locations);
                    var data = new TransportRequest
                    {
                        BusinessUnitId = request.BusinessUnitId,
                        FromDate = request.FromDate.Value,
                        ToDate = request.ToDate.Value,
                        Type = request.Type,
                        Remark = request.Remark?.Trim(),
                        Status = (short)EN_TransportRequest_Status.PendingDispatch,
                        CreatedAt = DateTime.Now,
                        CreatedBy = _currentUser.AccountId,
                        TransportLocations = locations,
                        WeightWater = request.WeightWater,
                        WeightImpurity = request.WeightImpurity
                    };
                    _context.TransportRequests.Add(data);
                    await _context.SaveChangesAsync();
                    // 4. Lấy response đầy đủ rồi commit; lỗi ở bất kỳ bước nào đều rollback.
                    var response = await Scoped().AsNoTracking().AsSplitQuery()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_TransportRequest>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (response == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.data = response;
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                    return res;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                return res;
            }
        }

        /// <summary>Sửa Request đang chờ, giữ Type; cập nhật địa điểm và hai khối lượng dự tính.</summary>
        public async Task<ResponseData<MRes_TransportRequest>> Update(MReq_TransportRequest request)
        {
            var res = new ResponseData<MRes_TransportRequest>();
            try
            {
                if (request == null || request.Id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                if (!request.FromDate.HasValue || !request.ToDate.HasValue || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng điền thời gian bắt đầu, kết thúc; thời gian bắt đầu không được sau thời gian kết thúc.";
                    return res;
                }
                // 1. Đọc danh sách địa điểm từ chuỗi JSON.
                var locationIds = new List<int>();
                if (!string.IsNullOrWhiteSpace(request.TransportLocationIds))
                {
                    locationIds = JsonConvert.DeserializeObject<List<int>>(request.TransportLocationIds) ?? new List<int>();
                }
                if (locationIds.Count == 0 || locationIds.Distinct().Count() != locationIds.Count)
                {
                    res.error.code = 400;
                    res.error.message = "Request phải có ít nhất một địa điểm và không được trùng địa điểm.";
                    return res;
                }
                // 2. Kiểm tra quyền Supplier cho toàn bộ dữ liệu trước khi ghi.
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (!await _context.BusinessUnits.AsNoTracking().AnyAsync(x => x.Id == request.BusinessUnitId
                    && x.SupplierId == request.SupplierId && x.Status != -1))
                {
                    res.error.code = 403;
                    res.error.message = MessageErrorConstants.ACCESS_DENIED;
                    return res;
                }
                var allowedLocations = await _context.TransportLocations.AsNoTracking()
                    .Where(x => locationIds.Contains(x.Id) && x.Status != -1
                        && x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)
                    .Select(x => x.Id).ToListAsync();
                if (allowedLocations.Count != locationIds.Count)
                {
                    res.error.code = 403;
                    res.error.message = "Danh sách địa điểm có dữ liệu không thuộc phạm vi Supplier được phép sử dụng.";
                    return res;
                }
                // 3. Đọc Request trong transaction; giữ khóa đến commit để trạng thái không đổi giữa chừng.
                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var data = await Scoped()
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1);
                    if (data == null)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    if (data.Status != (short)EN_TransportRequest_Status.PendingDispatch
                        || await _context.TransportRequestTrips.AsNoTracking().AnyAsync(x => x.TransportRequestId == data.Id
                            && x.Status == (short)EN_TransportRequestTrip_Status.Active))
                    {
                        res.error.code = 400;
                        res.error.message = "Chỉ được sửa Request đang chờ điều phối và chưa có phân công hiệu lực.";
                        return res;
                    }
                    if (data.Type != request.Type)
                    {
                        res.error.code = 400;
                        res.error.message = "Không được thay đổi loại của Request.";
                        return res;
                    }

                    // 4. Cập nhật thông tin và khối lượng dự tính; giữ Type và trạng thái.
                    data.BusinessUnitId = request.BusinessUnitId;
                    data.FromDate = request.FromDate.Value;
                    data.ToDate = request.ToDate.Value;
                    data.Remark = request.Remark?.Trim();
                    data.WeightWater = request.WeightWater;
                    data.WeightImpurity = request.WeightImpurity;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    // 5. Bảng nối địa điểm không có entity riêng; mỗi Dictionary là một cặp khóa.
                    var requestLocationTable = _context.Set<Dictionary<string, object>>("TransportRequestLocation");
                    var existingLocationLinks = await requestLocationTable
                        .Where(x => EF.Property<int>(x, "TransportRequestId") == data.Id).ToListAsync();
                    var existingLocationIds = new HashSet<int>();
                    var selectedLocationIds = locationIds.ToHashSet();
                    var locationLinksToDelete = new List<Dictionary<string, object>>();
                    foreach (var link in existingLocationLinks)
                    {
                        var locationId = (int)link["TransportLocationId"];
                        existingLocationIds.Add(locationId);
                        if (!selectedLocationIds.Contains(locationId))
                        {
                            locationLinksToDelete.Add(link);
                        }
                    }
                    requestLocationTable.RemoveRange(locationLinksToDelete);

                    var locationLinksToAdd = new List<Dictionary<string, object>>();
                    foreach (var locationId in locationIds)
                    {
                        if (existingLocationIds.Contains(locationId))
                        {
                            continue;
                        }
                        locationLinksToAdd.Add(new Dictionary<string, object>
                        {
                            ["TransportRequestId"] = data.Id,
                            ["TransportLocationId"] = locationId
                        });
                    }
                    requestLocationTable.AddRange(locationLinksToAdd);

                    // 6. Lưu một lần, lấy response đầy đủ rồi commit.
                    await _context.SaveChangesAsync();
                    var response = await Scoped().AsNoTracking().AsSplitQuery()
                        .Where(x => x.Id == data.Id && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_TransportRequest>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                    if (response == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }
                    await transaction.CommitAsync();
                    res.result = 1;
                    res.data = response;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                    return res;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                return res;
            }
        }

        /// <summary>Hủy nghiệp vụ khi còn chờ; điều kiện được kiểm tra ngay trong câu UPDATE.</summary>
        public async Task<ResponseData<int>> Cancel(int id, int supplierId)
        {
            var res = new ResponseData<int>();
            try
            {
                if (id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var save = await Scoped().Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId
                    && x.Status == (short)EN_TransportRequest_Status.PendingDispatch
                    && !x.TransportRequestTrips.Any(t => t.Status == (short)EN_TransportRequestTrip_Status.Active))
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.Status, (short)EN_TransportRequest_Status.Cancelled)
                        .SetProperty(x => x.UpdatedAt, DateTime.Now)
                        .SetProperty(x => x.UpdatedBy, _currentUser.AccountId));
                if (save == 0)
                {
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy Request đang chờ điều phối, chưa có phân công hiệu lực để hủy.";
                    return res;
                }
                res.result = 1;
                res.data = id;
                res.error.message = "Hủy yêu cầu thành công!";
                return res;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                return res;
            }
        }

        /// <summary>Xóa mềm Request chờ điều phối; giữ chi tiết và lịch sử, không xóa vật lý.</summary>
        public async Task<ResponseData<int>> Delete(int id, int supplierId)
        {
            var res = new ResponseData<int>();
            try
            {
                if (id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var save = await Scoped().Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId
                    && x.Status == (short)EN_TransportRequest_Status.PendingDispatch
                    && !x.TransportRequestTrips.Any(t => t.Status == (short)EN_TransportRequestTrip_Status.Active))
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.Status, (short)-1)
                        .SetProperty(x => x.UpdatedAt, DateTime.Now)
                        .SetProperty(x => x.UpdatedBy, _currentUser.AccountId));
                if (save == 0)
                {
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy Request đang chờ điều phối, chưa có phân công hiệu lực để xóa.";
                    return res;
                }
                res.result = 1;
                res.data = id;
                res.error.message = MessageErrorConstants.DELETE_SUCCESS;
                return res;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                return res;
            }
        }

        /// <summary>Lấy Request chưa xóa mềm trong Supplier được phép, bao gồm các trạng thái đã khóa sửa.</summary>
        public async Task<ResponseData<MRes_TransportRequest>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TransportRequest>();
            try
            {
                if (id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                // Giữ lịch sử yêu cầu đã kết thúc khi đơn vị được xóa mềm.
                var data = await Scoped(includeHistory: true).AsNoTracking().AsSplitQuery()
                    .Where(x => x.Id == id && x.BusinessUnit.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_TransportRequest>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                res.result = 1;
                res.data = data;
                return res;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                return res;
            }
        }

        /// <summary>Lấy toàn bộ Request phù hợp bộ lọc Supplier, ngày tạo và nghiệp vụ; không phân trang.</summary>
        public async Task<ResponseData<List<MRes_TransportRequest>>> GetListByFullParam(MReq_TransportRequest_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportRequest>>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }
                if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Ngày bắt đầu bộ lọc không được sau ngày kết thúc.";
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var businessUnitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? []
                    : JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                if (businessUnitIds.Count == 0)
                {
                    res.result = 1;
                    res.data = [];
                    return res;
                }
                var query = Scoped(includeHistory: true).AsNoTracking().AsSplitQuery()
                    .Where(x => x.BusinessUnit.SupplierId == request.SupplierId && businessUnitIds.Contains(x.BusinessUnitId));
                if (request.Id is > 0)
                {
                    query = query.Where(x => x.Id == request.Id);
                }
                if (request.TransportLocationId is > 0)
                {
                    query = query.Where(x => x.TransportLocations.Any(l => l.Id == request.TransportLocationId));
                }
                if (request.FromDate.HasValue)
                {
                    var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.CreatedAt >= from);
                }
                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var until = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.CreatedAt < until);
                }
                query = query.Where(x => x.Status != -1);
                var statuses = (request.SequenceStatus ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(short.Parse)
                    .ToList();
                if (statuses.Count > 0)
                {
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (request.Type.HasValue)
                {
                    query = query.Where(x => x.Type == request.Type.Value);
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    foreach (var text in request.SearchText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Distinct())
                    {
                        query = query.Where(x => x.Remark.Contains(text) || x.BusinessUnit.Name.Contains(text)
                            || x.TransportLocations.Any(l => l.Status != -1 && l.BusinessUnit.SupplierId == request.SupplierId
                                && (l.BusinessUnit.Status != -1 || x.Status == (short)EN_TransportRequest_Status.Completed
                                    || x.Status == (short)EN_TransportRequest_Status.Cancelled) && l.Name.Contains(text))
                            || x.TransportRequestTrips.Any(r => r.Status == (short)EN_TransportRequestTrip_Status.Active
                                && r.Trip.Status != -1 && r.Trip.BusinessUnit.SupplierId == request.SupplierId
                                && (r.Trip.Code.Contains(text)
                                    || r.Trip.TransportVehicleTrips.Any(v => v.Status == (short)EN_TransportVehicleTrip_Status.Active
                                        && (v.TransportVehicle.Code.Contains(text) || v.TransportVehicle.LicensePlate.Contains(text)
                                            || v.Driver.LastName.Contains(text) || v.Driver.FirstName.Contains(text)
                                            || v.Driver.Phone.Contains(text))))));
                    }
                }
                var data = await query
                    .OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_TransportRequest>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                res.result = 1;
                res.data = data;
                return res;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
                return res;
            }
        }
    }
}
