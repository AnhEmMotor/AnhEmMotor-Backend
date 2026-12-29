namespace Domain.Enums;

public enum EN_InventoryReceipt_Status : short
{
    Deleted = -1,
    Draft = 0,
    Sent = 1,
    Approve = 2,
    Reject = 3
}

public static class EN_InventoryReceipt_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_InventoryReceipt_Status.Draft => "draft",
        (short)EN_InventoryReceipt_Status.Sent => "sent",
        (short)EN_InventoryReceipt_Status.Approve => "approve",
        (short)EN_InventoryReceipt_Status.Reject => "reject",
        _ => null
    };
}
