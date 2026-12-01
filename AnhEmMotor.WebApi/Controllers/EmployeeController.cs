using Application.ApiContracts.HR.Responses;
using Application.Features.HR.Commands.CreateEmployee;
using Application.Features.HR.Commands.DeleteEmployee;
using Application.Features.HR.Commands.UpdateEmployee;
using Application.Features.HR.Queries.GetEmployeeById;
using Application.Features.HR.Queries.GetEmployees;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class EmployeeController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.View, Permissions.Accountant.EmployeeManagement.View)]
    [ProducesResponseType(typeof(List<EmployeeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEmployeesAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEmployeesQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.View, Permissions.Accountant.EmployeeManagement.View)]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEmployeeByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEmployeeByIdQuery(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Admin.EmployeeManagement.Create,
        Permissions.Accountant.EmployeeManagement.Create)]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateEmployeeAsync(
        [FromBody] CreateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Admin.EmployeeManagement.Edit, Permissions.Accountant.EmployeeManagement.Edit)]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateEmployeeAsync(
        int id,
        [FromBody] UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateEmployeeCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(
        Permissions.Admin.EmployeeManagement.Delete,
        Permissions.Accountant.EmployeeManagement.Delete)]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteEmployeeCommand(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}

