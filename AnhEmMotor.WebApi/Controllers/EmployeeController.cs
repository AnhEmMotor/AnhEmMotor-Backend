using Application.ApiContracts.HR.Responses;
using Application.Features.HR.Commands.CreateEmployee;
using Application.Features.HR.Commands.DeleteEmployee;
using Application.Features.HR.Commands.UpdateEmployee;
using Application.Features.HR.Queries.GetEmployeeById;
using Application.Features.HR.Queries.GetEmployees;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class EmployeeController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.View, Permissions.Accountant.EmployeeManagement.View)]
    public async Task<IActionResult> GetEmployees(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEmployeesQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.View, Permissions.Accountant.EmployeeManagement.View)]
    public async Task<IActionResult> GetEmployeeById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEmployeeByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Create, Permissions.Accountant.EmployeeManagement.Create)]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Edit, Permissions.Accountant.EmployeeManagement.Edit)]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateEmployeeCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Delete, Permissions.Accountant.EmployeeManagement.Delete)]
    public async Task<IActionResult> DeleteEmployee(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteEmployeeCommand(id), cancellationToken);
        return HandleResult(result);
    }
}

