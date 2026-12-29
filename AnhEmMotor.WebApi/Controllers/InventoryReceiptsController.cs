using Application.ApiContracts.InventoryReceipt.Responses;
using Application.Common.Models;
using Application.Features.InventoryReceipts.Commands.CreateInventoryReceipt;
using Application.Features.InventoryReceipts.Commands.DeleteInventoryReceipt;
using Application.Features.InventoryReceipts.Commands.DeleteManyInventoryReceipts;
using Application.Features.InventoryReceipts.Commands.ImportInventoryReceipts;
using Application.Features.InventoryReceipts.Commands.RestoreInventoryReceipt;
using Application.Features.InventoryReceipts.Commands.RestoreManyInventoryReceipts;
using Application.Features.InventoryReceipts.Commands.SendInventoryReceipt;
using Application.Features.InventoryReceipts.Commands.UpdateInventoryReceipt;
using Application.Features.InventoryReceipts.Commands.UpdateInventoryReceiptNotes;
using Application.Features.InventoryReceipts.Commands.UpdateInventoryReceiptStatus;
using Application.Features.InventoryReceipts.Queries.ExportInventoryReceipts;
using Application.Features.InventoryReceipts.Queries.GetDeletedInventoryReceiptsList;
using Application.Features.InventoryReceipts.Queries.GetImportInventoryReceiptTemplate;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptAuditLogs;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptById;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptsBySupplierId;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptsList;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptStats;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptStatusList;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class InventoryReceiptsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryReceipts([FromQuery] SieveModel sieveModel, [FromQuery] short? status, CancellationToken cancellationToken)
    {
        if (status.HasValue)
        {
            var statusText = EN_InventoryReceipt_StatusExtensions.ToDbStatus(status.Value);
            if (statusText is null)
            {
                return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status.Value}' không hợp lệ.", "status")));
            }
            sieveModel.Filters = string.IsNullOrWhiteSpace(sieveModel.Filters)
                ? $"StatusId=={statusText}"
                : $"{sieveModel.Filters},StatusId=={statusText}";
        }
        var query = new GetInventoryReceiptsListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryReceiptStats(CancellationToken cancellationToken)
    {
        var query = new GetInventoryReceiptStatsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.View, Permissions.Warehouse.ReceiptManagement.Create, Permissions.Warehouse.ReceiptManagement.Edit)]
    public async Task<IActionResult> GetInventoryReceiptStatuses(CancellationToken cancellationToken)
    {
        var query = new GetInventoryReceiptStatusListQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetDeletedInventoryReceipts([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDeletedInventoryReceiptsListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = InventoryReceipts.GetById)]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryReceiptById(int id, CancellationToken cancellationToken)
    {
        var query = new GetInventoryReceiptByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAllPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryReceiptsBySupplierId(int supplierId, [FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetInventoryReceiptsBySupplierIdQuery() { SieveModel = sieveModel, SupplierId = supplierId };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Create)]
    public async Task<IActionResult> CreateInventoryReceipt([FromBody] CreateInventoryReceiptCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateInventoryReceiptCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, InventoryReceipts.GetById, new { id = result.IsSuccess ? result.Value?.Id : null });
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Edit, Permissions.Warehouse.ReceiptManagement.ApproveReject)]
    public async Task<IActionResult> UpdateInventoryReceipt(int id, [FromBody] UpdateInventoryReceiptCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateInventoryReceiptCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.ApproveReject)]
    public async Task<IActionResult> UpdateInventoryReceiptStatus([FromQuery] int id, [FromQuery] short status, CancellationToken cancellationToken)
    {
        var statusText = EN_InventoryReceipt_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status}' không hợp lệ. Chỉ chấp nhận: 0 (Draft), 1 (Sent), 2 (Approve), 3 (Reject).", "status")));
        }
        var command = new UpdateInventoryReceiptStatusCommand { Id = id, StatusId = statusText };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Send)]
    public async Task<IActionResult> SendInventoryReceipt(int id, CancellationToken cancellationToken)
    {
        var command = new SendInventoryReceiptCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Edit)]
    public async Task<IActionResult> UpdateInventoryReceiptNotes(int id, [FromBody] UpdateInventoryReceiptNotesCommand request, CancellationToken cancellationToken)
    {
        var command = request with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Delete, Permissions.Warehouse.ReceiptManagement.ApproveReject)]
    public async Task<IActionResult> DeleteInventoryReceipt(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteInventoryReceiptCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Delete, Permissions.Warehouse.ReceiptManagement.ApproveReject)]
    public async Task<IActionResult> DeleteManyInventoryReceipts([FromBody] DeleteManyInventoryReceiptsCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManyInventoryReceiptsCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Delete)]
    public async Task<IActionResult> RestoreInventoryReceipt(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreInventoryReceiptCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Delete)]
    public async Task<IActionResult> RestoreManyInventoryReceipts([FromBody] RestoreManyInventoryReceiptsCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManyInventoryReceiptsCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryReceiptAuditLogs([FromQuery] int id, CancellationToken cancellationToken)
    {
        var query = new GetInventoryReceiptAuditLogsQuery { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Create)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ImportInventoryReceipts([FromForm] ImportInventoryReceiptsCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.Create)]
    public async Task<IActionResult> GetImportTemplate([FromQuery] int purchaseRequestId, CancellationToken cancellationToken)
    {
        var query = new GetImportInventoryReceiptTemplateQuery { PurchaseRequestId = purchaseRequestId };
        var result = await mediator.Send(query, cancellationToken);
        if (result.IsSuccess)
        {
            return File(
                result.Value,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Mau_nhap_phieu_nhap_kho.xlsx");
        }
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> ExportInventoryReceipts([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new ExportInventoryReceiptsQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return File(
            result,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "Danh_sach_phieu_nhap_kho.xlsx");
    }
}
