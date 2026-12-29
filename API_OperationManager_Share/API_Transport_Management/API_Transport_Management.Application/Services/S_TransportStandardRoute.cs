using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportStandardRoute
    {
        Task<ResponseData<MRes_TransportStandardRoute>> Create(MReq_TransportStandardRoute request);

        Task<ResponseData<MRes_TransportStandardRoute>> Update(MReq_TransportStandardRoute request);

        Task<ResponseData<MRes_TransportStandardRoute>> UpdateStatus(int id, short status, int supplierId);

        Task<ResponseData<MRes_TransportStandardRoute>> GetById(int id, int supplierId);

        Task<ResponseData<List<MRes_TransportStandardRoute>>> GetListByFullParam(MReq_TransportStandardRoute_FullParam request);
    }

    public class S_TransportStandardRoute : IS_TransportStandardRoute
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_TransportStandardRoute(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = currentUser;
        }

        private IQueryable<TransportStandardRoute> Scope() => _context.TransportStandardRoutes
            .Where(x => x.Supplier.Status != -1
                && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId));

        public async Task<ResponseData<MRes_TransportStandardRoute>> Create(MReq_TransportStandardRoute request)
        {
            var res = new ResponseData<MRes_TransportStandardRoute>();

            try
            {
                if (request == null || request.Id != 0)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);

                request.Code = string.IsNullOrWhiteSpace(request.Code)
                    ? null
                    : request.Code.Trim().ToUpperInvariant();
                request.Name = request.Name?.Trim();
                request.Remark = request.Remark?.Trim();

                List<MReq_TransportStandardRoute_Object> points;

                try
                {
                    points = JsonConvert.DeserializeObject<List<MReq_TransportStandardRoute_Object>>(request.JsonData) ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "JsonData: dữ liệu JSON không đúng định dạng");
                }

                if (points.Count < 2)
                    return new(0, 400, "Lộ trình phải có ít nhất hai lượt điểm");

                if (points.Any(x => x == null || x.TransportLocationId <= 0 || x.Sort <= 0))
                    return new(0, 400, "TransportLocationId và Sort phải lớn hơn 0");

                if (points.GroupBy(x => x.Sort).Any(g => g.Count() > 1))
                    return new(0, 400, "Sort không được trùng trong cùng lộ trình");

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    if (request.Code != null && await _context.TransportStandardRoutes
                        .AsNoTracking()
                        .AnyAsync(x => x.SupplierId == request.SupplierId && x.Code == request.Code && x.Status != -1))
                        return new(0, 400, MessageErrorConstants.CODE_ALREADY_EXIST);

                    if (await _context.TransportStandardRoutes
                        .AsNoTracking()
                        .AnyAsync(x => x.SupplierId == request.SupplierId && x.Name == request.Name && x.Status != -1))
                        return new(0, 400, MessageErrorConstants.NAME_ALREADY_EXIST);

                    var locationIds = points
                        .Select(x => x.TransportLocationId)
                        .Distinct()
                        .ToArray();

                    if (await _context.TransportLocations
                        .AsNoTracking()
                        .CountAsync(x => locationIds.Contains(x.Id)
                            && x.BusinessUnit.SupplierId == request.SupplierId
                            && x.BusinessUnit.Status != -1
                            && x.Status != -1) != locationIds.Length)
                        return new(0, 400, "Có địa điểm không tồn tại, đã bị xóa hoặc không thuộc Supplier được chọn");

                    var data = new TransportStandardRoute
                    {
                        SupplierId = request.SupplierId,
                        Code = request.Code,
                        Name = request.Name,
                        Distance = request.Distance,
                        Remark = request.Remark,
                        Status = request.Status,
                        CreatedAt = DateTime.Now,
                        CreatedBy = _currentUser.AccountId,
                        // EF sinh Identity và gán khóa ngoại cho bảng nối trong cùng một lần lưu.
                        TransportRouteLocations = points.Select(x => new TransportRouteLocation
                        {
                            TransportLocationId = x.TransportLocationId,
                            Sort = x.Sort
                        }).ToList()
                    };

                    _context.TransportStandardRoutes.Add(data);

                    if (await _context.SaveChangesAsync() == 0)
                        return new(0, 400, MessageErrorConstants.EXCEPTION_DO_NOT_CREATE);

                    var result = await GetById(data.Id, request.SupplierId);
                    if (result.result != 1)
                        return result;

                    await transaction.CommitAsync();

                    res = result;
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_TransportStandardRoute>> Update(MReq_TransportStandardRoute request)
        {
            var res = new ResponseData<MRes_TransportStandardRoute>();

            try
            {
                if (request == null || request.Id <= 0)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);

                request.Code = string.IsNullOrWhiteSpace(request.Code)
                    ? null
                    : request.Code.Trim().ToUpperInvariant();
                request.Name = request.Name?.Trim();
                request.Remark = request.Remark?.Trim();

                List<MReq_TransportStandardRoute_Object> points;

                try
                {
                    points = JsonConvert.DeserializeObject<List<MReq_TransportStandardRoute_Object>>(request.JsonData) ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "JsonData: dữ liệu JSON không đúng định dạng");
                }

                if (points.Count < 2)
                    return new(0, 400, "Lộ trình phải có ít nhất hai lượt điểm");

                if (points.Any(x => x == null || x.TransportLocationId <= 0 || x.Sort <= 0))
                    return new(0, 400, "TransportLocationId và Sort phải lớn hơn 0");

                if (points.GroupBy(x => x.Sort).Any(g => g.Count() > 1))
                    return new(0, 400, "Sort không được trùng trong cùng lộ trình");

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    var data = await Scope()
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.SupplierId == request.SupplierId && x.Status != -1);
                    if (data == null)
                        return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);

                    if (request.Code != null && await _context.TransportStandardRoutes
                        .AsNoTracking()
                        .AnyAsync(x => x.Id != request.Id && x.SupplierId == request.SupplierId && x.Code == request.Code && x.Status != -1))
                        return new(0, 400, MessageErrorConstants.CODE_ALREADY_EXIST);

                    if (await _context.TransportStandardRoutes
                        .AsNoTracking()
                        .AnyAsync(x => x.Id != request.Id && x.SupplierId == request.SupplierId && x.Name == request.Name && x.Status != -1))
                        return new(0, 400, MessageErrorConstants.NAME_ALREADY_EXIST);

                    var locationIds = points
                        .Select(x => x.TransportLocationId)
                        .Distinct()
                        .ToArray();

                    if (await _context.TransportLocations
                        .AsNoTracking()
                        .CountAsync(x => locationIds.Contains(x.Id)
                            && x.BusinessUnit.SupplierId == request.SupplierId
                            && x.BusinessUnit.Status != -1
                            && x.Status != -1) != locationIds.Length)
                        return new(0, 400, "Có địa điểm không tồn tại, đã bị xóa hoặc không thuộc Supplier được chọn");

                    var oldPoints = await _context.TransportRouteLocations
                        .Where(x => x.TransportStandardRouteId == data.Id)
                        .ToListAsync();
                    _context.TransportRouteLocations.RemoveRange(oldPoints);
                    _context.TransportRouteLocations.AddRange(points.Select(x => new TransportRouteLocation
                    {
                        TransportStandardRouteId = data.Id,
                        TransportLocationId = x.TransportLocationId,
                        Sort = x.Sort
                    }));
                    data.Code = request.Code;
                    data.Name = request.Name;
                    data.Distance = request.Distance;
                    data.Remark = request.Remark;
                    data.Status = request.Status;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;

                    if (await _context.SaveChangesAsync() == 0)
                        return new(0, 400, MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE);

                    var result = await GetById(data.Id, request.SupplierId);
                    if (result.result != 1)
                        return result;

                    await transaction.CommitAsync();

                    res = result;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_TransportStandardRoute>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_TransportStandardRoute>();

            try
            {
                if (id <= 0 || supplierId <= 0)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                    return denied;

                var data = await Scope()
                    .FirstOrDefaultAsync(x => x.Id == id && x.SupplierId == supplierId && x.Status != -1);
                if (data == null)
                    return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);

                data.Status = status;
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = await Scope()
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.SupplierId == supplierId)
                    .ProjectTo<MRes_TransportStandardRoute>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (res.data == null)
                    return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);

                res.result = 1;
                res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_TransportStandardRoute>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TransportStandardRoute>();

            try
            {
                if (id <= 0 || supplierId <= 0)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId);
                if (denied != null)
                    return denied;

                res.data = await Scope()
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_TransportStandardRoute>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                if (res.data == null)
                    return new(0, 400, MessageErrorConstants.DO_NOT_FIND_DATA);

                res.result = 1;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_TransportStandardRoute>>> GetListByFullParam(MReq_TransportStandardRoute_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportStandardRoute>>();

            try
            {
                if (request == null || request.FromDate > request.ToDate)
                    return new(0, 400, MessageErrorConstants.REQUEST_DATA_INVALID);

                var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId);
                if (denied != null)
                    return denied;

                List<short> statuses;

                try
                {
                    var text = request.SequenceStatus?.Trim();
                    statuses = string.IsNullOrEmpty(text) ? [0, 1]
                        : JsonConvert.DeserializeObject<List<short>>(text.StartsWith('[') ? text : $"[{text}]") ?? [];
                }
                catch (JsonException)
                {
                    return new(0, 400, "SequenceStatus: danh sách trạng thái không hợp lệ");
                }

                var query = Scope()
                    .AsNoTracking()
                    .Where(x => x.SupplierId == request.SupplierId);

                if (request.Id is > 0) query = query
                    .Where(x => x.Id == request.Id.Value);
                if (request.TransportLocationId is > 0)
                    query = query
                        .Where(x => x.TransportRouteLocations.Any(p => p.TransportLocationId == request.TransportLocationId.Value));
                if (request.FromDate.HasValue)
                {
                    var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query
                        .Where(x => x.CreatedAt >= from);
                }

                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var until = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query
                        .Where(x => x.CreatedAt < until);
                }
                query = query
                    .Where(x => x.Status != -1 && statuses.Contains(x.Status));
                if (!string.IsNullOrWhiteSpace(request.Code))
                {
                    var code = request.Code.Trim().ToUpperInvariant();
                    query = query
                        .Where(x => x.Code == code);
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var search = request.SearchText.Trim();
                    query = query
                        .Where(x => x.Name.Contains(search) || x.Code.Contains(search));
                }
                var data = await query
                    .OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_TransportStandardRoute>(_mapper.ConfigurationProvider)
                    .ToListAsync();

                res.data = data;
                res.data2nd = data.Count;
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }
    }
}
