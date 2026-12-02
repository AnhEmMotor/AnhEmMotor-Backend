using Application.ApiContracts.UserManager.Responses;
using Application.Common.Models;
using Application.Features.UserManager.Commands.AssignRoles;
using Application.Features.UserManager.Commands.ChangeMultipleUsersStatus;
using Application.Features.UserManager.Commands.ChangePasswordByManager;
using Application.Features.UserManager.Commands.ChangeUserStatus;
using Application.Features.UserManager.Commands.CreateUserByManager;
using Application.Features.UserManager.Commands.DeleteUserByManager;
using Application.Features.UserManager.Commands.UpdateUser;
using Application.Features.UserManager.Commands.UploadAvatarForAdmin;
using Application.Features.UserManager.Queries.GetUserById;
using Application.Features.UserManager.Queries.GetUsersList;
using Application.Features.UserManager.Queries.GetUsersListForOutput;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using System.Security.Claims;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class UserManagerController(IMediator mediator) : ApiController
{
    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.Create)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserByManagerCommand model, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(model, cancellationToken);
        return HandleCreated(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.UserManagement.View)]
    public async Task<IActionResult> GetAllUsers([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetUsersListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.Edit, Permissions.Order.OrderManagement.Create, Permissions.Admin.UserManagement.View)]
    public async Task<IActionResult> GetAllUsersForOutput([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetUsersListForOutputQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Admin.UserManagement.View)]
    public async Task<IActionResult> GetUserById(Guid userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUserByIdQuery() { UserId = userId }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    public async Task<IActionResult> UpdateUser(Guid userId, [FromBody] UpdateUserCommand model, CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.ChangePassword)]
    public async Task<IActionResult> ChangePassword(Guid userId, [FromBody] ChangePasswordByManagerCommand model, CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.AssignRoles)]
    public async Task<IActionResult> AssignRoles(Guid userId, [FromBody] AssignRolesCommand model, CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    public async Task<IActionResult> ChangeUserStatus(Guid userId, [FromBody] ChangeUserStatusCommand model, CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    public async Task<IActionResult> ChangeMultipleUsersStatus([FromBody] ChangeMultipleUsersStatusCommand model, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ChangeMultipleUsersStatusCommand()
            {
                Status = model.Status,
                UserIds = model.UserIds,
                CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            },
            cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Admin.UserManagement.Delete)]
    public async Task<IActionResult> DeleteUser(Guid userId, CancellationToken cancellationToken)
    {
        var currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUserId = string.IsNullOrEmpty(currentUserIdStr) ? Guid.Empty : Guid.Parse(currentUserIdStr);
        var command = new DeleteUserByManagerCommand(userId, currentUserId);
        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    public async Task<IActionResult> AdminUploadAvatar(Guid userId, IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadAvatarForAdminCommand
        {
            UserId = userId,
            FileContent = file.OpenReadStream(),
            FileName = file.FileName
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
