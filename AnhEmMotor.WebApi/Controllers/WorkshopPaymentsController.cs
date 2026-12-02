using Application.ApiContracts.Admin.Workshop.Responses;
using Application.Common.Models;
using Application.Features.WorkshopPayments.Queries;
using Application.Features.WorkshopPayments.Queries.GetWorkshopPaymentStatistics;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class WorkshopPaymentsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieveModel, [FromQuery] string? sourceType, [FromQuery] string? paymentStatus, [FromQuery] string? paymentMethod, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var query = new GetWorkshopPaymentsListQuery
        {
            Sieve = sieveModel,
            SourceType = sourceType,
            PaymentStatus = paymentStatus,
            PaymentMethod = paymentMethod,
            Search = search
        };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetStatistics(CancellationToken cancellationToken)
    {
        var query = new GetWorkshopPaymentStatisticsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetDetail(int id, CancellationToken cancellationToken)
    {
        var query = new GetWorkshopPaymentDetailQuery { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Create)]
    public async Task<IActionResult> Create([FromBody] Application.Features.WorkshopPayments.Commands.CreateWorkshopPaymentCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Create)]
    public async Task<IActionResult> Update(int id, [FromBody] Application.Features.WorkshopPayments.Commands.UpdateWorkshopPaymentCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new ErrorResponse("ID không khớp."));
        }
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
