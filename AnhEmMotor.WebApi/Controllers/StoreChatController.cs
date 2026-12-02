using Application.Common.Models;
using Application.Features.StoreChat.Commands.CreateOrRestoreStoreChatSession;
using Application.Features.StoreChat.Commands.LinkStoreChatSessionToCustomer;
using Application.Features.StoreChat.Commands.RequestHandoff;
using Application.Features.StoreChat.Commands.SetStoreChatContactInfo;
using Application.Features.StoreChat.Queries.GetStoreChatHistory;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using WebAPI.Controllers.Base;
using WebAPI.Hubs;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class StoreChatController(ISender sender, IHubContext<StoreChatHub> hubContext) : ApiController
{
    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting("store_chat_session_creation")]
    public async Task<IActionResult> CreateOrRestoreSession(CreateOrRestoreStoreChatSessionCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStoreChatHistoryQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> LinkToCustomer(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LinkStoreChatSessionToCustomerCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> RequestHandoff(Guid id, [FromBody] RequestHandoffRequest request, CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(
                new RequestHandoffCommand(id, request.ContactName, request.ContactPhone, "Customer"),
                cancellationToken);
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
    public async Task<IActionResult> SetContactInfo(Guid id, [FromBody] SetContactInfoRequest request, CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new SetStoreChatContactInfoCommand(id, request.ContactName, request.ContactPhone), cancellationToken);
        return HandleResult(result);
    }
}

public record RequestHandoffRequest(string? ContactName, string? ContactPhone);

public record SetContactInfoRequest(string ContactName, string ContactPhone);
