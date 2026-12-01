namespace Application.Features.ChatTools.Commands.CreatePurchaseRequestForChat;

public sealed record ChatCreatePurchaseRequestResultDto
{
    public int PurchaseRequestId { get; init; }

    public string Status { get; init; } = string.Empty;

    public int ItemCount { get; init; }
}
