using Application.Features.InventoryLedgers.Queries.ExportInventoryLedger;
using Application.Features.InventoryLedgers.Queries.GetInventoryLedger;
using Application.Models.Request;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers;

[Route("[controller]/[action]")]
public class InventoryReportController : ApiController
{
    private readonly IS_InventoryReport _s_InventoryReport;
    private readonly IMediator _mediator;

    public InventoryReportController(IS_InventoryReport inventoryReportService, IMediator mediator)
    {
        _s_InventoryReport = inventoryReportService;
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetInventoryReportSummary([FromQuery] MReq_InventoryReport_Summary request)
    {
        var res = await _s_InventoryReport.GetInventoryReportSummary(request);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> ExportInventoryReport([FromQuery] MReq_InventoryReport_Export request)
    {
        var res = await _s_InventoryReport.ExportInventoryReport(request);
        if (res.result == 1 && res.data != null)
        {
            return File(res.data.FileContents, res.data.ContentType, res.data.FileName);
        }
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetInventoryReportDetail([FromQuery] int variantId, [FromQuery] int? colorId)
    {
        var res = await _s_InventoryReport.GetInventoryReportDetail(variantId, colorId);
        return Ok(res);
    }

    [HttpGet("/InventoryLedgers/GetInventoryLedger")]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryLedger([FromQuery] GetInventoryLedgerQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/InventoryLedgers/ExportInventoryLedger")]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> ExportInventoryLedger([FromQuery] ExportInventoryLedgerQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }
}
