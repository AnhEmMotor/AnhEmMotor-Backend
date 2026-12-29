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
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_TransportVehicleTripExpense
    {
        Task<ResponseData<MRes_TransportVehicleTripExpense>> Create(MReq_TransportVehicleTripExpense request);
        Task<ResponseData<MRes_TransportVehicleTripExpense>> Update(MReq_TransportVehicleTripExpense request);
        Task<ResponseData<MRes_TransportVehicleTripExpense>> UpdateStatus(int id, int supplierId, short status);
        Task<ResponseData<MRes_TransportVehicleTripExpense>> GetById(int id, int supplierId);
        Task<ResponseData<List<MRes_TransportVehicleTripExpense>>> GetListByFullParam(MReq_TransportVehicleTripExpense_FullParam request);
    }

    public class S_TransportVehicleTripExpense : IS_TransportVehicleTripExpense
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_TransportVehicleTripExpense(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<TransportVehicleTripExpense> Scoped()
        {
            return _context.TransportVehicleTripExpenses
                .Where(x => x.Status != -1
                    && (!x.TransportVehicleTrip.BusinessUnitId.HasValue
                        || x.TransportVehicleTrip.BusinessUnit.SupplierId == x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId)
                    && (_currentUser.AccountType == EN_Account_Type.ADM
                        || x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Tạo phiếu và chứng từ cùng transaction; nhận tổng tiền FE, không giới hạn thời điểm phân công.</summary>
        public async Task<ResponseData<MRes_TransportVehicleTripExpense>> Create(MReq_TransportVehicleTripExpense request)
        {
            var res = new ResponseData<MRes_TransportVehicleTripExpense>();
            try
            {
                // 1. Kiểm tra request và phạm vi Supplier; FE chọn đúng tài xế/phân công.
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var assignment = await _context.TransportVehicleTrips.AsNoTracking()
                    .Where(x => x.Id == request.TransportVehicleTripId
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                        && (!x.BusinessUnitId.HasValue
                            || (x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)))
                    .Select(x => new { x.BusinessUnitId })
                    .FirstOrDefaultAsync();
                if (assignment == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }
                if (!assignment.BusinessUnitId.HasValue)
                {
                    res.error.code = 400;
                    res.error.message = "Phân công chưa có đơn vị chủ xe lịch sử, chưa thể tạo phiếu chi phí.";
                    return res;
                }

                // 2. Chuẩn hóa dữ liệu và đọc danh sách chứng từ.
                request.Code = request.Code?.Trim().ToUpperInvariant();
                request.Remark = request.Remark?.Trim();

                var documentItems = new List<MReq_TripExpenseDocument>();
                if (!string.IsNullOrWhiteSpace(request.TripExpenseDocuments))
                {
                    documentItems = JsonConvert.DeserializeObject<List<MReq_TripExpenseDocument>>(request.TripExpenseDocuments) ?? [];
                }

                var data = new TransportVehicleTripExpense
                {
                    TransportVehicleTripId = request.TransportVehicleTripId,
                    ExpenseDate = request.ExpenseDate,
                    Code = request.Code,
                    TotalAmount = request.TotalAmount,
                    Remark = request.Remark,
                    Status = (short)EN_TransportVehicleTripExpense_Status.PendingApproval,
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };

                var documents = new List<TripExpenseDocument>();
                foreach (var item in documentItems)
                {
                    documents.Add(new TripExpenseDocument
                    {
                        TransportVehicleTripExpense = data,
                        ExpenseType = item.ExpenseType,
                        Amount = item.Amount,
                        VendorName = item.VendorName?.Trim(),
                        ImageUrl = item.ImageUrl,
                        Remark = item.Remark?.Trim()
                    });
                }

                // 3. Lưu phiếu và chứng từ cùng transaction, chỉ SaveChanges một lần.
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.TransportVehicleTripExpenses.Add(data);
                    _context.TripExpenseDocuments.AddRange(documents);
                    await _context.SaveChangesAsync();

                    // 4. Lấy đủ response trước khi commit.
                    res.data = await Scoped().AsNoTracking()
                        .Where(x => x.Id == data.Id
                            && x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == request.SupplierId)
                        .ProjectTo<MRes_TransportVehicleTripExpense>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    await transaction.CommitAsync();
                    res.result = 1;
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

        /// <summary>Sửa phiếu chờ duyệt và đồng bộ toàn bộ chứng từ theo Id; bỏ dòng vắng trong payload.</summary>
        public async Task<ResponseData<MRes_TransportVehicleTripExpense>> Update(MReq_TransportVehicleTripExpense request)
        {
            var res = new ResponseData<MRes_TransportVehicleTripExpense>();
            try
            {
                // 1. Kiểm tra request và phạm vi Supplier.
                if (request == null || request.Id <= 0)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var assignment = await _context.TransportVehicleTrips.AsNoTracking()
                    .Where(x => x.Id == request.TransportVehicleTripId
                        && x.Trip.BusinessUnit.SupplierId == request.SupplierId
                        && (!x.BusinessUnitId.HasValue
                            || (x.BusinessUnit.SupplierId == request.SupplierId && x.BusinessUnit.Status != -1)))
                    .Select(x => new { x.BusinessUnitId })
                    .FirstOrDefaultAsync();
                if (assignment == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                // 2. Chuẩn hóa thông tin phiếu và danh sách chứng từ thay thế.
                request.Code = request.Code?.Trim().ToUpperInvariant();
                request.Remark = request.Remark?.Trim();

                var documentItems = new List<MReq_TripExpenseDocument>();
                if (!string.IsNullOrWhiteSpace(request.TripExpenseDocuments))
                {
                    documentItems = JsonConvert.DeserializeObject<List<MReq_TripExpenseDocument>>(request.TripExpenseDocuments) ?? [];
                }

                var hasDuplicateDocumentIds = documentItems
                    .Where(x => x.Id > 0)
                    .GroupBy(x => x.Id)
                    .Any(g => g.Count() > 1);
                if (hasDuplicateDocumentIds)
                {
                    res.error.code = 400;
                    res.error.message = "Danh sách chứng từ bị trùng ID.";
                    return res;
                }

                var query = Scoped()
                    .Where(x => x.Id == request.Id
                        && x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == request.SupplierId);
                // Phân công cũ chưa có đơn vị chỉ được giữ nguyên, không đổi phiếu khác sang nó.
                if (!assignment.BusinessUnitId.HasValue)
                    query = query.Where(x => x.TransportVehicleTripId == request.TransportVehicleTripId);
                var now = DateTime.Now;

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 3. Chỉ cập nhật phiếu còn chờ, giữ quyền sửa đến hết transaction.
                    var affectedRows = await query
                        .Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.TransportVehicleTripId, request.TransportVehicleTripId)
                            .SetProperty(x => x.ExpenseDate, request.ExpenseDate)
                            .SetProperty(x => x.Code, request.Code)
                            .SetProperty(x => x.TotalAmount, request.TotalAmount)
                            .SetProperty(x => x.Remark, request.Remark)
                            .SetProperty(x => x.UpdatedAt, now)
                            .SetProperty(x => x.UpdatedBy, _currentUser.AccountId));
                    if (affectedRows == 0)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = !assignment.BusinessUnitId.HasValue
                            ? "Phiếu phải còn chờ duyệt và giữ nguyên phân công chưa có đơn vị chủ xe lịch sử."
                            : "Không tìm thấy phiếu chờ duyệt hoặc phiếu đã được duyệt/hủy.";
                        return res;
                    }

                    // 4. Gom chứng từ hiện có một lần để kiểm tra quyền sở hữu và cập nhật theo Id.
                    var documentsById = await _context.TripExpenseDocuments
                        .Where(x => x.TransportVehicleTripExpenseId == request.Id)
                        .ToDictionaryAsync(x => x.Id);
                    if (documentItems.Any(x => x.Id > 0 && !documentsById.ContainsKey(x.Id)))
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = "Chứng từ không thuộc phiếu chi phí đang sửa.";
                        return res;
                    }

                    var retainedDocumentIds = documentItems
                        .Where(x => x.Id > 0)
                        .Select(x => x.Id)
                        .ToHashSet();
                    var documentsToDelete = documentsById.Values
                        .Where(x => !retainedDocumentIds.Contains(x.Id));
                    _context.TripExpenseDocuments.RemoveRange(documentsToDelete);

                    var documentsToCreate = new List<TripExpenseDocument>();
                    foreach (var item in documentItems)
                    {
                        if (!documentsById.TryGetValue(item.Id, out var document))
                        {
                            document = new TripExpenseDocument
                            {
                                TransportVehicleTripExpenseId = request.Id
                            };
                            documentsToCreate.Add(document);
                        }

                        document.ExpenseType = item.ExpenseType;
                        document.Amount = item.Amount;
                        document.VendorName = item.VendorName?.Trim();
                        document.ImageUrl = item.ImageUrl;
                        document.Remark = item.Remark?.Trim();
                    }

                    // 5. Lưu cả danh sách rồi lấy response trước khi commit.
                    _context.TripExpenseDocuments.AddRange(documentsToCreate);
                    await _context.SaveChangesAsync();

                    res.data = await query.AsNoTracking()
                        .ProjectTo<MRes_TransportVehicleTripExpense>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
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

        /// <summary>Chuyển phiếu chờ duyệt sang đã duyệt/hủy đúng một lần; lỗi lấy response cũng rollback trạng thái.</summary>
        public async Task<ResponseData<MRes_TransportVehicleTripExpense>> UpdateStatus(int id, int supplierId, short status)
        {
            var res = new ResponseData<MRes_TransportVehicleTripExpense>();
            try
            {
                // 1. Kiểm tra Supplier và điều kiện chuyển trạng thái nghiệp vụ.
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (status != (short)EN_TransportVehicleTripExpense_Status.Approved
                    && status != (short)EN_TransportVehicleTripExpense_Status.Cancelled)
                {
                    res.error.code = 400;
                    res.error.message = "Phiếu chỉ được chuyển từ chờ duyệt sang đã duyệt hoặc đã hủy.";
                    return res;
                }

                var query = Scoped()
                    .Where(x => x.Id == id
                        && x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == supplierId);
                var now = DateTime.Now;
                DateTime? approvedAt = null;
                int? approvedBy = null;
                if (status == (short)EN_TransportVehicleTripExpense_Status.Approved)
                {
                    approvedAt = now;
                    approvedBy = _currentUser.AccountId;
                }

                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 2. UPDATE có điều kiện để phiếu chỉ được duyệt/hủy một lần.
                    var affectedRows = await query
                        .Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.Status, status)
                            .SetProperty(x => x.ApprovedAt, approvedAt)
                            .SetProperty(x => x.ApprovedBy, approvedBy)
                            .SetProperty(x => x.UpdatedAt, now)
                            .SetProperty(x => x.UpdatedBy, _currentUser.AccountId));
                    if (affectedRows == 0)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy phiếu chờ duyệt hoặc phiếu đã được duyệt/hủy.";
                        return res;
                    }

                    // 3. Chỉ commit khi đã lấy được đầy đủ phiếu và chứng từ.
                    res.data = await query.AsNoTracking()
                        .ProjectTo<MRes_TransportVehicleTripExpense>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (res.data == null)
                    {
                        await transaction.RollbackAsync();
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        return res;
                    }

                    await transaction.CommitAsync();
                    res.result = 1;
                    res.error.code = 200;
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

        /// <summary>Lấy phiếu và chứng từ trong Supplier, kể cả phiếu đã duyệt/hủy.</summary>
        public async Task<ResponseData<MRes_TransportVehicleTripExpense>> GetById(int id, int supplierId)
        {
            var res = new ResponseData<MRes_TransportVehicleTripExpense>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                res.data = await Scoped().AsNoTracking()
                    .Where(x => x.Id == id
                        && x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == supplierId)
                    .ProjectTo<MRes_TransportVehicleTripExpense>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (res.data == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.result = 1;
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

        /// <summary>Lọc theo đơn vị chủ xe đã lưu trên phân công và ExpenseDate; không phân trang.</summary>
        public async Task<ResponseData<List<MRes_TransportVehicleTripExpense>>> GetListByFullParam(MReq_TransportVehicleTripExpense_FullParam request)
        {
            var res = new ResponseData<List<MRes_TransportVehicleTripExpense>>();
            try
            {
                if (request == null)
                {
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                if (request.FromDate.HasValue
                    && request.ToDate.HasValue
                    && request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                // 1. Lọc Supplier và các khóa liên quan tại DB.
                var query = Scoped().AsNoTracking()
                    .Where(x => x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == request.SupplierId);
                if (!string.IsNullOrWhiteSpace(request.BusinessUnitIds))
                {
                    var businessUnitIds = JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                    query = query.Where(x => x.TransportVehicleTrip.BusinessUnitId.HasValue
                        && businessUnitIds.Contains(x.TransportVehicleTrip.BusinessUnitId.Value));
                }

                if (request.TripId is > 0)
                    query = query.Where(x => x.TransportVehicleTrip.TripId == request.TripId.Value);
                if (request.TransportVehicleTripId is > 0)
                    query = query.Where(x => x.TransportVehicleTripId == request.TransportVehicleTripId.Value);
                if (request.TransportVehicleId is > 0)
                    query = query.Where(x => x.TransportVehicleTrip.TransportVehicleId == request.TransportVehicleId.Value);
                if (request.DriverId is > 0)
                    query = query.Where(x => x.TransportVehicleTrip.DriverId == request.DriverId.Value);

                // 2. Lọc ExpenseDate, bao gồm toàn bộ ngày kết thúc.
                if (request.FromDate.HasValue)
                {
                    var fromDate = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.ExpenseDate >= fromDate);
                }
                if (request.ToDate.HasValue && request.ToDate.Value != DateOnly.MaxValue)
                {
                    var toDateExclusive = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.ExpenseDate < toDateExclusive);
                }

                // 3. Lọc Id, trạng thái và từ khóa.
                if (request.Id is > 0)
                    query = query.Where(x => x.Id == request.Id.Value);
                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var statuses = request.SequenceStatus.Split(',').Select(short.Parse).Distinct().ToList();
                    query = query.Where(x => statuses.Contains(x.Status));
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var searchText = request.SearchText.Trim();
                    query = query.Where(x => x.Code.Contains(searchText) || x.Remark.Contains(searchText));
                }

                res.data = await query.OrderByDescending(x => x.Id)
                    .ProjectTo<MRes_TransportVehicleTripExpense>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                res.result = 1;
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
    }
}
