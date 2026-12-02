using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.ChatTools.Common;
using Application.Features.ChatTools.Queries.GetProductDetailForChat;
using Application.Features.ChatTools.Queries.GetProductPriceListForChat;
using Application.Features.ChatTools.Queries.GetProductStockForChat;
using Application.Features.ChatTools.Queries.ListBrandsForChat;
using Application.Features.ChatTools.Queries.SearchProductsForChat;
using Application.Features.StoreChat.Commands.RequestHandoff;
using Application.Models.Request;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using WebAPI.Attributes;
using WebAPI.Controllers.Base;
using WebAPI.Hubs;

namespace WebAPI.Controllers;

[Route("[controller]/[action]")]
[AllowAnonymous]
[LocalhostOnly]
[DisableRateLimiting]
public class PublicChatToolsController(ISender sender, IServerDateProvider dateProvider, IHubContext<StoreChatHub> hubContext) : ApiController
{
    [HttpPost]
    public async Task<IActionResult> SearchProducts([FromBody] SearchProductsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new SearchProductsForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> GetProductDetail([FromBody] GetProductDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetProductDetailForChatQuery { ProductId = request.ProductId },
            cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> GetProductStock([FromBody] GetProductStockForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetProductStockForChatQuery { ProductId = request.ProductId, Limit = request.Limit },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return HandleResult(Result<ChatToolEnvelope<ChatProductStockPublicDto>>.Failure(result.Errors));
        }
        var envelope = result.Value;
        var publicEnvelope = new ChatToolEnvelope<ChatProductStockPublicDto>(
            envelope.Items.Select(ChatProductStockPublicDto.FromInternal).ToList(),
            envelope.TotalCount,
            envelope.Truncated,
            envelope.AsOf,
            envelope.Timezone,
            envelope.Source,
            envelope.FiltersApplied,
            envelope.Definition,
            null,
            envelope.Warnings);
        return HandleResult(Result<ChatToolEnvelope<ChatProductStockPublicDto>>.Success(publicEnvelope));
    }

    [HttpPost]
    public async Task<IActionResult> GetProductPriceList([FromBody] GetProductPriceListForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetProductPriceListForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> ListBrands([FromBody] ListBrandsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ListBrandsForChatQuery { Limit = request.Limit }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("/StoreChatEscalationTool/Escalate")]
    public async Task<IActionResult> Escalate([FromBody] EscalateToStaffForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RequestHandoffCommand(request.SessionId, null, null, "Ai"), cancellationToken);
        if (!result.IsSuccess)
        {
            return HandleResult(Result<ChatToolEnvelope<EscalateToStaffResultDto>>.Failure(result.Errors));
        }
        await hubContext.Clients
            .Group(request.SessionId.ToString())
            .SendAsync("ModeChanged", new StoreChatModeChangedPayload(StoreChatMode.Waiting, null), cancellationToken);
        if (result.Value.SystemMessage != null)
        {
            await hubContext.Clients
                .Group(request.SessionId.ToString())
                .SendAsync("ReceiveMessage", result.Value.SystemMessage, cancellationToken);
        }
        await hubContext.Clients
            .Group(StoreChatHub.StaffGroupName)
            .SendAsync("SessionUpdated", request.SessionId, cancellationToken);
        var meta = new ChatToolEnvelopeMeta(
            dateProvider.VietnamNow,
            "RequestHandoffCommand",
            new Dictionary<string, string>(),
            null,
            null);
        var envelope = ChatToolEnvelope<EscalateToStaffResultDto>.WrapSingle(new EscalateToStaffResultDto(true), meta);
        return HandleResult(Result<ChatToolEnvelope<EscalateToStaffResultDto>>.Success(envelope));
    }
}

public record EscalateToStaffForChatRequest(Guid SessionId);

public record EscalateToStaffResultDto(bool Escalated);
