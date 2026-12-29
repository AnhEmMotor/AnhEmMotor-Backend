using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities;
using API_Transport_Management.Utilities.Constants;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;

namespace API_Transport_Management.Application.Services
{
    public interface IS_BusinessUnit
    {
        Task<ResponseData<MRes_BusinessUnit>> Create(MReq_BusinessUnit request, int accountId, string accountType);
        Task<ResponseData<MRes_BusinessUnit>> Update(MReq_BusinessUnit request, int accountId, string accountType);
        Task<ResponseData<MRes_BusinessUnit>> UpdateStatus(int id, short status, int updatedBy, int accountId, int supplierId, string accountType);
        Task<ResponseData<MRes_BusinessUnit>> GetById(int id, int accountId, int supplierId, string accountType);
        Task<ResponseData<List<MRes_BusinessUnit>>> GetListByPaging(MReq_BusinessUnitPaging request, int accountId, string accountType);
    }

    public class S_BusinessUnit : BaseService<S_BusinessUnit>, IS_BusinessUnit
    {
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;

        public S_BusinessUnit(MainDbContext context, IMapper mapper, ILogger<S_BusinessUnit> logger, ICurrentUser currentUser) : base(context, logger)
        {
            _mapper = mapper;
            _currentUser = currentUser;
        }

        private IQueryable<BusinessUnit> Scope() => _context.BusinessUnits
            .Where(x => _currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId);

        /// <summary>Tạo mới BusinessUnit.</summary>
        public async Task<ResponseData<MRes_BusinessUnit>> Create(MReq_BusinessUnit request, int accountId, string accountType)
        {
            var res = new ResponseData<MRes_BusinessUnit>();
            try
            {
                if (request == null || request.Type is < 1 or > 3)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var supplierId = request.SupplierId;
                request.Name = request.Name?.Trim();
                request.ShortName = request.ShortName?.Trim();
                request.AddressText = request.AddressText?.Trim();
                request.Polygon = request.Polygon?.Trim();
                var nameSlug = StringHelper.ToUrlClean(request.Name);
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var supplierExists = await _context.Suppliers.AsNoTracking()
                    .AnyAsync(x => x.Id == supplierId && x.Status != -1);
                if (!supplierExists)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Không tìm thấy Supplier";
                    return res;
                }

                var duplicate = await Scope().AsNoTracking()
                    .AnyAsync(x => x.Status != -1 && x.SupplierId == supplierId && x.Name == request.Name);
                if (duplicate)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Tên đơn vị đã tồn tại trong Supplier";
                    return res;
                }

                var data = _mapper.Map<BusinessUnit>(request);
                data.SupplierId = supplierId;
                data.CreatedAt = DateTime.Now;
                data.CreatedBy = _currentUser.AccountId;
                data.NameSlug = nameSlug;
                _context.BusinessUnits.Add(data);
                var save = await _context.SaveChangesAsync();
                if (save == 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_CREATE;
                    return res;
                }

                var response = await Scope().AsNoTracking()
                    .Where(x => x.Id == data.Id)
                    .ProjectTo<MRes_BusinessUnit>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (response == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.result = 1;
                res.error.code = (int)HttpStatusCode.Created;
                res.error.message = MessageErrorConstants.CREATE_SUCCESS;
                res.data = response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_BusinessUnit), nameof(Create));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Cập nhật BusinessUnit trong Supplier do FE truyền qua request.</summary>
        public async Task<ResponseData<MRes_BusinessUnit>> Update(MReq_BusinessUnit request, int accountId, string accountType)
        {
            var res = new ResponseData<MRes_BusinessUnit>();
            try
            {
                if (request == null || request.Type is < 1 or > 3)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var supplierId = request.SupplierId;
                request.Name = request.Name?.Trim();
                request.ShortName = request.ShortName?.Trim();
                request.AddressText = request.AddressText?.Trim();
                request.Polygon = request.Polygon?.Trim();
                var nameSlug = StringHelper.ToUrlClean(request.Name);
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var data = await Scope().FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1 && x.Supplier.Status != -1 && x.SupplierId == supplierId);
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var duplicate = await Scope().AsNoTracking()
                    .AnyAsync(x => x.Status != -1 && x.Id != request.Id && x.SupplierId == supplierId && x.Name == request.Name);
                if (duplicate)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = "Tên đơn vị đã tồn tại trong Supplier";
                    return res;
                }

                if (request.Status == -1 && await Scope().AsNoTracking()
                    .Where(x => x.Id == data.Id).AnyAsync(x =>
                        x.TransportVehicles.Any(v => v.Status != -1)
                        || x.Trips.Any(t => t.Status != -1 && t.Status != (short)EN_Trip_Status.Completed
                            && t.Status != (short)EN_Trip_Status.Cancelled)
                        || x.TransportRequests.Any(r => r.Status != -1 && r.Status != (short)EN_TransportRequest_Status.Completed
                            && r.Status != (short)EN_TransportRequest_Status.Cancelled)
                        || x.VehicleBorrowingLenders.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                            || (b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null))
                        || x.VehicleBorrowingBorrowers.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                            || (b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null))
                        || x.VehicleHandoverHandoverUnits.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                        || x.VehicleHandoverReceivedUnits.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                        || x.TransportVehicleTrips.Any(t => t.TransportVehicleTripExpenses
                            .Any(e => e.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval))))
                {
                    res.error.code = 400;
                    res.error.message = "Không được xóa đơn vị còn quản lý xe hoặc còn nghiệp vụ chưa kết thúc.";
                    return res;
                }

                _mapper.Map(request, data);
                data.UpdatedAt = DateTime.Now;
                data.UpdatedBy = _currentUser.AccountId;
                data.NameSlug = nameSlug;
                var save = await _context.SaveChangesAsync();
                if (save == 0)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE;
                    return res;
                }

                var response = await Scope().AsNoTracking()
                    .Where(x => x.Id == data.Id)
                    .ProjectTo<MRes_BusinessUnit>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (response == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.result = 1;
                res.error.code = (int)HttpStatusCode.OK;
                res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
                res.data = response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_BusinessUnit), nameof(Update));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Đổi trạng thái hoặc xóa mềm BusinessUnit; SupplierId nhận từ query của FE.</summary>
        public async Task<ResponseData<MRes_BusinessUnit>> UpdateStatus(int id, short status, int updatedBy, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<MRes_BusinessUnit>();
            try
            {
                if (supplierId <= 0)
                {
                    res.result = 0;
                    res.error.code = (int)HttpStatusCode.BadRequest;
                    res.error.message = "SupplierId: phải lớn hơn 0.";
                    return res;
                }

                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var data = await Scope().FirstOrDefaultAsync(x => x.Id == id && x.Status != -1 && x.Supplier.Status != -1 && x.SupplierId == supplierId);
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                if (status == -1 && await Scope().AsNoTracking()
                    .Where(x => x.Id == data.Id).AnyAsync(x =>
                        x.TransportVehicles.Any(v => v.Status != -1)
                        || x.Trips.Any(t => t.Status != -1 && t.Status != (short)EN_Trip_Status.Completed
                            && t.Status != (short)EN_Trip_Status.Cancelled)
                        || x.TransportRequests.Any(r => r.Status != -1 && r.Status != (short)EN_TransportRequest_Status.Completed
                            && r.Status != (short)EN_TransportRequest_Status.Cancelled)
                        || x.VehicleBorrowingLenders.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                            || (b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null))
                        || x.VehicleBorrowingBorrowers.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                            || (b.Status == (short)EN_VehicleBorrowing_Status.Approved && b.ReturnedAt == null))
                        || x.VehicleHandoverHandoverUnits.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                        || x.VehicleHandoverReceivedUnits.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                        || x.TransportVehicleTrips.Any(t => t.TransportVehicleTripExpenses
                            .Any(e => e.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval))))
                {
                    res.error.code = 400;
                    res.error.message = "Không được xóa đơn vị còn quản lý xe hoặc còn nghiệp vụ chưa kết thúc.";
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
                        res.result = 0;
                        res.error.code = (int)(HttpStatusCode.BadRequest);
                        res.error.message = MessageErrorConstants.EXCEPTION_DO_NOT_UPDATE;
                        return res;
                    }
                }

                var response = await Scope().AsNoTracking()
                    .Where(x => x.Id == data.Id)
                    .ProjectTo<MRes_BusinessUnit>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (response == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.result = 1;
                res.error.code = (int)HttpStatusCode.OK;
                res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
                res.data = response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_BusinessUnit), nameof(UpdateStatus));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Lấy chi tiết BusinessUnit trong Supplier do FE truyền qua query và được phép truy cập.</summary>
        public async Task<ResponseData<MRes_BusinessUnit>> GetById(int id, int accountId, int supplierId, string accountType)
        {
            var res = new ResponseData<MRes_BusinessUnit>();
            try
            {
                if (supplierId <= 0)
                {
                    res.result = 0;
                    res.error.code = (int)HttpStatusCode.BadRequest;
                    res.error.message = "SupplierId: phải lớn hơn 0.";
                    return res;
                }

                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: false);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var query = Scope().AsNoTracking();
                query = query.Where(x => x.SupplierId == supplierId);

                var data = await query.Where(x => x.Id == id && x.Status != -1 && x.Supplier.Status != -1)
                    .ProjectTo<MRes_BusinessUnit>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_BusinessUnit), nameof(GetById));
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        /// <summary>Lọc và phân trang BusinessUnit tại database.</summary>
        public async Task<ResponseData<List<MRes_BusinessUnit>>> GetListByPaging(MReq_BusinessUnitPaging request, int accountId, string accountType)
        {
            var res = new ResponseData<List<MRes_BusinessUnit>>();
            try
            {
                if (request == null || request.Type is < 1 or > 3 || (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate))
                {
                    res.result = 0;
                    res.error.code = (int)(HttpStatusCode.BadRequest);
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var supplierId = request.SupplierId;
                accountType = accountType?.Trim().ToUpperInvariant();
                var accessError = await SharedSystemSupport.CheckAccess(_context, _currentUser, supplierId, requireAdmin: false);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var query = Scope().AsNoTracking();
                query = query.Where(x => x.SupplierId == supplierId);

                if (request.Id.HasValue)
                {
                    query = query.Where(x => x.Id == request.Id.Value);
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

                query = query.Where(x => x.Status != -1 && x.Supplier.Status != -1);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = new List<short>();
                    foreach (var value in request.SequenceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (!short.TryParse(value, out var status))
                        {
                            res.data = [];
                            res.data2nd = 0;
                            res.result = 1;
                            return res;
                        }

                        statuses.Add(status);
                    }

                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (request.Type.HasValue)
                {
                    query = query.Where(x => x.Type == request.Type.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var text = request.SearchText.Trim();
                    query = query.Where(x => x.Name.Contains(text));
                }

                request.Page = request.Page > 0 ? request.Page : 1;
                request.Record = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = (long)(request.Page - 1) * request.Record;
                int count = await query.CountAsync();
                List<MRes_BusinessUnit> data = new List<MRes_BusinessUnit>();
                if (count > 0 && offset < count)
                {
                    data = await query.OrderByDescending(x => x.Id)
                        .Skip((int)offset)
                        .Take(request.Record)
                        .ProjectTo<MRes_BusinessUnit>(_mapper.ConfigurationProvider)
                        .ToListAsync();
                }

                res.data = data;
                res.data2nd = count;
                res.result = 1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Service}.{Method} Exception_Logger.", nameof(S_BusinessUnit), nameof(GetListByPaging));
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
