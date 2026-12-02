using Application.Features.HR.Commands.CreateCommissionPolicy;
using Application.Features.HR.Commands.DeleteCommissionPolicy;
using Application.Features.HR.Commands.UpdateCommissionPolicy;
using Application.Features.HR.Queries.GetCommissionPolicies;
using Application.Features.HR.Queries.GetCommissionPolicyAuditLogs;
using Application.Features.HR.Queries.GetCommissionPolicyById;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class CommissionPolicyController(ISender mediator) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetPolicies(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionPoliciesQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetPolicyById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionPolicyByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePolicy([FromBody] CreateCommissionPolicyCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdatePolicy(int id, [FromBody] UpdateCommissionPolicyCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLogs(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionPolicyAuditLogsQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    public async Task<IActionResult> DeletePolicy(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteCommissionPolicyCommand(id), cancellationToken);
        return HandleResult(result);
    }
}
