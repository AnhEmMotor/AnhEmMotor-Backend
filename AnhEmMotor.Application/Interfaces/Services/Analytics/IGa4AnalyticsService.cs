using Application.Common.Models;
using Application.Common.Models.Ga4;

namespace Application.Interfaces.Services.Analytics;

public interface IGa4AnalyticsService
{
    public bool IsConfigured();

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> RunReportAsync(Ga4ReportRequest request, CancellationToken cancellationToken);

    public Task<Result<Ga4OverviewDto>> GetOverviewAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetDailySeriesAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetTopSourcesAsync(DateOnly startDate, DateOnly endDate, int limit, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetTopPagesAsync(DateOnly startDate, DateOnly endDate, int limit, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetDeviceBreakdownAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetTopPageTitlesAsync(DateOnly startDate, DateOnly endDate, int limit, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetOperatingSystemBreakdownAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);

    public Task<Result<Ga4ReportDto<Ga4DimensionRowDto>>> GetBrowserBreakdownAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);

    public Task<Result<Ga4RealtimeDto>> GetRealtimeAsync(CancellationToken cancellationToken);
}
