namespace Domain.Enums;

public enum EN_Product_Status : short
{
    Deleted = -1,
    OutOfBusiness = 0,
    ForSale = 1
}

public static class EN_Product_StatusExtensions
{
    public static string? ToDbStatus(short status) => status switch
    {
        (short)EN_Product_Status.OutOfBusiness => "out-of-business",
        (short)EN_Product_Status.ForSale => "for-sale",
        _ => null
    };
}
