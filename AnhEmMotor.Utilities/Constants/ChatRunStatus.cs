namespace Domain.Constants;

public static class ChatRunStatus
{
    public const string Pending = "Pending";
    public const string Running = "Running";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string Failed = "Failed";
    public const string Orphaned = "Orphaned";

    public const string AwaitingApproval = "AwaitingApproval";
}
