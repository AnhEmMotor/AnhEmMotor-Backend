using Application.Common.Models;
using Application.DTOs.StoreChat;
using MediatR;

namespace Application.Features.StoreChat.Commands.RequestHandoff;

public record RequestHandoffCommand(Guid SessionId, string? ContactName, string? ContactPhone, string TriggeredBy) : IRequest<Result<RequestHandoffResultDto>>;

public record RequestHandoffResultDto(bool Escalated, StoreChatMessageDto? SystemMessage);
