namespace Application.ApiContracts.ManagerChat.Requests;

public class SendPlanChatRequest
{
    public string Content { get; set; } = string.Empty;

    public string? TargetStepId { get; set; }
}
