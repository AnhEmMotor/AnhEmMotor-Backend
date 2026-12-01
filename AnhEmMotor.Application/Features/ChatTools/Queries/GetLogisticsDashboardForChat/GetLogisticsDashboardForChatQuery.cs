using Application.Common.Models;
using Application.Features.ChatTools.Common;
using MediatR;

namespace Application.Features.ChatTools.Queries.GetLogisticsDashboardForChat;

public sealed record GetLogisticsDashboardForChatQuery : IRequest<Result<ChatToolEnvelope<ChatLogisticsDashboardDto>>>
{
    public string Range { get; init; } = "today";
}
