using Application.ApiContracts.Supplier.Responses;
using Application.Common.Models;
using Application.Features.InventoryReceipts.Queries.GetInventoryReceiptsBySupplierId;
using Application.Features.Suppliers.Commands.CloneManySuppliers;
using Application.Features.Suppliers.Commands.CreateSupplier;
using Application.Features.Suppliers.Commands.DeleteManySuppliers;
using Application.Features.Suppliers.Commands.DeleteSupplier;
using Application.Features.Suppliers.Commands.ImportSuppliers;
using Application.Features.Suppliers.Commands.RestoreManySuppliers;
using Application.Features.Suppliers.Commands.RestoreSupplier;
using Application.Features.Suppliers.Commands.UpdateManySupplierStatus;
using Application.Features.Suppliers.Commands.UpdateSupplier;
using Application.Features.Suppliers.Commands.UpdateSupplierStatus;
using Application.Features.Suppliers.Queries.ExportSuppliers;
using Application.Features.Suppliers.Queries.GetDeletedSuppliersList;
using Application.Features.Suppliers.Queries.GetImportSupplierTemplate;
using Application.Features.Suppliers.Queries.GetPartnerTypesList;
using Application.Features.Suppliers.Queries.GetSupplierById;
using Application.Features.Suppliers.Queries.GetSuppliersList;
using Application.Features.Suppliers.Queries.GetSuppliersListForInventoryReceiptManager;
using Application.Features.Suppliers.Queries.GetSupplierStatistics;
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class SupplierController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.SupplierManagement.View,
        Permissions.Warehouse.SupplierManagement.Create,
        Permissions.Warehouse.SupplierManagement.Edit)]
    [ProducesResponseType(typeof(List<PartnerTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPartnerTypesAsync(CancellationToken cancellationToken)
    {
        var query = new GetPartnerTypesListQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View)]
    [ProducesResponseType(typeof(PagedResult<SupplierResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSuppliersAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetSuppliersListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    [ProducesResponseType(typeof(PagedResult<SupplierResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeletedSuppliersAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetDeletedSuppliersListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet(Name = Supplier.GetById)]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSupplierByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = new GetSupplierByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    [ProducesResponseType(typeof(PagedResult<SupplierPurchaseHistoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSupplierPurchaseHistoryAsync(
        int id,
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetSupplierPurchaseHistoryQuery() { SupplierId = id, SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSupplierAsync(
        [FromBody] CreateSupplierCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateSupplierCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, Supplier.GetById, new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ReceiptManagement.Create,
        Permissions.Warehouse.ReceiptManagement.Edit)]
    [ProducesResponseType(typeof(PagedResult<SupplierResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSuppliersForInventoryReceiptAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetSuppliersListForInventoryReceiptManagerQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Edit)]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSupplierAsync(
        int id,
        [FromBody] UpdateSupplierCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateSupplierCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Edit)]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSupplierStatusAsync(
        int id,
        [FromBody] UpdateSupplierStatusCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateSupplierStatusCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSupplierAsync(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteSupplierCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreSupplierAsync(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreSupplierCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteSuppliersAsync(
        [FromBody] DeleteManySuppliersCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManySuppliersCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    [ProducesResponseType(typeof(List<SupplierResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreSuppliersAsync(
        [FromBody] RestoreManySuppliersCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManySuppliersCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Edit)]
    [ProducesResponseType(typeof(List<SupplierResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateManySupplierStatusAsync(
        [FromBody] UpdateManySupplierStatusCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateManySupplierStatusCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.SupplierManagement.View,
        Permissions.Warehouse.ReceiptManagement.Edit,
        Permissions.Warehouse.ReceiptManagement.Create)]
    [ProducesResponseType(typeof(SupplierStatisticsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSupplierStatisticsAsync(CancellationToken cancellationToken)
    {
        var query = new GetSupplierStatisticsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportSuppliersAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new ExportSuppliersQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CloneManySuppliersAsync(
        [FromBody] CloneManySuppliersCommand request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ImportSuppliersResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportSuppliersAsync(
        [FromForm] ImportSuppliersCommand request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetImportTemplateAsync(CancellationToken cancellationToken)
    {
        var query = new GetImportSupplierTemplateQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
