using Application.ApiContracts.Output.Responses;
using Application.Common.Models;
using Application.Features.Outputs.Commands.CancelOrderByBuyer;
using Application.Features.Outputs.Commands.CreateOutput;
using Application.Features.Outputs.Commands.CreateOutputByManager;
using Application.Features.Outputs.Commands.DeleteManyOutputs;
using Application.Features.Outputs.Commands.DeleteOutput;
using Application.Features.Outputs.Commands.RestoreManyOutputs;
using Application.Features.Outputs.Commands.RestoreOutput;
using Application.Features.Outputs.Commands.UpdateManyOutputStatus;
using Application.Features.Outputs.Commands.UpdateOutput;
using Application.Features.Outputs.Commands.UpdateOutputCompanyInvoice;
using Application.Features.Outputs.Commands.UpdateOutputForManager;
using Application.Features.Outputs.Commands.UpdateOutputStatus;
using Application.Features.Outputs.Queries.GetDeletedOutputsList;
using Application.Features.Outputs.Queries.GetOrderCancellableStatuses;
using Application.Features.Outputs.Queries.GetOrderLockedStatuses;
using Application.Features.Outputs.Queries.GetOrderStatusMap;
using Application.Features.Outputs.Queries.GetOrderStatusTransitionMap;
using Application.Features.Outputs.Queries.GetOutputById;
using Application.Features.Outputs.Queries.GetOutputForCurrentUserById;
using Application.Features.Outputs.Queries.GetOutputsByUserIdForManager;
using Application.Features.Outputs.Queries.GetOutputsForCurrentUser;
using Application.Features.Outputs.Queries.GetOutputsList;
using Application.Features.Outputs.Queries.GetOutputStatusList;
using Application.Features.Outputs.Queries.GetReturnableOutputById;
using Application.Features.Outputs.Queries.GetProvinces;
using Application.Features.Outputs.Queries.GetVehicleAssignmentRequirements;
using Application.Features.Outputs.Queries.GetVehicleAssignmentStatuses;
using Application.Features.Outputs.Queries.GetWards;
using Application.Interfaces.Services;
using Asp.Versioning;
using Domain.Constants.Order;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class SalesOrdersController(IMediator mediator, ICurrentUserContext currentUserContext) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MyOrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyPurchasesAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetOutputsForCurrentUserQuery(sieveModel);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyPurchaseByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOutputForCurrentUserByIdQuery(id), cancellationToken)
            .ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    [ProducesResponseType(typeof(PagedResult<OutputItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPurchasesByIDAsync(
        [FromQuery] SieveModel sieveModel,
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetOutputsByUserIdForManagerQuery(id, sieveModel);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.SalesInvoiceManagement.View)]
    [ProducesResponseType(typeof(PagedResult<OutputItemResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetConfirmedOutputsAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken,
        [FromQuery] string? search = null,
        [FromQuery] bool withoutContract = false)
    {
        return GetOutputsByStatusesAsync(sieveModel, search, OrderStatus.ConfirmedOrderStatuses, withoutContract, cancellationToken);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.SalesInvoiceManagement.View)]
    [ProducesResponseType(typeof(PagedResult<OutputItemResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetUnconfirmedOutputsAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken,
        [FromQuery] string? search = null)
    {
        return GetOutputsByStatusesAsync(sieveModel, search, OrderStatus.UnconfirmedOrderStatuses, false, cancellationToken);
    }

    [HttpGet]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    [ProducesResponseType(typeof(PagedResult<OutputItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeletedOutputsAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetDeletedOutputsListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.OrderManagement.Create,
        Permissions.Order.OrderManagement.Edit,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.DraftOrderManagement.Create,
        Permissions.Order.DraftOrderManagement.Edit,
        Permissions.Order.SalesInvoiceManagement.View,
        Permissions.Order.SalesInvoiceManagement.Create,
        Permissions.Order.SalesInvoiceManagement.Edit)]
    [ProducesResponseType(typeof(Dictionary<string, string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOutputStatusesAsync(CancellationToken cancellationToken)
    {
        var query = new GetOutputStatusListQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatusMapAsync(CancellationToken cancellationToken)
    {
        var query = new GetOrderStatusMapQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.OrderManagement.Create,
        Permissions.Order.OrderManagement.Edit,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.DraftOrderManagement.Create,
        Permissions.Order.DraftOrderManagement.Edit,
        Permissions.Order.SalesInvoiceManagement.View,
        Permissions.Order.SalesInvoiceManagement.Create,
        Permissions.Order.SalesInvoiceManagement.Edit)]
    [ProducesResponseType(typeof(Dictionary<string, IEnumerable<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransitionMapAsync(CancellationToken cancellationToken)
    {
        var query = new GetOrderStatusTransitionMapQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(OrderLockStatusResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLockedStatusesAsync(CancellationToken cancellationToken)
    {
        var query = new GetOrderLockedStatusesQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCancellableStatusesAsync(CancellationToken cancellationToken)
    {
        var query = new GetOrderCancellableStatusesQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVehicleAssignmentStatusesAsync(CancellationToken cancellationToken)
    {
        var query = new GetVehicleAssignmentStatusesQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.OrderManagement.ChangeStatus,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.DraftOrderManagement.ChangeStatus,
        Permissions.Order.SalesInvoiceManagement.View,
        Permissions.Order.SalesInvoiceManagement.ChangeStatus)]
    [ProducesResponseType(typeof(VehicleAssignmentRequirementResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVehicleAssignmentRequirementsAsync(
        int id,
        [FromQuery] string targetStatusId,
        CancellationToken cancellationToken)
    {
        var query = new GetVehicleAssignmentRequirementsQuery { Id = id, TargetStatusId = targetStatusId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet(Name = SaleOrders.GetById)]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.SalesInvoiceManagement.View)]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOutputByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = new GetOutputByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.View,
        Permissions.Order.DraftOrderManagement.View,
        Permissions.Order.SalesInvoiceManagement.View)]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReturnableOutputByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = new GetReturnableOutputByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.Create,
        Permissions.Order.DraftOrderManagement.Create,
        Permissions.Order.SalesInvoiceManagement.Create)]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOutputForAdminAsync(
        [FromBody] CreateOutputByManagerCommand request,
        CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<CreateOutputByManagerCommand>() with
        {
            CurrentUserId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, SaleOrders.GetById, new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOutputAsync(
        [FromBody] CreateOutputCommand request,
        CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<CreateOutputCommand>() with
        {
            BuyerId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, SaleOrders.GetById, new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPut]
    [Authorize]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOutputForManagerAsync(
        int id,
        [FromBody] UpdateOutputCommand request,
        CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<UpdateOutputCommand>() with
        {
            Id = id,
            CurrentUserId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [Authorize]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelMyOrderAsync(int id, CancellationToken cancellationToken)
    {
        var command = new CancelOrderByBuyerCommand { Id = id, CurrentUserId = currentUserContext.GetUserId() };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.Edit,
        Permissions.Order.DraftOrderManagement.Edit,
        Permissions.Order.SalesInvoiceManagement.Edit)]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOutputAsync(
        int id,
        [FromBody] UpdateOutputForManagerCommand request,
        CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<UpdateOutputForManagerCommand>() with
        {
            Id = id,
            CurrentUserId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.ChangeStatus,
        Permissions.Order.DraftOrderManagement.ChangeStatus,
        Permissions.Order.SalesInvoiceManagement.ChangeStatus)]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOutputStatusAsync(
        int id,
        [FromBody] UpdateOutputStatusCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateOutputStatusCommand>() with
        {
            Id = id,
            CurrentUserId = currentUserContext.GetUserId()
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.ChangeStatus,
        Permissions.Order.DraftOrderManagement.ChangeStatus,
        Permissions.Order.SalesInvoiceManagement.ChangeStatus)]
    [ProducesResponseType(typeof(List<OutputItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateManyOutputStatusAsync(
        [FromBody] UpdateManyOutputStatusCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateManyOutputStatusCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOutputAsync(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteOutputCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteManyOutputsAsync(
        [FromBody] DeleteManyOutputsCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManyOutputsCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreOutputAsync(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreOutputCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(List<OutputItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreManyOutputsAsync(
        [FromBody] RestoreManyOutputsCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManyOutputsCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [ProducesResponseType(typeof(OrderDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCompanyInvoiceAsync(
        int id,
        [FromBody] UpdateOutputCompanyInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    private async Task<IActionResult> GetOutputsByStatusesAsync(
        SieveModel sieveModel,
        string? search,
        IReadOnlyCollection<string> statusIds,
        bool withoutContract,
        CancellationToken cancellationToken)
    {
        var query = new GetOutputsListQuery { SieveModel = sieveModel, Search = search, StatusIds = statusIds, WithoutContract = withoutContract };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetProvinces(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProvincesQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetWards(int provinceId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWardsQuery(provinceId), cancellationToken);
        return HandleResult(result);
    }
}
