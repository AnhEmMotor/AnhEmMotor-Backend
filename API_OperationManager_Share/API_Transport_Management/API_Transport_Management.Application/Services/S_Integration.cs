using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;

namespace API_Transport_Management.Application.Services;

public interface IS_Integration
{
    Task<ResponseData<List<MRes_Integration_WeightTicketReceive>>> ReceiveWeightTickets(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default);

    Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveTypeLatexes(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default);

    Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveBusinessUnits(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default);

    Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveAccounts(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default);

    Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveTransportVehicles(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default);
}

/// <summary>Nhận và tạo/cập nhật dữ liệu từ hệ thống nguồn; không tạo sự kiện Outbox gửi ngược.</summary>
public class S_Integration : IS_Integration
{
    private readonly MainDbContext _context;
    private readonly ICurrentUser _currentUser;

    public S_Integration(MainDbContext context, ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    /// <summary>Upsert toàn phiếu trong một transaction; không tính lại cân hoặc thay phân công đã nhận.</summary>
    public async Task<ResponseData<List<MRes_Integration_WeightTicketReceive>>> ReceiveWeightTickets(
        MReq_Integration_Receive request,
        CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<List<MRes_Integration_WeightTicketReceive>>();

        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.JsonData))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = "Vui lòng cung cấp toàn phiếu cân cần đồng bộ.";
                return res;
            }

            var accessError = await SharedSystemSupport.CheckAccess(
                _context, _currentUser, request.SupplierId, requireAdmin: true);

            if (accessError != null)
            {
                res.result = 0;
                res.error.code = accessError.StatusCode;
                res.error.message = accessError.Message;
                return res;
            }

            var items = JsonConvert.DeserializeObject<List<MReq_Integration_WeightTicket>>(request.JsonData)
                ?? new List<MReq_Integration_WeightTicket>();

            var hasInvalidData = items.Count == 0;

            foreach (var item in items)
            {
                if (item == null)
                {
                    hasInvalidData = true;
                    break;
                }

                var hasValidSourceKey = item.ExternalId.HasValue
                    && string.Equals(item.ExternalType, nameof(WeightTicket), StringComparison.OrdinalIgnoreCase);

                var hasValidTransportKey = item.TransportObj != null
                    && item.TransportObj.ExternalId.HasValue
                    && string.Equals(item.TransportObj.ExternalType, "TransportMaterial", StringComparison.OrdinalIgnoreCase);

                if (!hasValidSourceKey || !hasValidTransportKey || item.SnapshotAt == default || item.DetailObjs == null)
                {
                    hasInvalidData = true;
                    break;
                }

                foreach (var detail in item.DetailObjs)
                {
                    if (detail == null || !detail.ExternalId.HasValue)
                    {
                        hasInvalidData = true;
                        break;
                    }

                    if (detail.TypeLatexObj != null)
                    {
                        var hasValidLatexKey = detail.TypeLatexObj.ExternalId.HasValue
                            && string.Equals(detail.TypeLatexObj.ExternalType, nameof(TypeLatex), StringComparison.OrdinalIgnoreCase);

                        if (!hasValidLatexKey)
                        {
                            hasInvalidData = true;
                            break;
                        }
                    }
                }

                if (hasInvalidData)
                {
                    break;
                }

                if (item.Status != 1 || !item.DetailObjs.Any(x => x.Status != -1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Chỉ đồng bộ phiếu đã hoàn thành và có ít nhất một chi tiết cân chưa xóa, kể cả khi gửi lại.";
                    return res;
                }
            }

            if (hasInvalidData)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = "Phiếu cần khóa nguồn, liên kết TransportMaterial, mốc chụp và đầy đủ danh sách lần cân/khóa loại mủ.";
                return res;
            }

            var hasDuplicateTickets = items.Select(x => x.ExternalId).Distinct().Count() != items.Count;
            var hasDuplicateDetails = items.Any(x =>
                x.DetailObjs.Select(d => d.ExternalId).Distinct().Count() != x.DetailObjs.Count);

            if (hasDuplicateTickets || hasDuplicateDetails)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = "Dữ liệu bị trùng khóa phiếu hoặc chi tiết cân nguồn.";
                return res;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            try
            {
                var sourceIds = items.Select(x => x.ExternalId.Value).ToList();

                var existing = await _context.WeightTickets
                    .Where(x => x.SupplierId == request.SupplierId
                        && x.ExternalType == nameof(WeightTicket)
                        && sourceIds.Contains(x.ExternalId))
                    .Include(x => x.WeightTicketDetails)
                    .Include(x => x.TransportVehicleTrip)
                    .ToListAsync(cancellationToken);

                var bySource = existing.ToDictionary(x => x.ExternalId);

                var transportIds = items
                    .Select(x => x.TransportObj.ExternalId.Value)
                    .Distinct()
                    .ToList();

                var trips = await _context.Trips
                    .AsNoTracking()
                    .Where(x => x.BusinessUnit.SupplierId == request.SupplierId
                        && x.ExternalType == "TransportMaterial"
                        && x.ExternalId.HasValue
                        && transportIds.Contains(x.ExternalId.Value))
                    .Select(x => new
                    {
                        x.Id,
                        x.ExternalId,
                        x.Status,
                        Assignments = x.TransportVehicleTrips.Select(v => new
                        {
                            v.Id,
                            v.Status,
                            v.TransportVehicle.ExternalId,
                            v.TransportVehicle.ExternalType
                        }).ToList()
                    })
                    .ToListAsync(cancellationToken);

                var tripsBySource = trips.ToLookup(x => x.ExternalId.Value);

                var latexIds = items
                    .SelectMany(x => x.DetailObjs)
                    .Where(x => x.TypeLatexObj != null)
                    .Select(x => x.TypeLatexObj.ExternalId.Value)
                    .Distinct()
                    .ToList();

                // Tra cả loại mủ đã xóa để giữ mapping của phiếu lịch sử.
                var latexes = await _context.TypeLatexes
                    .AsNoTracking()
                    .Where(x => x.SupplierId == request.SupplierId
                        && x.ExternalType == nameof(TypeLatex)
                        && x.ExternalId.HasValue
                        && latexIds.Contains(x.ExternalId.Value))
                    .Select(x => new { x.Id, x.ExternalId })
                    .ToListAsync(cancellationToken);

                var latexGroups = latexes.ToLookup(x => x.ExternalId.Value);

                if (latexIds.Any(id => latexGroups[id].Count() != 1))
                {
                    await transaction.RollbackAsync(CancellationToken.None);

                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Có loại mủ chưa được ánh xạ duy nhất trong Supplier; đồng bộ danh mục trước.";
                    return res;
                }

                var latexBySource = latexes.ToDictionary(x => x.ExternalId.Value, x => x.Id);

                var now = DateTime.Now;
                var received = new List<WeightTicket>();
                var createdCount = 0;
                var updatedCount = 0;
                var unchangedCount = 0;

                foreach (var item in items)
                {
                    var snapshotAt = item.SnapshotAt.UtcDateTime;
                    snapshotAt = snapshotAt.AddTicks(-(snapshotAt.Ticks % TimeSpan.TicksPerMillisecond));

                    var candidates = tripsBySource[item.TransportObj.ExternalId.Value].ToList();
                    if (candidates.Count != 1)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);

                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = $"Phiếu {item.ExternalId}: không xác định duy nhất Trip từ TransportMaterial nguồn.";
                        return res;
                    }

                    var trip = candidates[0];

                    bySource.TryGetValue(item.ExternalId.Value, out var data);
                    var isNew = data == null;

                    var assignments = trip.Assignments;

                    if (isNew)
                    {
                        assignments = trip.Assignments
                            .Where(x => x.Status == (short)EN_TransportVehicleTrip_Status.Active)
                            .ToList();
                    }
                    else
                    {
                        assignments = trip.Assignments
                            .Where(x => x.Id == data.TransportVehicleTripId)
                            .ToList();
                    }

                    var isInvalidTripForNewTicket = isNew
                        && (trip.Status == -1 || trip.Status == (short)EN_Trip_Status.Cancelled);

                    var hasChangedTrip = !isNew && data.TransportVehicleTrip.TripId != trip.Id;

                    if (assignments.Count != 1 || isInvalidTripForNewTicket || hasChangedTrip)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);

                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không xác định duy nhất phân công hợp lệ hoặc phiếu nguồn đã đổi liên kết chuyến; cần đối soát.";
                        return res;
                    }

                    var assignment = assignments[0];

                    if (item.TransportVehicleObj != null)
                    {
                        var hasValidVehicleKey = item.TransportVehicleObj.ExternalId.HasValue;

                        var isMatchingVehicle = assignment.ExternalId == item.TransportVehicleObj.ExternalId
                            && string.Equals(assignment.ExternalType, item.TransportVehicleObj.ExternalType, StringComparison.OrdinalIgnoreCase);

                        if (!hasValidVehicleKey || !isMatchingVehicle)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);

                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Xe trên phiếu cân không khớp phân công nguồn đã ánh xạ.";
                            return res;
                        }
                    }

                    if (!isNew && data.ExternalUpdatedAt.HasValue && snapshotAt < data.ExternalUpdatedAt.Value)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);

                        res.result = 0;
                        res.error.code = 409;
                        res.error.message = "Bản phiếu cân cũ hơn bản DV đã nhận; chụp lại dữ liệu VL rồi gửi lại.";
                        return res;
                    }

                    var detailsBySource = new Dictionary<int, WeightTicketDetail>();
                    if (!isNew)
                    {
                        detailsBySource = data.WeightTicketDetails.ToDictionary(x => x.ExternalId);
                    }

                    var incomingIds = item.DetailObjs.Select(x => x.ExternalId.Value).ToHashSet();

                    if (!isNew && data.ExternalUpdatedAt == snapshotAt)
                    {
                        var sameHeader = data.TicketCode == item.TicketCode
                            && data.WeighingDate == item.WeighingDate
                            && data.TicketType == item.TicketType
                            && data.NetWeight == item.NetWeight
                            && data.DeductionKg == item.DeductionKg
                            && data.Note == item.Note
                            && data.Status == item.Status;

                        var sameDetails = true;

                        foreach (var detail in item.DetailObjs)
                        {
                            if (!detailsBySource.TryGetValue(detail.ExternalId.Value, out var old))
                            {
                                sameDetails = false;
                                break;
                            }

                            int? typeLatexId = null;
                            if (detail.TypeLatexObj != null)
                            {
                                typeLatexId = latexBySource[detail.TypeLatexObj.ExternalId.Value];
                            }

                            var sameDetail = old.WeightPhase == detail.WeightPhase
                                && old.WeightReadingKg == detail.WeightReadingKg
                                && old.TypeLatexId == typeLatexId
                                && old.GoodsWeightKg == detail.GoodsWeightKg
                                && old.WeighingTime == detail.WeighingTime
                                && old.Status == detail.Status;

                            if (!sameDetail)
                            {
                                sameDetails = false;
                                break;
                            }
                        }

                        if (sameDetails)
                        {
                            foreach (var old in data.WeightTicketDetails)
                            {
                                if (old.Status != -1 && !incomingIds.Contains(old.ExternalId))
                                {
                                    sameDetails = false;
                                    break;
                                }
                            }
                        }

                        if (!sameHeader || !sameDetails)
                        {
                            await transaction.RollbackAsync(CancellationToken.None);

                            res.result = 0;
                            res.error.code = 409;
                            res.error.message = "Cùng mốc chụp nhưng nội dung phiếu khác nhau; cần chụp lại nguồn và gửi lại.";
                            return res;
                        }

                        unchangedCount++;
                        received.Add(data);
                        continue;
                    }

                    if (isNew)
                    {
                        data = new WeightTicket
                        {
                            SupplierId = request.SupplierId,
                            ExternalId = item.ExternalId.Value,
                            ExternalType = nameof(WeightTicket),
                            TransportVehicleTripId = assignment.Id,
                            CreatedAt = now,
                            CreatedBy = _currentUser.AccountId
                        };
                        _context.WeightTickets.Add(data);
                        createdCount++;
                    }
                    else
                    {
                        data.UpdatedAt = now;
                        data.UpdatedBy = _currentUser.AccountId;
                        updatedCount++;
                    }

                    data.TicketCode = item.TicketCode;
                    data.WeighingDate = item.WeighingDate;
                    data.TicketType = item.TicketType;
                    data.NetWeight = item.NetWeight;
                    data.DeductionKg = item.DeductionKg;
                    data.Note = item.Note;
                    data.Status = item.Status;
                    data.ReceivedAt = now;
                    data.ExternalUpdatedAt = snapshotAt;

                    foreach (var detail in item.DetailObjs)
                    {
                        if (!detailsBySource.TryGetValue(detail.ExternalId.Value, out var row))
                        {
                            row = new WeightTicketDetail
                            {
                                ExternalId = detail.ExternalId.Value,
                                CreatedAt = now,
                                CreatedBy = _currentUser.AccountId
                            };
                            data.WeightTicketDetails.Add(row);
                        }
                        else
                        {
                            row.UpdatedAt = now;
                            row.UpdatedBy = _currentUser.AccountId;
                        }

                        row.WeightPhase = detail.WeightPhase;
                        row.WeightReadingKg = detail.WeightReadingKg;

                        row.TypeLatexId = null;
                        if (detail.TypeLatexObj != null)
                        {
                            row.TypeLatexId = latexBySource[detail.TypeLatexObj.ExternalId.Value];
                        }

                        row.GoodsWeightKg = detail.GoodsWeightKg;
                        row.WeighingTime = detail.WeighingTime;
                        row.Status = detail.Status;
                    }

                    var removedDetails = detailsBySource.Values
                        .Where(x => x.Status != -1 && !incomingIds.Contains(x.ExternalId));

                    foreach (var old in removedDetails)
                    {
                        old.Status = -1;
                        old.UpdatedAt = now;
                        old.UpdatedBy = _currentUser.AccountId;
                    }

                    received.Add(data);
                }

                await _context.SaveChangesAsync(cancellationToken);

                res.data = received
                    .Select(x => new MRes_Integration_WeightTicketReceive
                    {
                        Id = x.Id,
                        ExternalId = x.ExternalId,
                        ExternalType = x.ExternalType,
                        TransportVehicleTripId = x.TransportVehicleTripId,
                        SnapshotAt = DateTime.SpecifyKind(x.ExternalUpdatedAt.Value, DateTimeKind.Utc)
                    })
                    .ToList();

                res.data2nd = new
                {
                    CreatedCount = createdCount,
                    UpdatedCount = updatedCount,
                    UnchangedCount = unchangedCount
                };

                await transaction.CommitAsync(cancellationToken);

                res.result = 1;
                res.error.message = "Đã nhận toàn phiếu cân và các lần cân.";
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
        catch (OperationCanceledException)
        {
            res.data = null;
            res.result = 0;
            res.error.code = 408;
            res.error.message = "Tiếp nhận phiếu cân bị hủy hoặc hết thời gian.";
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

    /// <summary>Nhận loại mủ trong Supplier; upsert theo khóa nguồn, không ghép theo tên hoặc tạo Outbox.</summary>
    public async Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveTypeLatexes(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<List<MRes_Integration_Receive>>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.JsonData))
            {
                res.error.code = 400;
                res.error.message = "Vui lòng cung cấp dữ liệu đồng bộ.";
                return res;
            }
            var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
            if (denied != null)
                return denied;

            var items = JsonConvert.DeserializeObject<List<MReq_Integration_TypeLatex>>(request.JsonData) ?? [];
            if (items.Count == 0 || items.Any(x => x == null || !x.ExternalId.HasValue
                || string.IsNullOrWhiteSpace(x.ExternalType) || string.IsNullOrWhiteSpace(x.Name)))
            {
                res.error.code = 400;
                res.error.message = "Mỗi loại mủ cần ExternalId, ExternalType và tên.";
                return res;
            }
            foreach (var item in items)
            {
                item.ExternalType = item.ExternalType.Trim();
                item.Name = item.Name.Trim();
            }
            if (items.GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId)).Any(x => x.Count() > 1))
            {
                res.error.code = 400;
                res.error.message = "Danh sách bị trùng khóa ánh xạ loại mủ.";
                return res;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            try
            {
                var externalIds = items.Select(x => x.ExternalId.Value).Distinct().ToList();
                var keys = items.Select(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToHashSet();
                // Tra cả bản ghi đã xóa mềm để nhận lại vẫn giữ ID và liên kết phiếu cân.
                var existing = await _context.TypeLatexes.Where(x => x.SupplierId == request.SupplierId
                    && x.Supplier.Status != -1 && x.ExternalId.HasValue
                    && externalIds.Contains(x.ExternalId.Value) && x.ExternalType != null)
                    .ToListAsync(cancellationToken);
                var groups = existing.Where(x => keys.Contains((x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)))
                    .GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToList();
                if (groups.Any(x => x.Count() > 1))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Dữ liệu DV có khóa ánh xạ loại mủ bị trùng; cần đối chiếu trước khi nhận.";
                    return res;
                }
                var bySource = groups.ToDictionary(x => x.Key, x => x.Single());
                var creates = new List<TypeLatex>();
                var received = new List<TypeLatex>();
                foreach (var item in items)
                {
                    if (!bySource.TryGetValue((item.ExternalType.ToUpperInvariant(), item.ExternalId.Value), out var data))
                    {
                        data = new TypeLatex
                        {
                            SupplierId = request.SupplierId,
                            ExternalId = item.ExternalId,
                            ExternalType = item.ExternalType
                        };
                        creates.Add(data);
                    }
                    data.Name = item.Name;
                    data.Status = item.Status;
                    received.Add(data);
                }
                _context.TypeLatexes.AddRange(creates);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                res.data = received.Select(x => new MRes_Integration_Receive
                {
                    Id = x.Id, ExternalId = x.ExternalId.Value, ExternalType = x.ExternalType
                }).ToList();
                res.data2nd = new { CreatedCount = creates.Count, UpdatedCount = items.Count - creates.Count };
                res.result = 1;
                res.error.message = "Đã nhận dữ liệu loại mủ.";
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
        }
        return res;
    }

    private IQueryable<BusinessUnit> ScopedBusinessUnits()
    {
        return _context.BusinessUnits.Where(x => _currentUser.AccountType == EN_Account_Type.ADM
            || x.SupplierId == _currentUser.SupplierId);
    }

    /// <summary>Nhận lô đơn vị trực thuộc theo khóa nguồn trong Supplier.</summary>
    public async Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveBusinessUnits(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<List<MRes_Integration_Receive>>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.JsonData))
            {
                res.error.code = 400;
                res.error.message = "Vui lòng cung cấp dữ liệu đồng bộ.";
                return res;
            }
            var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
            if (denied != null)
                return denied;

            var items = JsonConvert.DeserializeObject<List<MReq_Integration_BusinessUnit>>(request.JsonData) ?? [];
            if (items.Count == 0 || items.Any(x => x == null || !x.ExternalId.HasValue
                || string.IsNullOrWhiteSpace(x.ExternalType) || string.IsNullOrWhiteSpace(x.Name)))
            {
                res.error.code = 400;
                res.error.message = "Mỗi đơn vị cần ExternalId, ExternalType và tên.";
                return res;
            }
            foreach (var item in items)
            {
                item.ExternalType = item.ExternalType.Trim();
                item.Name = item.Name.Trim();
            }
            if (items.GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId)).Any(x => x.Count() > 1))
            {
                res.error.code = 400;
                res.error.message = "Danh sách bị trùng khóa ánh xạ đơn vị.";
                return res;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            try
            {
                var externalIds = items.Select(x => x.ExternalId.Value).Distinct().ToList();
                var keys = items.Select(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToHashSet();
                // Giữ cả bản ghi xóa mềm để cùng khóa nguồn luôn trỏ đúng ID DV.
                var existing = await ScopedBusinessUnits().Where(x => x.SupplierId == request.SupplierId
                    && x.ExternalId.HasValue && externalIds.Contains(x.ExternalId.Value) && x.ExternalType != null)
                    .ToListAsync(cancellationToken);
                var groups = existing.Where(x => keys.Contains((x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)))
                    .GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToList();
                if (groups.Any(x => x.Count() > 1))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Dữ liệu DV có khóa ánh xạ đơn vị bị trùng; cần đối chiếu trước khi nhận.";
                    return res;
                }
                var bySource = groups.ToDictionary(x => x.Key, x => x.Single());

                var now = DateTime.Now;
                var creates = new List<BusinessUnit>();
                var received = new List<BusinessUnit>();
                foreach (var item in items)
                {
                    if (!bySource.TryGetValue((item.ExternalType.ToUpperInvariant(), item.ExternalId.Value), out var data))
                    {
                        data = new BusinessUnit { SupplierId = request.SupplierId, CreatedAt = now, CreatedBy = _currentUser.AccountId };
                        creates.Add(data);
                    }
                    else
                    {
                        data.UpdatedAt = now;
                        data.UpdatedBy = _currentUser.AccountId;
                    }
                    data.ExternalId = item.ExternalId;
                    data.ExternalType = item.ExternalType;
                    data.Name = item.Name;
                    data.NameSlug = StringHelper.ToUrlClean(item.Name);
                    data.ShortName = item.ShortName?.Trim();
                    data.Type = item.Type;
                    data.AddressText = item.AddressText?.Trim();
                    data.Latitude = item.Latitude;
                    data.Longitude = item.Longitude;
                    data.Polygon = item.Polygon;
                    data.Status = item.Status;
                    received.Add(data);
                }
                _context.BusinessUnits.AddRange(creates);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                res.data = received.Select(x => new MRes_Integration_Receive
                {
                    Id = x.Id, ExternalId = x.ExternalId.Value, ExternalType = x.ExternalType
                }).ToList();
                res.data2nd = new { CreatedCount = creates.Count, UpdatedCount = items.Count - creates.Count };
                res.result = 1;
                res.error.message = "Đã nhận dữ liệu đơn vị.";
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
        }
        return res;
    }

    private IQueryable<Account> ScopedAccounts()
    {
        return _context.Accounts.Where(x => _currentUser.AccountType == EN_Account_Type.ADM
            || x.SupplierId == _currentUser.SupplierId);
    }

    /// <summary>Nhận lô tài khoản theo khóa nguồn trong Supplier.</summary>
    public async Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveAccounts(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<List<MRes_Integration_Receive>>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.JsonData))
            {
                res.error.code = 400;
                res.error.message = "Vui lòng cung cấp dữ liệu đồng bộ.";
                return res;
            }
            var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
            if (denied != null)
                return denied;

            var items = JsonConvert.DeserializeObject<List<MReq_Integration_Account>>(request.JsonData) ?? [];
            if (items.Count == 0 || items.Any(x => x == null || !x.ExternalId.HasValue
                || string.IsNullOrWhiteSpace(x.ExternalType) || string.IsNullOrWhiteSpace(x.Phone)
                || string.IsNullOrWhiteSpace(x.FirstName) || string.IsNullOrWhiteSpace(x.LastName)))
            {
                res.error.code = 400;
                res.error.message = "Mỗi tài khoản cần ExternalId, ExternalType, số điện thoại và họ tên.";
                return res;
            }
            foreach (var item in items)
            {
                item.ExternalType = item.ExternalType.Trim();
                item.Phone = item.Phone.Trim();
                item.FirstName = item.FirstName.Trim();
                item.LastName = item.LastName.Trim();
                item.Email = string.IsNullOrWhiteSpace(item.Email) ? null : item.Email.Trim().ToLowerInvariant();
            }
            if (items.GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId)).Any(x => x.Count() > 1)
                || items.GroupBy(x => x.Phone, StringComparer.OrdinalIgnoreCase).Any(x => x.Count() > 1)
                || items.Where(x => x.Email != null).GroupBy(x => x.Email, StringComparer.OrdinalIgnoreCase).Any(x => x.Count() > 1))
            {
                res.error.code = 400;
                res.error.message = "Danh sách bị trùng khóa ánh xạ, số điện thoại hoặc email.";
                return res;
            }

            // User chốt đồng bộ lại cũng đặt username/mật khẩu theo Phone; băm trước khi giữ khóa DB.
            var passwords = items.ToDictionary(x => x.Phone,
                x => BCrypt.Net.BCrypt.HashString(x.Phone, BCrypt.Net.SaltRevision.Revision2Y));
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            try
            {
                var externalIds = items.Select(x => x.ExternalId.Value).Distinct().ToList();
                var keys = items.Select(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToHashSet();
                var existing = await ScopedAccounts().Include(x => x.AccountDetail)
                    .Where(x => x.SupplierId == request.SupplierId && x.ExternalId.HasValue
                        && externalIds.Contains(x.ExternalId.Value) && x.ExternalType != null)
                    .ToListAsync(cancellationToken);
                var groups = existing.Where(x => keys.Contains((x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)))
                    .GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToList();
                if (groups.Any(x => x.Count() > 1) || groups.Any(x => x.Any(a => a.AccountType != EN_Account_Type.CUS)))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Khóa nguồn bị trùng trong DV hoặc đang trỏ vào tài khoản quản trị; cần đối chiếu ánh xạ.";
                    return res;
                }
                var bySource = groups.ToDictionary(x => x.Key, x => x.Single());
                var updatedIds = bySource.Values.Select(x => x.Id).ToList();
                var phones = items.Select(x => x.Phone).ToList();
                var emails = items.Where(x => x.Email != null).Select(x => x.Email).ToList();
                // Giữ kiểm trùng toàn hệ thống như Account.Create, kể cả với Supplier khác.
                if (await _context.Accounts.AsNoTracking().AnyAsync(x => x.Status != -1 && !updatedIds.Contains(x.Id)
                    && (phones.Contains(x.UserName) || phones.Contains(x.Phone) || (x.Email != null && emails.Contains(x.Email))), cancellationToken))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Số điện thoại, tên đăng nhập hoặc email đã thuộc tài khoản khác; không tự ghép theo SĐT.";
                    return res;
                }

                var now = DateTime.Now;
                var creates = new List<Account>();
                var received = new List<Account>();
                foreach (var item in items)
                {
                    if (!bySource.TryGetValue((item.ExternalType.ToUpperInvariant(), item.ExternalId.Value), out var data))
                    {
                        data = new Account { SupplierId = request.SupplierId };
                        creates.Add(data);
                    }
                    if (data.AccountDetail == null)
                        data.AccountDetail = new AccountDetail { CreatedAt = now, CreatedBy = _currentUser.AccountId };
                    else
                    {
                        data.AccountDetail.UpdatedAt = now;
                        data.AccountDetail.UpdatedBy = _currentUser.AccountId;
                    }
                    data.ExternalId = item.ExternalId;
                    data.ExternalType = item.ExternalType;
                    data.UserName = item.Phone;
                    data.Password = passwords[item.Phone];
                    data.FirstName = item.FirstName;
                    data.LastName = item.LastName;
                    data.Phone = item.Phone;
                    data.Email = item.Email;
                    data.AddressText = item.AddressText?.Trim();
                    data.AccountType = EN_Account_Type.CUS;
                    data.IsDriver = item.IsDriver;
                    data.Status = item.Status;
                    data.AccountDetail.FirstNameSlug = StringHelper.ToUrlClean(item.FirstName);
                    data.AccountDetail.LastNameSlug = StringHelper.ToUrlClean(item.LastName);
                    data.AccountDetail.QrCode = item.QrCode?.Trim();
                    data.AccountDetail.Birthday = item.Birthday;
                    data.AccountDetail.Gender = item.Gender;
                    data.AccountDetail.IdCard = item.IdCard?.Trim();
                    data.AccountDetail.TaxNumber = item.TaxNumber?.Trim();
                    data.AccountDetail.Position = item.Position?.Trim();
                    data.AccountDetail.Remark = item.Remark?.Trim();
                    received.Add(data);
                }
                var inactiveAccountIds = received.Where(x => x.Id > 0 && x.Status == 0)
                    .Select(x => x.Id).ToList();
                if (inactiveAccountIds.Count > 0)
                {
                    await _context.TransportVehicles
                        .Where(x => x.DriverId.HasValue && inactiveAccountIds.Contains(x.DriverId.Value)
                            && x.BusinessUnit.SupplierId == request.SupplierId)
                        .ExecuteUpdateAsync(x => x.SetProperty(v => v.DriverId, (int?)null)
                            .SetProperty(v => v.UpdatedAt, now)
                            .SetProperty(v => v.UpdatedBy, (int?)_currentUser.AccountId), cancellationToken);
                }

                _context.Accounts.AddRange(creates);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                res.data = received.Select(x => new MRes_Integration_Receive
                {
                    Id = x.Id, ExternalId = x.ExternalId.Value, ExternalType = x.ExternalType
                }).ToList();
                res.data2nd = new { CreatedCount = creates.Count, UpdatedCount = items.Count - creates.Count };
                res.result = 1;
                res.error.message = "Đã nhận dữ liệu tài khoản.";
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
        }
        return res;
    }

    private IQueryable<TransportVehicle> ScopedTransportVehicles()
    {
        return _context.TransportVehicles.Where(x => _currentUser.AccountType == EN_Account_Type.ADM
            || x.BusinessUnit.SupplierId == _currentUser.SupplierId);
    }

    /// <summary>Nhận lô phương tiện theo khóa nguồn trong Supplier.</summary>
    public async Task<ResponseData<List<MRes_Integration_Receive>>> ReceiveTransportVehicles(MReq_Integration_Receive request,
        CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<List<MRes_Integration_Receive>>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.JsonData))
            {
                res.error.code = 400;
                res.error.message = "Vui lòng cung cấp dữ liệu đồng bộ.";
                return res;
            }
            var denied = await SharedSystemSupport.CheckAccess(_context, _currentUser, request.SupplierId, requireAdmin: true);
            if (denied != null)
                return denied;

            var items = JsonConvert.DeserializeObject<List<MReq_Integration_TransportVehicle>>(request.JsonData) ?? [];
            if (items.Count == 0 || items.Any(x => x == null || !x.ExternalId.HasValue
                || string.IsNullOrWhiteSpace(x.ExternalType) || x.BusinessUnitObj == null
                || !x.BusinessUnitObj.ExternalId.HasValue || string.IsNullOrWhiteSpace(x.BusinessUnitObj.ExternalType)
                || (x.DriverObj != null && (!x.DriverObj.ExternalId.HasValue || string.IsNullOrWhiteSpace(x.DriverObj.ExternalType)))))
            {
                res.error.code = 400;
                res.error.message = "Mỗi xe và tham chiếu đơn vị/tài xế cần đủ ExternalId, ExternalType; DriverObj có thể null.";
                return res;
            }
            foreach (var item in items)
            {
                item.ExternalType = item.ExternalType.Trim();
                item.BusinessUnitObj.ExternalType = item.BusinessUnitObj.ExternalType.Trim();
                if (item.DriverObj != null)
                    item.DriverObj.ExternalType = item.DriverObj.ExternalType.Trim();
                item.Code = string.IsNullOrWhiteSpace(item.Code) ? null : item.Code.Trim().ToUpperInvariant();
                item.LicensePlate = string.IsNullOrWhiteSpace(item.LicensePlate) ? null : item.LicensePlate.Trim().ToUpperInvariant();
            }
            if (items.GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId)).Any(x => x.Count() > 1)
                || items.Where(x => x.Status != -1 && x.Code != null).GroupBy(x => x.Code).Any(x => x.Count() > 1)
                || items.Where(x => x.Status != -1 && x.LicensePlate != null).GroupBy(x => x.LicensePlate).Any(x => x.Count() > 1))
            {
                res.error.code = 400;
                res.error.message = "Danh sách bị trùng khóa ánh xạ, mã xe hoặc biển số.";
                return res;
            }

            var externalIds = items.Select(x => x.ExternalId.Value).Distinct().ToList();
            var keys = items.Select(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToHashSet();

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            try
            {
                var unitIds = items.Select(x => x.BusinessUnitObj.ExternalId.Value).Distinct().ToList();
                var unitKeys = items.Select(x => (x.BusinessUnitObj.ExternalType.ToUpperInvariant(), x.BusinessUnitObj.ExternalId.Value)).ToHashSet();
                var units = await _context.BusinessUnits.AsNoTracking().Where(x => x.SupplierId == request.SupplierId
                    && x.Status != -1 && x.ExternalId.HasValue && unitIds.Contains(x.ExternalId.Value) && x.ExternalType != null)
                    .Select(x => new { x.Id, x.ExternalId, x.ExternalType }).ToListAsync(cancellationToken);
                var unitGroups = units.Where(x => unitKeys.Contains((x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)))
                    .GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToList();
                if (unitGroups.Count != unitKeys.Count || unitGroups.Any(x => x.Count() > 1))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Đơn vị chưa có ánh xạ duy nhất trong Supplier; nhận BusinessUnit trước khi nhận xe.";
                    return res;
                }
                var unitBySource = unitGroups.ToDictionary(x => x.Key, x => x.Single().Id);

                var driverIds = items.Where(x => x.DriverObj != null).Select(x => x.DriverObj.ExternalId.Value).Distinct().ToList();
                var driverKeys = items.Where(x => x.DriverObj != null)
                    .Select(x => (x.DriverObj.ExternalType.ToUpperInvariant(), x.DriverObj.ExternalId.Value)).ToHashSet();
                var driverBySource = new Dictionary<(string, int), int>();
                if (driverIds.Count > 0)
                {
                    var drivers = await _context.Accounts.AsNoTracking().Where(x => x.SupplierId == request.SupplierId
                        && x.Status != -1 && x.ExternalId.HasValue && driverIds.Contains(x.ExternalId.Value) && x.ExternalType != null)
                        .Select(x => new { x.Id, x.ExternalId, x.ExternalType }).ToListAsync(cancellationToken);
                    var driverGroups = drivers.Where(x => driverKeys.Contains((x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)))
                        .GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToList();
                    if (driverGroups.Count != driverKeys.Count || driverGroups.Any(x => x.Count() > 1))
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        res.error.code = 400;
                        res.error.message = "Tài xế chưa có ánh xạ duy nhất trong Supplier; nhận Account trước khi nhận xe.";
                        return res;
                    }
                    driverBySource = driverGroups.ToDictionary(x => x.Key, x => x.Single().Id);
                }

                var existing = await ScopedTransportVehicles().Where(x => x.BusinessUnit.SupplierId == request.SupplierId
                    && x.ExternalId.HasValue && externalIds.Contains(x.ExternalId.Value) && x.ExternalType != null)
                    .ToListAsync(cancellationToken);
                var groups = existing.Where(x => keys.Contains((x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)))
                    .GroupBy(x => (x.ExternalType.ToUpperInvariant(), x.ExternalId.Value)).ToList();
                if (groups.Any(x => x.Count() > 1))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Dữ liệu DV có khóa ánh xạ xe bị trùng; cần đối chiếu trước khi nhận.";
                    return res;
                }
                var bySource = groups.ToDictionary(x => x.Key, x => x.Single());
                var vehicleIds = bySource.Values.Select(x => x.Id).ToList();
                if (vehicleIds.Count > 0 && await _context.VehicleHandovers.AsNoTracking()
                    .AnyAsync(x => vehicleIds.Contains(x.TransportVehicleId)
                        && x.Status == (short)EN_VehicleHandover_Status.Pending, cancellationToken))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Xe đang chờ nhận bàn giao, không nhận đồng bộ ghi đè.";
                    return res;
                }
                var statusChangeIds = new List<int>();
                foreach (var item in items)
                {
                    if (!bySource.TryGetValue((item.ExternalType.ToUpperInvariant(), item.ExternalId.Value), out var data))
                        continue;
                    if (data.BusinessUnitId != unitBySource[(item.BusinessUnitObj.ExternalType.ToUpperInvariant(), item.BusinessUnitObj.ExternalId.Value)])
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        res.error.code = 400;
                        res.error.message = "Chỉ được thay đổi đơn vị quản lý xe qua nghiệp vụ bàn giao.";
                        return res;
                    }
                    if (item.Status is 0 or -1 && item.Status != data.Status)
                        statusChangeIds.Add(data.Id);
                }
                if (statusChangeIds.Count > 0 && await _context.TransportVehicleTrips.AsNoTracking()
                    .AnyAsync(x => statusChangeIds.Contains(x.TransportVehicleId)
                        && x.Status == (short)EN_TransportVehicleTrip_Status.Active, cancellationToken))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Không được khóa hoặc xóa xe đang có phân công hiệu lực.";
                    return res;
                }
                var updatedIds = bySource.Values.Select(x => x.Id).ToList();
                var codes = items.Where(x => x.Status != -1 && x.Code != null).Select(x => x.Code).ToList();
                var plates = items.Where(x => x.Status != -1 && x.LicensePlate != null).Select(x => x.LicensePlate).ToList();
                if (await ScopedTransportVehicles().AsNoTracking().AnyAsync(x => x.BusinessUnit.SupplierId == request.SupplierId
                    && x.Status != -1 && !updatedIds.Contains(x.Id)
                    && ((x.Code != null && codes.Contains(x.Code)) || (x.LicensePlate != null && plates.Contains(x.LicensePlate))), cancellationToken))
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    res.error.code = 400;
                    res.error.message = "Mã xe hoặc biển số đã thuộc xe khác trong Supplier; không tự ghép dữ liệu.";
                    return res;
                }

                var now = DateTime.Now;
                var creates = new List<TransportVehicle>();
                var received = new List<TransportVehicle>();
                foreach (var item in items)
                {
                    if (!bySource.TryGetValue((item.ExternalType.ToUpperInvariant(), item.ExternalId.Value), out var data))
                    {
                        data = new TransportVehicle { CreatedAt = now, CreatedBy = _currentUser.AccountId };
                        creates.Add(data);
                    }
                    else
                    {
                        data.UpdatedAt = now;
                        data.UpdatedBy = _currentUser.AccountId;
                    }
                    data.ExternalId = item.ExternalId;
                    data.ExternalType = item.ExternalType;
                    data.BusinessUnitId = unitBySource[(item.BusinessUnitObj.ExternalType.ToUpperInvariant(), item.BusinessUnitObj.ExternalId.Value)];
                    data.DriverId = item.DriverObj == null ? null
                        : driverBySource[(item.DriverObj.ExternalType.ToUpperInvariant(), item.DriverObj.ExternalId.Value)];
                    data.Code = item.Code;
                    data.LicensePlate = item.LicensePlate;
                    data.Type = item.Type;
                    data.TypeCar = item.TypeCar?.Trim();
                    data.VehicleTonnage = item.VehicleTonnage;
                    data.VehicleWeight = item.VehicleWeight;
                    data.Odometer = item.Odometer;
                    data.FuelConsumption = item.FuelConsumption;
                    data.ImageUrl = item.ImageUrl?.Trim();
                    data.ImageList = item.ImageList;
                    data.Remark = item.Remark?.Trim();
                    data.Sort = item.Sort;
                    data.Status = item.Status;
                    received.Add(data);
                }
                _context.TransportVehicles.AddRange(creates);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                res.data = received.Select(x => new MRes_Integration_Receive
                {
                    Id = x.Id, ExternalId = x.ExternalId.Value, ExternalType = x.ExternalType
                }).ToList();
                res.data2nd = new { CreatedCount = creates.Count, UpdatedCount = items.Count - creates.Count };
                res.result = 1;
                res.error.message = "Đã nhận dữ liệu xe; không tạo sự kiện gửi ngược.";
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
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
