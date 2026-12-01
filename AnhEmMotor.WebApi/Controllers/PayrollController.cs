using Application.ApiContracts.HR.Responses;
using Application.Common.Models;
using Application.Features.HR.Commands.ApprovePayroll;
using Application.Features.HR.Queries.GetPayrollSummary;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class PayrollController(ISender mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.PayrollManagement.View, Permissions.Accountant.PayrollManagement.View)]
    [ProducesResponseType(typeof(List<PayrollResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPayrollSummaryQuery(month, year), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Admin.PayrollManagement.Configure,
        Permissions.Accountant.PayrollManagement.Configure)]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ApprovePayrollCommand(id, DateTime.UtcNow.Month, DateTime.UtcNow.Year),
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }
}
