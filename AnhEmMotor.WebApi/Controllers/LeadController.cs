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
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class LeadController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetLeads(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeadsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateLead([FromBody] CreateLeadCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetLeadById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeadByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetProfile360(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomerProfile360Query(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetPipeline(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeadPipelineQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateLead(int id, [FromBody] UpdateLeadCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateLeadCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddActivity(int id, [FromBody] AddLeadActivityCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<AddLeadActivityCommand>() with { LeadId = id };
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    public record AssignLeadRequest(Guid? UserId);

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AssignLead(int id, [FromBody] AssignLeadRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignLeadCommand(id, request.UserId), cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> ResetLeads(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResetLeadsCommand(), cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteLead(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteLeadCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> ResetLeadsInternal(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResetLeadsCommand(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> SyncLeadsToUsers(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncLeadsToUsersCommand(), cancellationToken);
        return HandleResult(result);
    }
}
