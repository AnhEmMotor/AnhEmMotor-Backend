namespace Domain.Enums;

public enum EN_SupplierContract_Status : short
{
    Deleted = -1,
    Draft = 0,
    PendingApproval = 1,
    Active = 2,
    Expired = 3,
    Terminated = 4,
    Completed = 5
}

public static class EN_SupplierContract_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_SupplierContract_Status.Draft => "Draft",
        (short)EN_SupplierContract_Status.PendingApproval => "PendingApproval",
        (short)EN_SupplierContract_Status.Active => "Active",
        (short)EN_SupplierContract_Status.Expired => "Expired",
        (short)EN_SupplierContract_Status.Terminated => "Terminated",
        (short)EN_SupplierContract_Status.Completed => "Completed",
        _ => null
    };
}
