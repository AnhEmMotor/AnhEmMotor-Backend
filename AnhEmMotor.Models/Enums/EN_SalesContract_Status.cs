namespace Domain.Enums;

public enum EN_SalesContract_Status : short
{
    Deleted = -1,
    Draft = 0,
    PendingApproval = 1,
    Approved = 2,
    Signed = 3,
    Fulfilled = 4,
    Rejected = 5
}

public static class EN_SalesContract_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_SalesContract_Status.Draft => "Draft",
        (short)EN_SalesContract_Status.PendingApproval => "PendingApproval",
        (short)EN_SalesContract_Status.Approved => "Approved",
        (short)EN_SalesContract_Status.Signed => "Signed",
        (short)EN_SalesContract_Status.Fulfilled => "Fulfilled",
        (short)EN_SalesContract_Status.Rejected => "Rejected",
        _ => null
    };
}
