using Domain.Entities;

namespace Application.Interfaces.Repositories.StoreChat;

public interface IStoreChatUpdateRepository
{
    public void UpdateSession(StoreChatSession session);

    public Task<bool> TryAssignStaffAsync(Guid sessionId, Guid staffId, CancellationToken cancellationToken = default);

    public Task<bool> TryReleaseAsync(Guid sessionId, CancellationToken cancellationToken = default);

    public Task TouchLastMessageAtAsync(
        Guid sessionId,
        DateTime timestamp,
        CancellationToken cancellationToken = default);
}
