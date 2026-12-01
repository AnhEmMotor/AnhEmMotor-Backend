using Application.Features.HR.Commands.CreateCommissionPolicy;
using Application.Features.HR.Commands.DeleteCommissionPolicy;
using Application.Features.HR.Commands.UpdateCommissionPolicy;
using Application.Features.HR.Queries.GetCommissionPolicies;
using Application.Features.HR.Queries.GetCommissionPolicyAuditLogs;
using Application.Features.HR.Queries.GetCommissionPolicyById;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class CommissionPolicyController(ISender mediator) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetPoliciesAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionPoliciesQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetPolicyByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionPolicyByIdQuery(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePolicyAsync(
        [FromBody] CreateCommissionPolicyCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdatePolicyAsync(
        int id,
        [FromBody] UpdateCommissionPolicyCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLogsAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionPolicyAuditLogsQuery(id), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> DeletePolicyAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteCommissionPolicyCommand(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
