namespace Domain.Enums;

public enum EN_Invoice_Status : short
{
    Deleted = -1,
    Pending = 0,
    Completed = 1,
    Cancelled = 2,
    Rejected = 3
}

public static class EN_Invoice_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_Invoice_Status.Pending => "pending",
        (short)EN_Invoice_Status.Completed => "completed",
        (short)EN_Invoice_Status.Cancelled => "cancelled",
        (short)EN_Invoice_Status.Rejected => "rejected",
        _ => null
    };
}
