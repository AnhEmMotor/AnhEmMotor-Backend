using Application.DTOs.Chat;

namespace Application.Interfaces.Services;

public enum PendingSteeringAppendResult
{
    Appended,
    RunNotActive,
    TooMany,
    Conflict,
}

public interface IChatRunWriter
{
    public Task<long> AppendAsync(Guid runId, string type, object payload);

    public Task MarkRunningAsync(Guid runId, string instanceId);

    public Task CompleteAsync(Guid runId, string finalOutput, DateTime segmentStartedAt);

    public Task CancelAsync(Guid runId, string finalOutput, DateTime segmentStartedAt);

    public Task FailAsync(Guid runId, Exception ex);

    public Task UpdateHeartbeatAsync(Guid runId);

    public Task FlushPartialOutputAsync(Guid runId, string partialOutput);

    public Task<long> AppendSegmentAsync(Guid runId, string segmentOutput, DateTime segmentStartedAt);

    public Task<PendingSteeringAppendResult> AppendPendingSteeringAsync(
        Guid runId,
        SteeringQueueItem item,
        int maxPending);

    public Task<List<SteeringQueueItem>> PullPendingSteeringAsync(Guid runId);

    public Task SetRunMetaAsync(Guid runId, string? toolRegistryFingerprint, string? modelUsed);

    public Task AwaitingApprovalAsync(Guid runId, string finalOutput, DateTime segmentStartedAt);
}
