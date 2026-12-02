using Application.ApiContracts.Option.Responses;
using Application.Common.Models;
using Application.Features.Options.Queries.GetOptionsList;
using Application.Features.OptionValues.Commands.CreateOptionValue;
using Application.Features.OptionValues.Commands.DeleteOptionValue;
using Application.Features.OptionValues.Commands.UpdateOptionValue;
using Application.Features.PredefinedOptions.Queries.GetPredefinedOptionsList;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class OptionController(ISender sender) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetOptions(CancellationToken cancellationToken)
    {
        var query = new GetOptionsListQuery();
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create, Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> GetAllOptions(CancellationToken cancellationToken)
    {
        var query = new GetOptionsListQuery();
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create, Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> GetPredefinedOptions(CancellationToken cancellationToken)
    {
        var query = new GetPredefinedOptionsListQuery();
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> CreateOptionValue([FromBody] CreateOptionValueCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> UpdateOptionValue(int id, [FromBody] UpdateOptionValueCommand request, CancellationToken cancellationToken)
    {
        var command = request with { Id = id };
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> DeleteOptionValue(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteOptionValueCommand(id), cancellationToken);
        return HandleResult(result);
    }
}
