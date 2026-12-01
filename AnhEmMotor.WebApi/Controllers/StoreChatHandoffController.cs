using Application.Common.Models;
using Application.Features.StoreChat.Commands.DeleteStoreChatSession;
using Application.Features.StoreChat.Commands.ReleaseStoreChatSession;
using Application.Features.StoreChat.Queries.GetProductVariantsForStaff;
using Application.Features.StoreChat.Queries.GetStoreChatFullHistoryForStaff;
using Application.Features.StoreChat.Queries.GetStoreChatSessionsForStaff;
using Application.Features.StoreChat.Queries.SearchProductsForStaff;
using Asp.Versioning;
using Domain.Constants;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;
using WebAPI.Hubs;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class StoreChatHandoffController(ISender sender, IHubContext<StoreChatHub> hubContext) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.View)]
    public async Task<IActionResult> GetSessionsAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStoreChatSessionsForStaffQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.View)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFullHistoryAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetStoreChatFullHistoryForStaffQuery(id), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.StoreChatManagement.Claim)]
    public async Task<IActionResult> ReleaseAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ReleaseStoreChatSessionCommand(id), cancellationToken).ConfigureAwait(false);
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
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteStoreChatSessionCommand(id), cancellationToken).ConfigureAwait(false);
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
    public async Task<IActionResult> SearchProductsAsync(
        [FromQuery] string? keyword,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new SearchProductsForStaffQuery(keyword, limit == 0 ? 10 : limit),
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.StoreChatManagement.Claim)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductVariantsAsync(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductVariantsForStaffQuery(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
