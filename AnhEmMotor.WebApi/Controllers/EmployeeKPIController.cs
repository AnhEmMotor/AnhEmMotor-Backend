using Application.Common.Models;
using Application.Features.HR.Commands.CreateEmployeeKpi;
using Application.Features.HR.Commands.DeleteEmployeeKpi;
using Application.Features.HR.Commands.UpdateEmployeeKpi;
using Application.Features.HR.Queries.GetEmployeeKPIs;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class EmployeeKPIController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.View, Permissions.Accountant.EmployeeManagement.View)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEmployeeKPIsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Create)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeKpiCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeKpiCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Delete)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteEmployeeKpiCommand(id), cancellationToken);
        return HandleResult(result);
    }
}
