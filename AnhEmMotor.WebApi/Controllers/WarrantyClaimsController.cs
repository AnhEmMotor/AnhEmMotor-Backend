using Application.ApiContracts.Admin.Workshop.Responses;
using Application.Common.Models;
using Application.Features.WarrantyClaims.Commands;
using Application.Features.WarrantyClaims.Queries;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class WarrantyClaimsController(ISender sender) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieve, [FromQuery] short? status, CancellationToken cancellationToken)
    {
        if (status.HasValue)
        {
            sieve.Filters = string.IsNullOrWhiteSpace(sieve.Filters)
                ? $"Status=={status.Value}"
                : $"{sieve.Filters},Status=={status.Value}";
        }
        var result = await sender.Send(new GetWarrantyClaimsListQuery { Sieve = sieve }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetDetail(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarrantyClaimDetailQuery { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetHistoryByVehicle(int vehicleId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarrantyHistoryQuery(vehicleId), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Create)]
    public async Task<IActionResult> Create([FromBody] CreateWarrantyClaimCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        if (!result.IsSuccess)
            return HandleResult(result);
        return CreatedAtAction("GetDetail", new { id = result.Value, version = "1.0" }, result.Value);
    }

    [HttpDelete]
    [HasPermission(Permissions.Factory.RepairOrderManagement.AssignTechnician)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteWarrantyClaimCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Factory.RepairOrderManagement.AssignTechnician)]
    public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] UpdateWarrantyClaimCommand? command, CancellationToken cancellationToken)
    {
        var merged = (command ?? new UpdateWarrantyClaimCommand(id)) with { Id = id, Status = status };
        var result = await sender.Send(merged, cancellationToken);
        return HandleResult(result);
    }
}
