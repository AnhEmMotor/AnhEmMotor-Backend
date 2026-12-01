using Application.DTOs.StoreChat;
using Domain.Entities;

namespace Application.Interfaces.Repositories.StoreChat;

public interface IStoreChatReadRepository
{
    public Task<StoreChatSession?> GetSessionByVisitorKeyAsync(
        string visitorKey,
        CancellationToken cancellationToken = default);

    public Task<StoreChatSession?> GetDeletedSessionByVisitorKeyAsync(
        string visitorKey,
        CancellationToken cancellationToken = default);

    public Task<StoreChatSession?> GetSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default);

    public Task<List<StoreChatMessage>> GetHistoryAsync(Guid sessionId, CancellationToken cancellationToken = default);

    public Task<List<StoreChatSessionListItemDto>> GetSessionsForStaffAsync(
        CancellationToken cancellationToken = default);

    public Task<string?> GetStaffNameAsync(Guid staffId, CancellationToken cancellationToken = default);
}
