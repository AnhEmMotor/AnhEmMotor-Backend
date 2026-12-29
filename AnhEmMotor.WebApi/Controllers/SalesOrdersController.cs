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
using Domain.Constants.Order;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class SalesOrdersController(IMediator mediator, ICurrentUserContext currentUserContext) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetMyPurchases([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetOutputsForCurrentUserQuery(sieveModel);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetMyPurchaseById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOutputForCurrentUserByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetPurchasesByID([FromQuery] SieveModel sieveModel, Guid id, CancellationToken cancellationToken)
    {
        var query = new GetOutputsByUserIdForManagerQuery(id, sieveModel);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.DraftOrderManagement.View, Permissions.Order.SalesInvoiceManagement.View)]
    public Task<IActionResult> GetConfirmedOutputs([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken, [FromQuery] string? search = null, [FromQuery] bool withoutContract = false, [FromQuery] short? status = null)
    {
        if (status.HasValue)
        {
            var statusText = EN_Order_StatusExtensions.ToDbStatus(status.Value);
            if (statusText is null)
            {
                return Task.FromResult(HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status.Value}' không hợp lệ.", "status"))));
            }
            sieveModel.Filters = string.IsNullOrWhiteSpace(sieveModel.Filters)
                ? $"StatusId=={statusText}"
                : $"{sieveModel.Filters},StatusId=={statusText}";
        }
        return GetOutputsByStatusesAsync(sieveModel, search, OrderStatus.ConfirmedOrderStatuses, withoutContract, cancellationToken);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.DraftOrderManagement.View, Permissions.Order.SalesInvoiceManagement.View)]
    public Task<IActionResult> GetUnconfirmedOutputs([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken, [FromQuery] string? search = null, [FromQuery] short? status = null)
    {
        if (status.HasValue)
        {
            var statusText = EN_Order_StatusExtensions.ToDbStatus(status.Value);
            if (statusText is null)
            {
                return Task.FromResult(HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status.Value}' không hợp lệ.", "status"))));
            }
            sieveModel.Filters = string.IsNullOrWhiteSpace(sieveModel.Filters)
                ? $"StatusId=={statusText}"
                : $"{sieveModel.Filters},StatusId=={statusText}";
        }
        return GetOutputsByStatusesAsync(sieveModel, search, OrderStatus.UnconfirmedOrderStatuses, false, cancellationToken);
    }

    [HttpGet]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetDeletedOutputs([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDeletedOutputsListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.OrderManagement.Create, Permissions.Order.OrderManagement.Edit, Permissions.Order.DraftOrderManagement.View, Permissions.Order.DraftOrderManagement.Create, Permissions.Order.DraftOrderManagement.Edit, Permissions.Order.SalesInvoiceManagement.View, Permissions.Order.SalesInvoiceManagement.Create, Permissions.Order.SalesInvoiceManagement.Edit)]
    public async Task<IActionResult> GetOutputStatuses(CancellationToken cancellationToken)
    {
        var query = new GetOutputStatusListQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetStatusMap(CancellationToken cancellationToken)
    {
        var query = new GetOrderStatusMapQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.OrderManagement.Create, Permissions.Order.OrderManagement.Edit, Permissions.Order.DraftOrderManagement.View, Permissions.Order.DraftOrderManagement.Create, Permissions.Order.DraftOrderManagement.Edit, Permissions.Order.SalesInvoiceManagement.View, Permissions.Order.SalesInvoiceManagement.Create, Permissions.Order.SalesInvoiceManagement.Edit)]
    public async Task<IActionResult> GetTransitionMap(CancellationToken cancellationToken)
    {
        var query = new GetOrderStatusTransitionMapQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetLockedStatuses(CancellationToken cancellationToken)
    {
        var query = new GetOrderLockedStatusesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetCancellableStatuses(CancellationToken cancellationToken)
    {
        var query = new GetOrderCancellableStatusesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetVehicleAssignmentStatuses(CancellationToken cancellationToken)
    {
        var query = new GetVehicleAssignmentStatusesQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.OrderManagement.ChangeStatus, Permissions.Order.DraftOrderManagement.View, Permissions.Order.DraftOrderManagement.ChangeStatus, Permissions.Order.SalesInvoiceManagement.View, Permissions.Order.SalesInvoiceManagement.ChangeStatus)]
    public async Task<IActionResult> GetVehicleAssignmentRequirements(int id, [FromQuery] string targetStatusId, CancellationToken cancellationToken)
    {
        var query = new GetVehicleAssignmentRequirementsQuery { Id = id, TargetStatusId = targetStatusId };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = SaleOrders.GetById)]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.DraftOrderManagement.View, Permissions.Order.SalesInvoiceManagement.View)]
    public async Task<IActionResult> GetOutputById(int id, CancellationToken cancellationToken)
    {
        var query = new GetOutputByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.View, Permissions.Order.DraftOrderManagement.View, Permissions.Order.SalesInvoiceManagement.View)]
    public async Task<IActionResult> GetReturnableOutputById(int id, CancellationToken cancellationToken)
    {
        var query = new GetReturnableOutputByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.Create, Permissions.Order.DraftOrderManagement.Create, Permissions.Order.SalesInvoiceManagement.Create)]
    public async Task<IActionResult> CreateOutputForAdmin([FromBody] CreateOutputByManagerCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<CreateOutputByManagerCommand>() with
        {
            CurrentUserId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, SaleOrders.GetById, new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateOutput([FromBody] CreateOutputCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<CreateOutputCommand>() with
        {
            BuyerId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, SaleOrders.GetById, new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateOutputForManager(int id, [FromBody] UpdateOutputCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<UpdateOutputCommand>() with
        {
            Id = id,
            CurrentUserId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> CancelMyOrder(int id, CancellationToken cancellationToken)
    {
        var command = new CancelOrderByBuyerCommand { Id = id, CurrentUserId = currentUserContext.GetUserId() };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.Edit, Permissions.Order.DraftOrderManagement.Edit, Permissions.Order.SalesInvoiceManagement.Edit)]
    public async Task<IActionResult> UpdateOutput(int id, [FromBody] UpdateOutputForManagerCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = request.Adapt<UpdateOutputForManagerCommand>() with
        {
            Id = id,
            CurrentUserId = currentUserId
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.ChangeStatus, Permissions.Order.DraftOrderManagement.ChangeStatus, Permissions.Order.SalesInvoiceManagement.ChangeStatus)]
    public async Task<IActionResult> UpdateOutputStatus([FromQuery] int id, [FromQuery] short status, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] UpdateOutputStatusCommand? request, CancellationToken cancellationToken)
    {
        var statusText = EN_Order_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status}' không hợp lệ.", "status")));
        }
        var command = (request ?? new UpdateOutputStatusCommand()) with
        {
            Id = id,
            StatusId = statusText,
            CurrentUserId = currentUserContext.GetUserId()
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.ChangeStatus, Permissions.Order.DraftOrderManagement.ChangeStatus, Permissions.Order.SalesInvoiceManagement.ChangeStatus)]
    public async Task<IActionResult> UpdateManyOutputStatus([FromQuery] short status, [FromBody] UpdateManyOutputStatusCommand request, CancellationToken cancellationToken)
    {
        var statusText = EN_Order_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status}' không hợp lệ.", "status")));
        }
        var command = request.Adapt<UpdateManyOutputStatusCommand>() with { StatusId = statusText };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteOutput(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteOutputCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteManyOutputs([FromBody] DeleteManyOutputsCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManyOutputsCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> RestoreOutput(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreOutputCommand() { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> RestoreManyOutputs([FromBody] RestoreManyOutputsCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManyOutputsCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateCompanyInvoice(int id, [FromBody] UpdateOutputCompanyInvoiceCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken);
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
        var result = await mediator.Send(query, cancellationToken);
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
