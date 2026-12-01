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
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class UserManagerController(IMediator mediator) : ApiController
{
    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.Create)]
    [ProducesResponseType(typeof(UserDTOForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUserAsync(
        [FromBody] CreateUserByManagerCommand model,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(model, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.UserManagement.View)]
    [ProducesResponseType(typeof(PagedResult<UserDTOForManagerResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsersAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Order.OrderManagement.Edit,
        Permissions.Order.OrderManagement.Create,
        Permissions.Admin.UserManagement.View)]
    [ProducesResponseType(typeof(PagedResult<UserDTOForOutputResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsersForOutputAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersListForOutputQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Admin.UserManagement.View)]
    [ProducesResponseType(typeof(UserDTOForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUserByIdQuery() { UserId = userId }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    [ProducesResponseType(typeof(UserDTOForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateUserAsync(
        Guid userId,
        [FromBody] UpdateUserCommand model,
        CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.ChangePassword)]
    [ProducesResponseType(typeof(ChangePasswordByManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePasswordAsync(
        Guid userId,
        [FromBody] ChangePasswordByManagerCommand model,
        CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AssignRoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [HasPermission(Permissions.Admin.UserManagement.AssignRoles)]
    public async Task<IActionResult> AssignRolesAsync(
        Guid userId,
        [FromBody] AssignRolesCommand model,
        CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    [ProducesResponseType(typeof(ChangeStatusUserByManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeUserStatusAsync(
        Guid userId,
        [FromBody] ChangeUserStatusCommand model,
        CancellationToken cancellationToken)
    {
        var modelToSend = model with { UserId = userId };
        var result = await mediator.Send(modelToSend, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [ProducesResponseType(typeof(ChangeStatusMultiUserByManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    public async Task<IActionResult> ChangeMultipleUsersStatusAsync(
        [FromBody] ChangeMultipleUsersStatusCommand model,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ChangeMultipleUsersStatusCommand()
            {
                Status = model.Status,
                UserIds = model.UserIds,
                CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Admin.UserManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUserId = string.IsNullOrEmpty(currentUserIdStr) ? Guid.Empty : Guid.Parse(currentUserIdStr);
        var command = new DeleteUserByManagerCommand(userId, currentUserId);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.Edit)]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AdminUploadAvatarAsync(
        Guid userId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadAvatarForAdminCommand
        {
            UserId = userId,
            FileContent = file.OpenReadStream(),
            FileName = file.FileName
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
