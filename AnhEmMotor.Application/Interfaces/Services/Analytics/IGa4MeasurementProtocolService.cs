using Application.Common.Models;

namespace Application.Interfaces.Services.Analytics;

public interface IGa4MeasurementProtocolService
{
    public bool IsConfigured();

    public Task<Result<bool>> SendEventsAsync(
        string clientId,
        string? userId,
        IReadOnlyList<MeasurementProtocolEvent> events,
        CancellationToken cancellationToken);
}

public record MeasurementProtocolEvent(string Name, DateTimeOffset Timestamp, IReadOnlyDictionary<string, object>? Params = null);
