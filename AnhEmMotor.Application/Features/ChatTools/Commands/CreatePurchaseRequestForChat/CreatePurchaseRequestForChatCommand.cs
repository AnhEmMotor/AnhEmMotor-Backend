using Application.Common.Models;
using Application.Features.ChatTools.Common;
using MediatR;

namespace Application.Features.ChatTools.Commands.CreatePurchaseRequestForChat;

public sealed record ChatCreatePurchaseRequestItemInput
{
    public int ProductVariantId { get; init; }

    public int Quantity { get; init; }
}

public sealed record CreatePurchaseRequestForChatCommand : IRequest<Result<ChatToolEnvelope<ChatCreatePurchaseRequestResultDto>>>
{
    public List<ChatCreatePurchaseRequestItemInput> Items { get; init; } = [];

    public string? Note { get; init; }
}
