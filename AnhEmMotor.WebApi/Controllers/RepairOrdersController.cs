using Application.ApiContracts.Admin.Workshop.Responses;
using Application.Common.Models;
using Application.Features.RepairOrders.Commands;
using Application.Features.RepairOrders.Queries;
using Domain.Constants;
using Domain.Constants.Permission;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class RepairOrdersController(ISender sender) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieve, [FromQuery] DataFetchMode mode, CancellationToken cancellationToken)
    {
        var query = new GetRepairOrdersListQuery { Sieve = sieve, Mode = mode };
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetDetail(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRepairOrderDetailQuery { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.StartRepair)]
    public async Task<IActionResult> Create([FromBody] CreateRepairOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        if (!result.IsSuccess)
            return HandleResult(result);
        return CreatedAtAction("GetDetail", new { id = result.Value, version = "1.0" }, result.Value);
    }

    [HttpPut]
    [HasPermission(Permissions.Factory.RepairOrderManagement.AssignTechnician)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRepairOrderCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Factory.RepairOrderManagement.AssignTechnician)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteRepairOrderCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.StartRepair)]
    public async Task<IActionResult> IssueParts([FromBody] IssuePartsCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Complete)]
    public async Task<IActionResult> Complete([FromBody] CompleteRepairOrderCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
