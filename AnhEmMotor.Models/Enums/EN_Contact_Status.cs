namespace Domain.Enums;

public enum EN_Contact_Status : short
{
    Deleted = -1,
    New = 0,
    Assigned = 1,
    InProgress = 2,
    Closed = 3,
    Interview = 4,
    Offer = 5,
    Rejected = 6,
    Pending = 7,
    Read = 8,
    Resolved = 9
}

public static class EN_Contact_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_Contact_Status.New => "New",
        (short)EN_Contact_Status.Assigned => "Assigned",
        (short)EN_Contact_Status.InProgress => "InProgress",
        (short)EN_Contact_Status.Closed => "Closed",
        (short)EN_Contact_Status.Interview => "Interview",
        (short)EN_Contact_Status.Offer => "Offer",
        (short)EN_Contact_Status.Rejected => "Rejected",
        (short)EN_Contact_Status.Pending => "Pending",
        (short)EN_Contact_Status.Read => "Read",
        (short)EN_Contact_Status.Resolved => "Resolved",
        _ => null
    };
}
