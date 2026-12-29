using API_Transport_Management.Application.ServiceExternal;
using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services;

public interface IS_IntegrationOutbox
{
    ResponseData<Guid> Create(MReq_IntegrationOutbox_Create request);

    Task<ResponseData<MRes_IntegrationOutbox_Process>> SendPending(MReq_IntegrationOutbox_SendPending request, CancellationToken cancellationToken = default);

    Task<ResponseData<MRes_IntegrationOutbox_Detail>> GetById(long id, int supplierId);

    Task<ResponseData<List<MRes_IntegrationOutbox>>> GetListByFullParam(MReq_IntegrationOutbox_FullParam request);
}

/// <summary>
/// Ghi và gửi sự kiện đồng bộ khi tạo nghiệp vụ hoặc gọi API gửi lại; không có worker chạy nền.
/// </summary>
public class S_IntegrationOutbox : IS_IntegrationOutbox
{
    private readonly MainDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IMapper _mapper;
    private readonly ISE_Integration _sender;

    public S_IntegrationOutbox(MainDbContext context, ICurrentUser currentUser, IMapper mapper, ISE_Integration sender)
    {
        _context = context;
        _currentUser = currentUser;
        _mapper = mapper;
        _sender = sender;
    }

    private IQueryable<IntegrationOutbox> Scoped()
    {
        return _context.IntegrationOutboxes.Where(x => x.Supplier.Status == 1
            && (_currentUser.AccountType == EN_Account_Type.ADM || x.SupplierId == _currentUser.SupplierId));
    }

    /// <summary>
    /// Thêm sự kiện vào DbContext, chưa lưu DB; Service gọi hàm này phải SaveChanges và commit cùng dữ liệu nghiệp vụ.
    /// </summary>
    public ResponseData<Guid> Create(MReq_IntegrationOutbox_Create request)
    {
        var res = new ResponseData<Guid>();

        try
        {
            if (request == null || request.EntityId <= 0 || string.IsNullOrWhiteSpace(request.JsonData)
                || _context.Database.CurrentTransaction == null)
            {
                res.error.code = 400;
                res.error.message = "Cần ID nghiệp vụ, payload và transaction đang mở để tạo sự kiện đồng bộ.";

                return res;
            }

            if (!_currentUser.IsAuthenticated || (_currentUser.AccountType != EN_Account_Type.ADM
                && request.SupplierId != _currentUser.SupplierId))
            {
                res.error.code = 403;
                res.error.message = "Không có quyền tạo sự kiện trong Supplier này.";

                return res;
            }

            var data = new IntegrationOutbox
            {
                EventId = Guid.NewGuid(),
                SupplierId = request.SupplierId,
                EntityId = request.EntityId,
                EntityType = request.EntityType,
                EventType = request.EventType,
                Payload = request.JsonData,
                PayloadVersion = request.PayloadVersion,
                Status = (short)EN_IntegrationOutbox_Status.Pending,
                CreatedAt = DateTime.Now
            };
            _context.IntegrationOutboxes.Add(data);
            res.data = data.EventId;
            res.result = 1;
            res.error.code = 201;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
        }
        return res;
    }

    /// <summary>
    /// Chỉ gửi các ID Outbox được chọn, kiểm tra cả danh sách trong cùng Supplier trước khi gửi.
    /// Gửi tối đa 5 sự kiện đồng thời; không giữ transaction trong lúc gọi HTTP.
    /// </summary>
    public async Task<ResponseData<MRes_IntegrationOutbox_Process>> SendPending(
        MReq_IntegrationOutbox_SendPending request, CancellationToken cancellationToken = default)
    {
        var res = new ResponseData<MRes_IntegrationOutbox_Process>
        {
            data = new()
        };

        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SequenceIds))
            {
                res.error.code = 400;
                res.error.message = "Vui lòng chọn ID Outbox cần gửi, phân tách bằng dấu phẩy.";

                return res;
            }

            var selectedIds = request.SequenceIds.Split(',').Select(long.Parse).Distinct().ToList();
            if (selectedIds.Count > 20)
            {
                res.error.code = 400;
                res.error.message = "Mỗi lần gửi chỉ được chọn tối đa 20 ID Outbox khác nhau.";
                return res;
            }

            if (_context.Database.CurrentTransaction != null)
            {
                res.error.code = 400;
                res.error.message = "Chỉ gửi đồng bộ sau khi transaction nghiệp vụ đã kết thúc.";

                return res;
            }

            var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);

            if (accessError != null)
                return accessError;

            var query = Scoped().Where(x => x.SupplierId == request.SupplierId && selectedIds.Contains(x.Id));
            var existing = await query.AsNoTracking().OrderBy(x => x.Id)
                .ProjectTo<MRes_IntegrationOutbox>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            if (existing.Count != selectedIds.Count)
            {
                res.error.code = 400;
                res.error.message = "Có ID Outbox không tồn tại hoặc không thuộc Supplier được phép xử lý.";
                return res;
            }

            res.data.Results = existing;
            res.data.SentCount = existing.Count(x => x.Status == (short)EN_IntegrationOutbox_Status.Sent);
            res.data.FailedCount = existing.Count(x => x.Status == (short)EN_IntegrationOutbox_Status.Failed);
            if (res.data.SentCount == selectedIds.Count)
            {
                // Tất cả đã gửi thành công: không gọi HTTP, kể cả khi Supplier đã tắt đồng bộ.
                res.result = 1;
                return res;
            }

            var connection = await _context.Suppliers.AsNoTracking()
                .Where(x => x.Id == request.SupplierId && x.Status == 1)
                .Select(x => new MReq_Integration_Connection
                {
                    SupplierId = x.Id,
                    BaseUrl = x.SyncBaseUrl,
                    Username = x.SyncUsername,
                    ProtectedPassword = x.SyncPassword
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (connection == null || string.IsNullOrWhiteSpace(connection.BaseUrl)
                || string.IsNullOrWhiteSpace(connection.Username) || string.IsNullOrWhiteSpace(connection.ProtectedPassword))
            {
                res.error.code = 400;
                res.error.message = "Supplier không hoạt động hoặc chưa cấu hình đủ kết nối đồng bộ.";

                return res;
            }

            var now = DateTime.Now;
            now = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMillisecond));
            var lease = now.AddMinutes(5);
            List<IntegrationOutbox> claimed;

            // Bỏ bản sao đang được DbContext theo dõi để đọc trạng thái mới nhất từ DB, tránh dùng trạng thái cũ sau khi tạo sự kiện.
            foreach (var entry in _context.ChangeTracker.Entries<IntegrationOutbox>()
                .Where(x => x.State == EntityState.Unchanged).ToList())
                entry.State = EntityState.Detached;

            // Dùng transaction Serializable khi chọn và đánh dấu sự kiện đang xử lý để hai request không cùng giữ quyền gửi.
            await using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken))
            {
                try
                {
                    var selected = await query.OrderBy(x => x.Id).ToListAsync(cancellationToken);
                    if (selected.Count != selectedIds.Count)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        res.error.code = 400;
                        res.error.message = "Danh sách sự kiện đã thay đổi; vui lòng tải lại trước khi gửi.";
                        return res;
                    }

                    if (selected.Any(x => x.Status != (short)EN_IntegrationOutbox_Status.Sent
                        && !(((x.Status == (short)EN_IntegrationOutbox_Status.Pending
                                || x.Status == (short)EN_IntegrationOutbox_Status.Failed)
                                && (x.NextAttemptAt == null || x.NextAttemptAt <= now))
                            || (x.Status == (short)EN_IntegrationOutbox_Status.Processing
                                && (x.LockedUntil == null || x.LockedUntil <= now)))))
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        res.error.code = 409;
                        res.error.message = "Có sự kiện chưa đến hạn hoặc đang được request khác xử lý; chưa gửi danh sách đã chọn.";
                        return res;
                    }

                    claimed = selected.Where(x => x.Status != (short)EN_IntegrationOutbox_Status.Sent).ToList();

                    foreach (var item in claimed)
                    {
                        item.Status = (short)EN_IntegrationOutbox_Status.Processing;
                        item.AttemptCount++;
                        item.LockedUntil = lease;
                        item.LastError = null;
                    }

                    if (claimed.Count > 0)
                        await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);
                }
                catch
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    throw;
                }
            }

            if (claimed.Count == 0)
            {
                // Request khác có thể đã gửi thành công sau lần đọc đầu tiên.
                res.data.Results = await query.AsNoTracking().OrderBy(x => x.Id)
                    .ProjectTo<MRes_IntegrationOutbox>(_mapper.ConfigurationProvider)
                    .ToListAsync(cancellationToken);
                res.data.SentCount = res.data.Results.Count(x => x.Status == (short)EN_IntegrationOutbox_Status.Sent);
                res.data.FailedCount = res.data.Results.Count(x => x.Status == (short)EN_IntegrationOutbox_Status.Failed);
                res.result = res.data.SentCount == selectedIds.Count ? 1 : 0;
                res.error.code = res.result == 1 ? 200 : 409;
                res.error.message = res.result == 1 ? "Các sự kiện đã được đồng bộ thành công." : "Trạng thái sự kiện đã thay đổi; vui lòng kiểm tra lại.";
                return res;
            }

            res.data.ClaimedCount = claimed.Count;

            foreach (var item in claimed)
                _context.Entry(item).State = EntityState.Detached;

            // Gửi theo nhóm tối đa 5 sự kiện; dùng cấu hình đã lấy ở trên, không truy vấn DB trong vòng lặp.
            var outcomes = new Dictionary<long, ResponseData<MRes_Integration_Ack>>();
            foreach (var chunk in claimed.Chunk(5))
            {
                var sent = await Task.WhenAll(chunk.Select(async item =>
                {
                    var message = new MReq_Integration_Event
                    {
                        EventId = item.EventId,
                        EntityId = item.EntityId,
                        OccurredAt = item.CreatedAt,
                        EntityType = item.EntityType,
                        EventType = item.EventType,
                        PayloadVersion = item.PayloadVersion,
                        Data = JsonConvert.DeserializeObject<object>(item.Payload)
                    };
                    return (item.Id, Result: await _sender.Send(connection, message, cancellationToken));
                }));

                foreach (var item in sent)
                    outcomes.Add(item.Id, item.Result);
            }

            var ids = claimed.Select(x => x.Id).ToList();
            var attempts = claimed.ToDictionary(x => x.Id, x => x.AttemptCount);

            // Chỉ lưu kết quả nếu sự kiện vẫn thuộc lần xử lý này; tránh ghi đè khi hết hạn giữ quyền và request khác đã xử lý lại.
            await using (var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, CancellationToken.None))
            {
                try
                {
                    var owned = await _context.IntegrationOutboxes
                        .Where(x => ids.Contains(x.Id) && x.SupplierId == request.SupplierId
                            && x.Status == (short)EN_IntegrationOutbox_Status.Processing && x.LockedUntil == lease)
                        .ToListAsync(CancellationToken.None);

                    foreach (var item in owned)
                    {
                        if (item.AttemptCount != attempts[item.Id])
                            continue;

                        var outcome = outcomes[item.Id];
                        item.Status = outcome.result == 1
                            ? (short)EN_IntegrationOutbox_Status.Sent
                            : (short)EN_IntegrationOutbox_Status.Failed;
                        item.SentAt = outcome.result == 1 ? DateTime.Now : null;
                        item.LockedUntil = null;
                        item.NextAttemptAt = null;

                        var message = outcome.error?.message ?? "Gửi đồng bộ chưa thành công.";
                        item.LastError = outcome.result == 1 ? null : message[..Math.Min(message.Length, 2000)];
                    }

                    if (owned.Count > 0)
                        await _context.SaveChangesAsync(CancellationToken.None);

                    await transaction.CommitAsync(CancellationToken.None);
                }
                catch
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    throw;
                }
            }

            res.data.Results = await query.AsNoTracking()
                .OrderBy(x => x.Id)
                .ProjectTo<MRes_IntegrationOutbox>(_mapper.ConfigurationProvider)
                .ToListAsync();

            res.data.SentCount = res.data.Results.Count(x => x.Status == (short)EN_IntegrationOutbox_Status.Sent);
            res.data.FailedCount = res.data.Results.Count(x => x.Status == (short)EN_IntegrationOutbox_Status.Failed);

            res.result = res.data.SentCount == selectedIds.Count ? 1 : 0;
            res.error.code = res.result == 1 ? 200 : 502;
            res.error.message = res.result == 1 ? "Đồng bộ thành công." : "Một số sự kiện chưa đồng bộ; xem kết quả từng bản ghi.";
        }
        catch (OperationCanceledException)
        {
            res.error.code = 408;
            res.error.message = "Yêu cầu xử lý hàng đợi đã bị hủy; việc đang giữ sẽ được nhận lại sau khi hết hạn.";
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
        }
        return res;
    }

    public async Task<ResponseData<MRes_IntegrationOutbox_Detail>> GetById(long id, int supplierId)
    {
        var res = new ResponseData<MRes_IntegrationOutbox_Detail>();

        try
        {
            var accessError = await CheckAccess(_context, _currentUser, supplierId);
            if (accessError != null)
                return accessError;
            res.data = await Scoped().AsNoTracking().Where(x => x.Id == id && x.SupplierId == supplierId)
                .ProjectTo<MRes_IntegrationOutbox_Detail>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
            if (res.data == null)
            {
                res.error.code = 400;
                res.error.message = "Không tìm thấy sự kiện đồng bộ trong Supplier.";

                return res;
            }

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

    public async Task<ResponseData<List<MRes_IntegrationOutbox>>> GetListByFullParam(MReq_IntegrationOutbox_FullParam request)
    {
        var res = new ResponseData<List<MRes_IntegrationOutbox>>();

        try
        {
            if (request == null || request.FromDate > request.ToDate)
            {
                res.error.code = 400;
                res.error.message = "Khoảng ngày lọc không hợp lệ.";

                return res;
            }

            var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
            if (accessError != null)
                return accessError;
            var query = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId);
            if (request.FromDate.HasValue)
            {
                var from = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(x => x.CreatedAt >= from);
            }

            if (request.ToDate.HasValue && request.ToDate.Value < DateOnly.MaxValue)
            {
                var to = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                query = query.Where(x => x.CreatedAt < to);
            }

            if (request.Id > 0)
                query = query.Where(x => x.Id == request.Id.Value);

            if (request.EntityId > 0)
                query = query.Where(x => x.EntityId == request.EntityId.Value);

            if (!string.IsNullOrWhiteSpace(request.EntityType))
                query = query.Where(x => x.EntityType == request.EntityType);

            if (!string.IsNullOrWhiteSpace(request.EventType))
                query = query.Where(x => x.EventType == request.EventType);

            if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
            {
                var statuses = request.SequenceStatus.Split(',').Select(short.Parse).Distinct().ToList();
                query = query.Where(x => statuses.Contains(x.Status));
            }

            res.data = await query.OrderByDescending(x => x.Id)
                .ProjectTo<MRes_IntegrationOutbox>(_mapper.ConfigurationProvider)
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
