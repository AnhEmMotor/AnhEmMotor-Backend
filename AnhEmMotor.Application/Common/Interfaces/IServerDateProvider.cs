namespace Application.Common.Interfaces;

public interface IServerDateProvider
{
    public DateTimeOffset UtcNow { get; }

    public DateTimeOffset VietnamNow { get; }

    public DateOnly VietnamToday { get; }

    public (DateTime StartUtc, DateTime EndUtc) VietnamDayRangeUtc(DateOnly vietnamDate);
}
