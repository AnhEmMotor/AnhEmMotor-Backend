using Application.ApiContracts.User.Responses;
using Application.ApiContracts.UserManager.Responses;
using Application.Common.Models;
using Application.Features.Loyalty.Queries.GetLoyaltyMembers;
using Application.Features.Notifications.Queries.GetNotificationStream;
using Application.Features.Users.Commands.ChangePassword;
using Application.Features.Users.Commands.DeleteCurrentUserAccount;
using Application.Features.Users.Commands.RestoreUserAccount;
using Application.Features.Users.Commands.UpdateCurrentUser;
using Application.Features.Users.Commands.UploadAvatarCurrentUser;
using Application.Features.Users.Queries.GetCurrentUser;
using Application.Features.Users.Queries.GetGenderOptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class UserController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        bool isSse = Request.Headers.Accept.ToString().Contains("text/event-stream");
        if (isSse)
        {
            var stream = await mediator.Send(new GetCurrentUserStreamQuery(), cancellationToken);
            return HandleSseResult(stream);
        } else
        {
            var result = await mediator.Send(new GetCurrentUserQuery(), cancellationToken);
            return HandleResult(result);
        }
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateCurrentUserCommand model, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(model, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ChangePasswordCurrentUser([FromBody] ChangePasswordCommand model, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(model, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> DeleteCurrentUserAccount(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteCurrentUserAccountCommand(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> RestoreUserAccount(Guid userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RestoreUserAccountCommand() { UserId = userId }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> UploadAvatar(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadAvatarCurrentUserCommand
        {
            FileContent = file.OpenReadStream(),
            FileName = file.FileName
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetGenderOptions(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGenderOptionsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/Loyalty/GetMembers")]
    [Authorize]
    public async Task<IActionResult> GetLoyaltyMembers([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLoyaltyMembersQuery { SieveModel = sieveModel }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/Notification/GetNotificationStream")]
    [Authorize]
    public async Task<IActionResult> GetNotificationStream(CancellationToken cancellationToken)
    {
        var stream = await mediator.Send(new GetNotificationStreamQuery(), cancellationToken);
        return HandleSseResult(stream);
    }
}
