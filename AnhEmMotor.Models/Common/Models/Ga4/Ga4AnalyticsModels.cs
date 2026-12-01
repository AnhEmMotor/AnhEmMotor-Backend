using System.Text.Json.Serialization;

namespace Application.Common.Models.Ga4;

public record Ga4OverviewDto
{
    [JsonPropertyName("startDate")]
    public string StartDate { get; init; } = string.Empty;

    [JsonPropertyName("endDate")]
    public string EndDate { get; init; } = string.Empty;

    [JsonPropertyName("sessions")]
    public long Sessions { get; init; }

    [JsonPropertyName("totalUsers")]
    public long TotalUsers { get; init; }

    [JsonPropertyName("newUsers")]
    public long NewUsers { get; init; }

    [JsonPropertyName("activeUsers")]
    public long ActiveUsers { get; init; }

    [JsonPropertyName("screenPageViews")]
    public long ScreenPageViews { get; init; }

    [JsonPropertyName("engagementRate")]
    public double EngagementRate { get; init; }

    [JsonPropertyName("averageSessionDuration")]
    public double AverageSessionDuration { get; init; }

    [JsonPropertyName("keyEvents")]
    public double KeyEvents { get; init; }
}

public record Ga4DimensionRowDto
{
    [JsonPropertyName("label")]
    public string Label { get; init; } = string.Empty;

    [JsonPropertyName("sessions")]
    public long Sessions { get; init; }

    [JsonPropertyName("totalUsers")]
    public long TotalUsers { get; init; }

    [JsonPropertyName("newUsers")]
    public long NewUsers { get; init; }

    [JsonPropertyName("activeUsers")]
    public long ActiveUsers { get; init; }

    [JsonPropertyName("screenPageViews")]
    public long ScreenPageViews { get; init; }

    [JsonPropertyName("engagementRate")]
    public double EngagementRate { get; init; }

    [JsonPropertyName("averageSessionDuration")]
    public double AverageSessionDuration { get; init; }

    [JsonPropertyName("keyEvents")]
    public double KeyEvents { get; init; }
}

public record Ga4ReportDto<T>
{
    [JsonPropertyName("propertyId")]
    public string PropertyId { get; init; } = string.Empty;

    [JsonPropertyName("startDate")]
    public string StartDate { get; init; } = string.Empty;

    [JsonPropertyName("endDate")]
    public string EndDate { get; init; } = string.Empty;

    [JsonPropertyName("rows")]
    public IReadOnlyList<T> Rows { get; init; } = [];

    [JsonPropertyName("rowCount")]
    public int RowCount { get; init; }
}

public record Ga4RealtimeRowDto
{
    [JsonPropertyName("label")]
    public string Label { get; init; } = string.Empty;

    [JsonPropertyName("activeUsers")]
    public long ActiveUsers { get; init; }

    [JsonPropertyName("screenPageViews")]
    public long ScreenPageViews { get; init; }
}

public record Ga4RealtimeDto
{
    [JsonPropertyName("activeUsers")]
    public long ActiveUsers { get; init; }

    [JsonPropertyName("screenPageViews")]
    public long ScreenPageViews { get; init; }

    [JsonPropertyName("byMinute")]
    public IReadOnlyList<Ga4RealtimeRowDto> ByMinute { get; init; } = [];

    [JsonPropertyName("bySource")]
    public IReadOnlyList<Ga4RealtimeRowDto> BySource { get; init; } = [];

    [JsonPropertyName("byDevice")]
    public IReadOnlyList<Ga4RealtimeRowDto> ByDevice { get; init; } = [];

    [JsonPropertyName("retrievedAt")]
    public string RetrievedAt { get; init; } = string.Empty;
}

public record Ga4ReportRequest
{
    public DateOnly StartDate { get; init; }

    public DateOnly EndDate { get; init; }

    public string? Dimension { get; init; }

    public int Limit { get; init; } = 100;
}

public record Ga4PublicConfigDto(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("storeMeasurementId")] string StoreMeasurementId);

public record Ga4ClientEvent(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("timestamp")] DateTimeOffset? Timestamp = null,
    [property: JsonPropertyName("params")] IReadOnlyDictionary<string, object>? Params = null);

public record Ga4TrackEventsRequest
{
    [JsonPropertyName("clientId")]
    public string ClientId { get; init; } = string.Empty;

    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    [JsonPropertyName("events")]
    public IReadOnlyList<Ga4ClientEvent> Events { get; init; } = [];
}
