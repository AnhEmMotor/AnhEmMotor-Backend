using Application.Common.Interfaces;

namespace Application.Features.ChatTools.Common;

public static class ChatToolDateRange
{
    private const int DefaultDays = 30;
    private const int MaxSpanDays = 365;

    public static (DateTimeOffset Start, DateTimeOffset End) Resolve(
        DateOnly? fromDate,
        DateOnly? toDate,
        IServerDateProvider dateProvider)
    {
        var today = dateProvider.VietnamToday;
        var end = toDate.HasValue
            ? AsUtcOffset(dateProvider.VietnamDayRangeUtc(toDate.Value).EndUtc).AddTicks(-1)
            : AsUtcOffset(dateProvider.VietnamDayRangeUtc(today).EndUtc).AddTicks(-1);
        var start = fromDate.HasValue
            ? AsUtcOffset(dateProvider.VietnamDayRangeUtc(fromDate.Value).StartUtc)
            : end.AddDays(-DefaultDays);
        if ((end - start).TotalDays > MaxSpanDays)
        {
            start = end.AddDays(-MaxSpanDays);
        }
        return (start, end);
    }

    public static string FormatVietnamRange(DateTimeOffset start, DateTimeOffset end)
    {
        var vnStart = start.ToOffset(TimeSpan.FromHours(7)).Date;
        var vnEnd = end.ToOffset(TimeSpan.FromHours(7)).Date;
        return $"{vnStart:yyyy-MM-dd} đến {vnEnd:yyyy-MM-dd}";
    }

    private static DateTimeOffset AsUtcOffset(DateTime utcDateTime) => new(
        DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc));
}
