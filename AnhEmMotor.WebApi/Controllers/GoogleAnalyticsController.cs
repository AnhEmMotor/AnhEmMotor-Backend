using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Common.Models.Ga4;
using Application.Interfaces.Services.Analytics;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Configurations.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class GoogleAnalyticsController(
    IOptions<GoogleAnalytics4Options> gaOptions,
    IGa4AnalyticsService ga4AnalyticsService,
    IGa4MeasurementProtocolService measurementProtocolService,
    IServerDateProvider dateProvider) : ApiController
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetPublicConfig()
    {
        var options = gaOptions.Value;
        return Ok(
            new Ga4PublicConfigDto(
                !string.IsNullOrWhiteSpace(options.MeasurementId),
                options.MeasurementId ?? string.Empty));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> TrackEvents(
        [FromBody] Ga4TrackEventsRequest request,
        CancellationToken cancellationToken)
    {
        if (!measurementProtocolService.IsConfigured())
        {
            return NoContent();
        }

        if (string.IsNullOrWhiteSpace(request.ClientId) || request.ClientId.Length > 128)
        {
            return BadRequest(ErrorResponse.FromError(Error.Failure("clientId không hợp lệ.")));
        }

        if (request.Events is null || request.Events.Count == 0)
        {
            return NoContent();
        }

        var result = await measurementProtocolService.SendEventsAsync(
                request.ClientId.Trim(),
                request.UserId,
                request.Events
                    .Take(10)
                    .Select(e => new MeasurementProtocolEvent(
                        e.Name,
                        e.Timestamp ?? dateProvider.VietnamNow,
                        e.Params))
                    .ToArray(),
                cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetOverview(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4OverviewDto());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetOverviewAsync(start, end, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetDailySeries(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetDailySeriesAsync(start, end, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetTopSources(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetTopSourcesAsync(start, end, Math.Clamp(limit, 1, 25), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetTopPages(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetTopPagesAsync(start, end, Math.Clamp(limit, 1, 25), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetDeviceBreakdown(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetDeviceBreakdownAsync(start, end, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetTopPageTitles(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetTopPageTitlesAsync(start, end, Math.Clamp(limit, 1, 25), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetOperatingSystemBreakdown(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetOperatingSystemBreakdownAsync(start, end, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetBrowserBreakdown(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4ReportDto<Ga4DimensionRowDto>());
        }

        var (start, end) = ResolveRange(from, to);
        var result = await ga4AnalyticsService.GetBrowserBreakdownAsync(start, end, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetRealtime(CancellationToken cancellationToken)
    {
        if (!ga4AnalyticsService.IsConfigured())
        {
            return Ok(new Ga4RealtimeDto());
        }

        var result = await ga4AnalyticsService.GetRealtimeAsync(cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    private (DateOnly Start, DateOnly End) ResolveRange(DateOnly? from, DateOnly? to)
    {
        var today = DateOnly.FromDateTime(dateProvider.VietnamNow.DateTime);
        var end = to.HasValue && to.Value <= today ? to.Value : today;
        var start = from.HasValue && from.Value < end ? from.Value : end.AddDays(-29);
        return (start, end);
    }
}
