using Application.ApiContracts.InventoryReport.Responses;
using Application.Common.Models;
using Application.Features.InventoryReports.Queries.ExportInventoryReport;
using Application.Features.InventoryReports.Queries.GetInventoryReportDetail;
using Application.Features.InventoryReports.Queries.GetInventoryReportSummary;
using Domain.Primitives;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiController]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class InventoryReportController(IMediator mediator) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<InventoryReportSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInventoryReportSummaryAsync(
        [FromQuery] GetInventoryReportSummaryQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportInventoryReportAsync(
        [FromQuery] ExportInventoryReportQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(InventoryReportDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInventoryReportDetailAsync(
        [FromQuery] int variantId,
        [FromQuery] int? colorId,
        CancellationToken cancellationToken)
    {
        var query = new GetInventoryReportDetailQuery { VariantId = variantId, ColorId = colorId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }
}
