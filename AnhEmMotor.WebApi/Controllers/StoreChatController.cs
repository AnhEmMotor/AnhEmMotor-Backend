using Application.Common.Models;
using Application.Features.StoreChat.Commands.CreateOrRestoreStoreChatSession;
using Application.Features.StoreChat.Commands.LinkStoreChatSessionToCustomer;
using Application.Features.StoreChat.Commands.RequestHandoff;
using Application.Features.StoreChat.Commands.SetStoreChatContactInfo;
using Application.Features.StoreChat.Queries.GetStoreChatHistory;
using Asp.Versioning;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;
using WebAPI.Hubs;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class StoreChatController(ISender sender, IHubContext<StoreChatHub> hubContext) : ApiController
{
    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting("store_chat_session_creation")]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrRestoreSessionAsync(
        CreateOrRestoreStoreChatSessionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHistoryAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStoreChatHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LinkToCustomerAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LinkStoreChatSessionToCustomerCommand(id), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RequestHandoffAsync(
        Guid id,
        [FromBody] RequestHandoffRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(
                new RequestHandoffCommand(id, request.ContactName, request.ContactPhone, "Customer"),
                cancellationToken)
            .ConfigureAwait(false);
        if (result.IsSuccess)
        {
            await hubContext.Clients
                .Group(id.ToString())
                .SendAsync(
                    "ModeChanged",
                    new StoreChatModeChangedPayload(StoreChatMode.Waiting, null),
                    cancellationToken);
            await hubContext.Clients
                .Group(StoreChatHub.StaffGroupName)
                .SendAsync("SessionUpdated", id, cancellationToken);
        }
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetContactInfoAsync(
        Guid id,
        [FromBody] SetContactInfoRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new SetStoreChatContactInfoCommand(id, request.ContactName, request.ContactPhone), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }
}

public record RequestHandoffRequest(string? ContactName, string? ContactPhone);

public record SetContactInfoRequest(string ContactName, string ContactPhone);
