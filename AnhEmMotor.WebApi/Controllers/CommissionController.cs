using Application.ApiContracts.HR.Responses;
using Application.Features.HR.Commands.ApprovePayroll;
using Application.Features.HR.Queries.GetCommissionRecords;
using Application.Features.HR.Queries.GetPayrollSummary;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class CommissionController(ISender mediator) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetRecords(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommissionRecordsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.PayrollManagement.View, Permissions.Accountant.PayrollManagement.View)]
    public async Task<IActionResult> GetPayrollSummary([FromQuery] int month, [FromQuery] int year, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPayrollSummaryQuery(month, year), ct);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Admin.PayrollManagement.Approve, Permissions.Accountant.PayrollManagement.Approve)]
    public async Task<IActionResult> ApprovePayroll([FromBody] ApprovePayrollCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return HandleResult(result);
    }

    [HttpGet("/Payroll/GetSummary")]
    [RequiresAnyPermissions(Permissions.Admin.PayrollManagement.View, Permissions.Accountant.PayrollManagement.View)]
    public async Task<IActionResult> GetSummary([FromQuery] int month, [FromQuery] int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPayrollSummaryQuery(month, year), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("/Payroll/Approve")]
    [RequiresAnyPermissions(Permissions.Admin.PayrollManagement.Configure, Permissions.Accountant.PayrollManagement.Configure)]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApprovePayrollCommand(id, DateTime.UtcNow.Month, DateTime.UtcNow.Year), cancellationToken);
        return HandleResult(result);
    }
}
