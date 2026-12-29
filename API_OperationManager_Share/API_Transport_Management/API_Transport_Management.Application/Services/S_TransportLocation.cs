using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportLocation
    {
        Task<ResponseData<MRes_TransportLocation>> Create(MReq_TransportLocation request);
        Task<ResponseData<MRes_TransportLocation>> Update(MReq_TransportLocation request);
        Task<ResponseData<MRes_TransportLocation>> UpdateStatus(int id, short status, int supplierId);
        Task<ResponseData<MRes_TransportLocation>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_TransportLocation>>> GetListByFullParam(MReq_TransportLocation_FullParam request);
    }

    public class S_TransportLocation : IS_TransportLocation
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_TransportLocation(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        // Địa điểm không có SupplierId trực tiếp; scope luôn đi qua BusinessUnit.
        private IQueryable<TransportLocation> Scope() => _context.TransportLocations
            .Where(x => x.BusinessUnit.Status != -1
                && (_currentUser.AccountType == EN_Account_Type.ADM || x.BusinessUnit.SupplierId == _currentUser.SupplierId));

        /// <summary>Tạo địa điểm trong Supplier của request; chỉ ADM được chọn Supplier khác JWT.</summary>
        public async Task<ResponseData<MRes_TransportLocation>> Create(MReq_TransportLocation request)
        {
            var res = new ResponseData<MRes_TransportLocation>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = "Request: không được để trống.";
                    return res;
                }

                request.Code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
                request.Name = request.Name?.Trim();
                request.AddressText = request.AddressText?.Trim();
                request.Remark = request.Remark?.Trim();

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var businessUnitExists = await _context.BusinessUnits.AsNoTracking()
                    .AnyAsync(x => x.Id == request.BusinessUnitId && x.SupplierId == request.SupplierId && x.Status != -1);
                if (!businessUnitExists)
                {
                    res.error.code = 400;
                    res.error.message = "BusinessUnitId: đơn vị không tồn tại, đã bị xóa hoặc không thuộc SupplierId được chọn.";
                    return res;
                }

                if (request.Code != null && await _context.TransportLocations
                    .AsNoTracking()
                    .AnyAsync(x => x.BusinessUnit.SupplierId == request.SupplierId
                        && x.Status != -1 && x.Code == request.Code))
                    return new(0, 400, MessageErrorConstants.CODE_ALREADY_EXIST);

                if (await _context.TransportLocations
                    .AsNoTracking()
                    .AnyAsync(x => x.BusinessUnit.SupplierId == request.SupplierId
                        && x.Status != -1 && x.Name == request.Name))
                    return new(0, 400, MessageErrorConstants.NAME_ALREADY_EXIST);

                var data = new TransportLocation
                {
                    BusinessUnitId = request.BusinessUnitId,
                    Code = request.Code,
                    Name = request.Name,
                    Type = request.Type,
                    AddressText = request.AddressText,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    RadiusMeters = request.RadiusMeters,
                    Remark = request.Remark,
                    Status = request.Status,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };
                _context.TransportLocations.Add(data);
                var save = await _context.SaveChangesAsync();
                if (save == 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_CREATE;
                    return res;
                }

                var getById = await GetById(data.Id, request.SupplierId);
                if (getById.result != 1)
                {
                    res = getById;
                    return res;
                }

                res.data = getById.data;
                res.result = 1;
                res.error.code = 201;
                res.error.message = MessageErrorConstants.CREATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Cập nhật địa điểm; đơn vị cũ và mới phải thuộc Supplier của request.</summary>
        public async Task<ResponseData<MRes_TransportLocation>> Update(MReq_TransportLocation request)
        {
            var res = new ResponseData<MRes_TransportLocation>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = "Request: không được để trống.";
                    return res;
                }

                if (request.Id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = "Id: phải lớn hơn 0.";
                    return res;
                }

                request.Code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
                request.Name = request.Name?.Trim();
                request.AddressText = request.AddressText?.Trim();
                request.Remark = request.Remark?.Trim();

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var businessUnitExists = await _context.BusinessUnits.AsNoTracking()
                    .AnyAsync(x => x.Id == request.BusinessUnitId && x.SupplierId == request.SupplierId && x.Status != -1);
                if (!businessUnitExists)
                {
                    res.error.code = 400;
                    res.error.message = "BusinessUnitId: đơn vị không tồn tại, đã bị xóa hoặc không thuộc SupplierId được chọn.";
                    return res;
                }

                var data = await Scope().Where(x => x.BusinessUnit.SupplierId == request.SupplierId).FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                if (request.Code != null && await _context.TransportLocations
                    .AsNoTracking()
                    .AnyAsync(x => x.Id != request.Id && x.BusinessUnit.SupplierId == request.SupplierId
                        && x.Status != -1 && x.Code == request.Code))
                    return new(0, 400, MessageErrorConstants.CODE_ALREADY_EXIST);

                if (await _context.TransportLocations
                    .AsNoTracking()
                    .AnyAsync(x => x.Id != request.Id && x.BusinessUnit.SupplierId == request.SupplierId
                        && x.Status != -1 && x.Name == request.Name))
                    return new(0, 400, MessageErrorConstants.NAME_ALREADY_EXIST);

                data.BusinessUnitId = request.BusinessUnitId;
                data.Code = request.Code;
                data.Name = request.Name;
                data.Type = request.Type;
                data.AddressText = request.AddressText;
                data.Latitude = request.Latitude;
                data.Longitude = request.Longitude;
                data.RadiusMeters = request.RadiusMeters;
                data.Remark = request.Remark;
                data.Status = request.Status;
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                var save = await _context.SaveChangesAsync();
                if (save == 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE;
                    return res;
                }

                var getById = await GetById(data.Id, request.SupplierId);
                if (getById.result != 1)
                {
                    res = getById;
                    return res;
                }

                res.data = getById.data;
                res.result = 1;
                res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Đổi trạng thái hoặc xóa mềm địa điểm trong Supplier của request.</summary>
        public async Task<ResponseData<MRes_TransportLocation>> UpdateStatus(int id, short status, int supplierId)
        {
            var res = new ResponseData<MRes_TransportLocation>();
            try
            {
                if (id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = "Id: phải lớn hơn 0.";
                    return res;
                }

                if (supplierId <= 0)
                {
                    res.error.code = 400;
                    res.error.message = "SupplierId: phải lớn hơn 0.";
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

                var data = await Scope().Where(x => x.BusinessUnit.SupplierId == supplierId).FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                if (data.Status != status)
                {
                    data.Status = status;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    var save = await _context.SaveChangesAsync();
                    if (save == 0)
                    {
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE;
                        return res;
                    }
                }

                // Re-fetch cho phép lấy đúng bản ghi vừa xóa mềm để trả kết quả thao tác.
                var response = await Scope().Where(x => x.BusinessUnit.SupplierId == supplierId).AsNoTracking()
                    .Where(x => x.Id == id)
                    .ProjectTo<MRes_TransportLocation>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (response == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.data = response;
                res.result = 1;
                res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
            }
            catch (Exception ex)
            {
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Lấy địa điểm chưa xóa mềm thuộc Supplier của request.</summary>
        public async Task<ResponseData<MRes_TransportLocation>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TransportLocation>();
            try
            {
                if (id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = "Id: phải lớn hơn 0.";
                    return res;
                }

                if (supplierId <= 0)
                {
                    res.error.code = 400;
                    res.error.message = "SupplierId: phải lớn hơn 0.";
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

                var data = await Scope().Where(x => x.BusinessUnit.SupplierId == supplierId).AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_TransportLocation>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.data = data;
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

        /// <summary>Lọc địa điểm trong Supplier của request; không phân trang.</summary>
        public async Task<ResponseData<List<MRes_TransportLocation>>> GetListByFullParam(MReq_TransportLocation_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportLocation>>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = "Request: không được để trống.";
                    return res;
                }

                if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate.Value > request.ToDate.Value)
                {
                    res.error.code = 400;
                    res.error.message = "FromDate: phải nhỏ hơn hoặc bằng ToDate.";
                    return res;
                }

                List<short> statuses;
                try
                {
                    var statusFilter = request.SequenceStatus;
                    statuses = string.IsNullOrWhiteSpace(statusFilter) ? [0, 1]
                        : (JsonConvert.DeserializeObject<List<short>>(statusFilter.TrimStart().StartsWith('[') ? statusFilter : $"[{statusFilter}]") ?? []).Distinct().ToList();
                }
                catch (JsonException)
                {
                    res.error.code = 400;
                    res.error.message = "SequenceStatus: dữ liệu không đúng định dạng danh sách số.";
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
                var query = Scope().AsNoTracking()
                    .Where(x => x.BusinessUnit.SupplierId == request.SupplierId && businessUnitIds.Contains(x.BusinessUnitId));
                if (request.Id is > 0)
                    query = query.Where(x => x.Id == request.Id.Value);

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

                query = query.Where(x => x.Status != -1 && statuses.Contains(x.Status));
                if (request.Type.HasValue)
                    query = query.Where(x => x.Type == request.Type.Value);
                if (!string.IsNullOrWhiteSpace(request.Code))
                {
                    var code = request.Code.Trim().ToUpperInvariant();
                    query = query.Where(x => x.Code == code);
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    foreach (var text in request.SearchText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Distinct())
                    {
                        query = query.Where(x => x.Code.Contains(text) || x.Name.Contains(text)
                            || x.AddressText.Contains(text) || x.BusinessUnit.Name.Contains(text));
                    }
                }

                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_TransportLocation>(_mapper.ConfigurationProvider)
                    .ToListAsync();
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
