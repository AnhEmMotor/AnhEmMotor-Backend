namespace Application.ApiContracts.ManagerChat.Requests;

public class UpdatePlanStepOperation
{
    public string Type { get; set; } = string.Empty;

    public string? StepId { get; set; }

    public string? Title { get; set; }

    public string? Detail { get; set; }

    public List<string>? ExpectedTools { get; set; }

    public int? Order { get; set; }

    public string? Comment { get; set; }
}
