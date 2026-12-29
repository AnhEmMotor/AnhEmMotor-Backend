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
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class SupplierController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Warehouse.SupplierManagement.Create, Permissions.Warehouse.SupplierManagement.Edit)]
    public async Task<IActionResult> GetPartnerTypes(CancellationToken cancellationToken)
    {
        var query = new GetPartnerTypesListQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> GetSuppliers([FromQuery] SieveModel sieveModel, [FromQuery] short? status, CancellationToken cancellationToken)
    {
        var query = new GetSuppliersListQuery() { SieveModel = sieveModel, Status = status };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> GetDeletedSuppliers([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDeletedSuppliersListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = Supplier.GetById)]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> GetSupplierById(int id, CancellationToken cancellationToken)
    {
        var query = new GetSupplierByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> GetSupplierPurchaseHistory(int id, [FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetSupplierPurchaseHistoryQuery() { SupplierId = id, SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateSupplierCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, Supplier.GetById, new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Create, Permissions.Warehouse.ReceiptManagement.Edit)]
    public async Task<IActionResult> GetSuppliersForInventoryReceipt([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetSuppliersListForInventoryReceiptManagerQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Edit)]
    public async Task<IActionResult> UpdateSupplier(int id, [FromBody] UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateSupplierCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Edit)]
    public async Task<IActionResult> UpdateSupplierStatus([FromQuery] int id, [FromQuery] short status, CancellationToken cancellationToken)
    {
        var command = new UpdateSupplierStatusCommand { Id = id, Status = status };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    public async Task<IActionResult> DeleteSupplier(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteSupplierCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    public async Task<IActionResult> RestoreSupplier(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreSupplierCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    public async Task<IActionResult> DeleteSuppliers([FromBody] DeleteManySuppliersCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManySuppliersCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Delete)]
    public async Task<IActionResult> RestoreSuppliers([FromBody] RestoreManySuppliersCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManySuppliersCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Edit)]
    public async Task<IActionResult> UpdateManySupplierStatus([FromQuery] short status, [FromBody] UpdateManySupplierStatusCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateManySupplierStatusCommand>() with { Status = status };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Warehouse.ReceiptManagement.Edit, Permissions.Warehouse.ReceiptManagement.Create)]
    public async Task<IActionResult> GetSupplierStatistics(CancellationToken cancellationToken)
    {
        var query = new GetSupplierStatisticsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> ExportSuppliers([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new ExportSuppliersQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    public async Task<IActionResult> CloneManySuppliers([FromBody] CloneManySuppliersCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ImportSuppliers([FromForm] ImportSuppliersCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.SupplierManagement.Create)]
    public async Task<IActionResult> GetImportTemplate(CancellationToken cancellationToken)
    {
        var query = new GetImportSupplierTemplateQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }
}
