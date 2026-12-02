using Application.ApiContracts.Admin.Warranty;
using Application.Common.Models;
using Application.Features.WarrantyTerms.Commands.CreateWarrantyTerm;
using Application.Features.WarrantyTerms.Commands.DeleteWarrantyTerm;
using Application.Features.WarrantyTerms.Commands.UpdateWarrantyTerm;
using Application.Features.WarrantyTerms.Queries.GetWarrantyTermById;
using Application.Features.WarrantyTerms.Queries.GetWarrantyTermsList;
using Application.Features.WarrantyTerms.Queries.GetWarrantyTermStatistics;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class WarrantyTermsController(ISender sender) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieve, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarrantyTermsListQuery { SieveModel = sieve }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetDetail(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarrantyTermByIdQuery { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetStatistics(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetWarrantyTermStatisticsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Create)]
    public async Task<IActionResult> Create([FromBody] CreateWarrantyTermCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        if (!result.IsSuccess)
            return HandleResult(result);
        return CreatedAtAction("GetDetail", new { id = result.Value, version = "1.0" }, result.Value);
    }

    [HttpPut]
    [HasPermission(Permissions.Factory.RepairOrderManagement.AssignTechnician)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateWarrantyTermCommand command, CancellationToken cancellationToken)
    {
        var merged = command with { Id = id };
        var result = await sender.Send(merged, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Factory.RepairOrderManagement.AssignTechnician)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteWarrantyTermCommand(id), cancellationToken);
        return HandleResult(result);
    }
}
