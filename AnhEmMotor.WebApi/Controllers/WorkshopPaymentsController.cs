using Application.ApiContracts.Admin.Workshop.Responses;
using Application.Common.Models;
using Application.Features.WorkshopPayments.Queries;
using Application.Features.WorkshopPayments.Queries.GetWorkshopPaymentStatistics;
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class WorkshopPaymentsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    [ProducesResponseType(typeof(PagedResult<WorkshopPaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListAsync(
        [FromQuery] SieveModel sieveModel,
        [FromQuery] string? sourceType,
        [FromQuery] string? paymentStatus,
        [FromQuery] string? paymentMethod,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = new GetWorkshopPaymentsListQuery
        {
            Sieve = sieveModel,
            SourceType = sourceType,
            PaymentStatus = paymentStatus,
            PaymentMethod = paymentMethod,
            Search = search
        };
        var result = await mediator.Send(query, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    [ProducesResponseType(typeof(WorkshopPaymentStatisticsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatisticsAsync(CancellationToken cancellationToken)
    {
        var query = new GetWorkshopPaymentStatisticsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    [ProducesResponseType(typeof(WorkshopPaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetailAsync(int id, CancellationToken cancellationToken)
    {
        var query = new GetWorkshopPaymentDetailQuery { Id = id };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Create)]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] Application.Features.WorkshopPayments.Commands.CreateWorkshopPaymentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Factory.RepairOrderManagement.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateAsync(
        int id,
        [FromBody] Application.Features.WorkshopPayments.Commands.UpdateWorkshopPaymentCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new ErrorResponse("ID không khớp."));
        }
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
