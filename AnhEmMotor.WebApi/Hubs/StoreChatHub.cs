using Application.Features.StoreChat.Commands.GenerateStoreChatAiReply;
using Application.Features.StoreChat.Commands.SendStoreChatMessage;
using Application.Features.StoreChat.Commands.SendStoreChatStaffMessage;
using Application.Interfaces.Repositories.StoreChat;
using Domain.Constants;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using System.Threading.RateLimiting;

namespace WebAPI.Hubs;

public class StoreChatHub(
    ISender sender,
    IStoreChatReadRepository storeChatReadRepository,
    PartitionedRateLimiter<string> messageRateLimiter,
    ILogger<StoreChatHub> logger) : Hub
{
    public const string StaffGroupName = "store-chat-staff";

    public async Task JoinSession(Guid sessionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());
    }

    [HasPermission(Permissions.Marketing.StoreChatManagement.View)]
    public async Task JoinStaffGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroupName);
    }

    [HasPermission(Permissions.Marketing.StoreChatManagement.Claim)]
    public async Task SendStaffMessage(Guid sessionId, string content, string? cardsJson = null)
    {
        var result = await sender.Send(new SendStoreChatStaffMessageCommand(sessionId, content, cardsJson));
        if (result.IsFailure)
        {
            throw new HubException(result.Error!.Message);
        }
        await Clients.Group(sessionId.ToString()).SendAsync("ReceiveMessage", result.Value.Message);
        await Clients.Group(sessionId.ToString())
            .SendAsync("ModeChanged", new StoreChatModeChangedPayload(StoreChatMode.Human, result.Value.StaffName));
        await Clients.Group(StaffGroupName).SendAsync("SessionUpdated", sessionId);
    }

    public async Task SendMessage(Guid sessionId, string content)
    {
        var visitorKey = Context.GetHttpContext()?.Request.Query["visitorKey"].ToString();
        if (string.IsNullOrEmpty(visitorKey))
        {
            throw new HubException("Thiếu VisitorKey.");
        }
        using var lease = messageRateLimiter.AttemptAcquire(visitorKey);
        if (!lease.IsAcquired)
        {
            throw new HubException("Bạn gửi tin nhắn quá nhanh, vui lòng thử lại sau.");
        }
        var result = await sender.Send(new SendStoreChatMessageCommand(sessionId, content));
        if (result.IsFailure)
        {
            throw new HubException(result.Error!.Message);
        }
        await Clients.Group(sessionId.ToString()).SendAsync("ReceiveMessage", result.Value);
        await Clients.Group(StaffGroupName).SendAsync("SessionUpdated", sessionId);
        var session = await storeChatReadRepository.GetSessionByIdAsync(sessionId);
        if (session == null || session.Mode != StoreChatMode.Ai)
        {
            return;
        }
        try
        {
            await Clients.Group(sessionId.ToString()).SendAsync("AiTyping");
            var aiResult = await sender.Send(
                new GenerateStoreChatAiReplyCommand(
                    sessionId,
                    content,
                    OnChunk: async delta =>
                    {
                        try
                        {
                            await Clients.Group(sessionId.ToString()).SendAsync("ReceiveMessageChunk", delta);
                        } catch
                        {
                        }
                    }));
            if (aiResult.IsSuccess && aiResult.Value != null)
            {
                await Clients.Group(sessionId.ToString()).SendAsync("ReceiveMessage", aiResult.Value);
            } else if (aiResult.IsFailure)
            {
                logger.LogWarning(
                    "Không tạo được phản hồi AI cho phiên {SessionId}: {Error}",
                    sessionId,
                    aiResult.Error?.Message);
            }
        } catch (Exception ex)
        {
            logger.LogError(ex, "Lỗi khi gọi AI cho phiên {SessionId}", sessionId);
        }
    }
}

public record StoreChatModeChangedPayload(string Mode, string? StaffName);
