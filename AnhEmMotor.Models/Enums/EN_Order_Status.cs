namespace Domain.Enums;

public enum EN_Order_Status : short
{
    Deleted = -1,
    Pending = 0,
    WaitingDeposit = 1,
    DepositPaid = 2,
    WaitingInstallment = 3,
    InstallmentApproved = 4,
    ConfirmedCod = 5,
    PaidProcessing = 6,
    WaitingPickup = 7,
    Delivering = 8,
    Completed = 9,
    Cancelled = 10,
    Refunding = 11,
    Refunded = 12
}

public static class EN_Order_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_Order_Status.Pending => "pending",
        (short)EN_Order_Status.WaitingDeposit => "waiting_deposit",
        (short)EN_Order_Status.DepositPaid => "deposit_paid",
        (short)EN_Order_Status.WaitingInstallment => "waiting_installment",
        (short)EN_Order_Status.InstallmentApproved => "installment_approved",
        (short)EN_Order_Status.ConfirmedCod => "confirmed_cod",
        (short)EN_Order_Status.PaidProcessing => "paid_processing",
        (short)EN_Order_Status.WaitingPickup => "waiting_pickup",
        (short)EN_Order_Status.Delivering => "delivering",
        (short)EN_Order_Status.Completed => "completed",
        (short)EN_Order_Status.Cancelled => "cancelled",
        (short)EN_Order_Status.Refunding => "refunding",
        (short)EN_Order_Status.Refunded => "refunded",
        _ => null
    };
}
