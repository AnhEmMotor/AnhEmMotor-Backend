using Application.ApiContracts.Customer.Responses;
using Application.ApiContracts.Leads.Responses;
using Application.Features.Customer.Queries.GetCustomerProfile360;
using Application.Features.Leads.Commands.AddLeadActivity;
using Application.Features.Leads.Commands.AssignLead;
using Application.Features.Leads.Commands.CreateLead;
using Application.Features.Leads.Commands.DeleteLead;
using Application.Features.Leads.Commands.ResetLeads;
using Application.Features.Leads.Commands.SyncLeadsToUsers;
using Application.Features.Leads.Commands.UpdateLead;
using Application.Features.Leads.Queries.GetLeadById;
using Application.Features.Leads.Queries.GetLeadPipeline;
using Application.Features.Leads.Queries.GetLeads;
using Asp.Versioning;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class LeadController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(List<LeadResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLeadsAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeadsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateLeadAsync(
        [FromBody] CreateLeadCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(LeadResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLeadByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeadByIdQuery(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(CustomerProfile360Response), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfile360Async(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomerProfile360Query(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(List<LeadPipelineGroupResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPipelineAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeadPipelineQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [Authorize]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateLeadAsync(
        int id,
        [FromBody] UpdateLeadCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateLeadCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddActivityAsync(
        int id,
        [FromBody] AddLeadActivityCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<AddLeadActivityCommand>() with { LeadId = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    public record AssignLeadRequest(Guid? UserId);

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> AssignLeadAsync(
        int id,
        [FromBody] AssignLeadRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignLeadCommand(id, request.UserId), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetLeadsAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResetLeadsCommand(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteLeadAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteLeadCommand(id), cancellationToken).ConfigureAwait(false);
        return result.IsSuccess ? NoContent() : HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> ResetLeadsInternalAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResetLeadsCommand(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> SyncLeadsToUsersAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncLeadsToUsersCommand(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
