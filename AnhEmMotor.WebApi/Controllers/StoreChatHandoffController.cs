using Application.Common.Models;
using Application.Features.StoreChat.Commands.DeleteStoreChatSession;
using Application.Features.StoreChat.Commands.ReleaseStoreChatSession;
using Application.Features.StoreChat.Queries.GetProductVariantsForStaff;
using Application.Features.StoreChat.Queries.GetStoreChatFullHistoryForStaff;
using Application.Features.StoreChat.Queries.GetStoreChatSessionsForStaff;
using Application.Features.StoreChat.Queries.SearchProductsForStaff;
using Domain.Constants;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using WebAPI.Controllers.Base;
using WebAPI.Hubs;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class StoreChatHandoffController(ISender sender, IHubContext<StoreChatHub> hubContext) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.View)]
    public async Task<IActionResult> GetSessions(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStoreChatSessionsForStaffQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.View)]
    public async Task<IActionResult> GetFullHistory(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStoreChatFullHistoryForStaffQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.StoreChatManagement.Claim)]
    public async Task<IActionResult> Release(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ReleaseStoreChatSessionCommand(id), cancellationToken);
        if (result.IsSuccess)
        {
            await hubContext.Clients
                .Group(id.ToString())
                .SendAsync("ModeChanged", new StoreChatModeChangedPayload(StoreChatMode.Ai, null), cancellationToken);
            await hubContext.Clients
                .Group(StoreChatHub.StaffGroupName)
                .SendAsync("SessionUpdated", id, cancellationToken);
        }
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Marketing.StoreChatManagement.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteStoreChatSessionCommand(id), cancellationToken);
        if (result.IsSuccess)
        {
            await hubContext.Clients
                .Group(StoreChatHub.StaffGroupName)
                .SendAsync("SessionUpdated", id, cancellationToken);
        }
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.Claim)]
    public async Task<IActionResult> SearchProducts([FromQuery] string? keyword, [FromQuery] int limit, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new SearchProductsForStaffQuery(keyword, limit == 0 ? 10 : limit), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.Claim)]
    public async Task<IActionResult> GetProductVariants(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductVariantsForStaffQuery(id), cancellationToken);
        return HandleResult(result);
    }
}
