using Application.ApiContracts.HR.Responses;
using Application.Features.HR.Commands.ApprovePayroll;
using Application.Features.HR.Queries.GetCommissionRecords;
using Application.Features.HR.Queries.GetPayrollSummary;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Linq;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class CommissionController(ISender mediator) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetRecordsAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionRecordsQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.PayrollManagement.View, Permissions.Accountant.PayrollManagement.View)]
    [ProducesResponseType(typeof(List<PayrollResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPayrollSummaryAsync(
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetPayrollSummaryQuery(month, year), ct).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Admin.PayrollManagement.Approve,
        Permissions.Accountant.PayrollManagement.Approve)]
    public async Task<IActionResult> ApprovePayrollAsync([FromBody] ApprovePayrollCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct).ConfigureAwait(false);
        return HandleResult(result);
    }
}
