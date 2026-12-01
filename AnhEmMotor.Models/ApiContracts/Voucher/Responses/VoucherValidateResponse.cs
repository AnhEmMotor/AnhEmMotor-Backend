namespace Application.ApiContracts.Voucher.Responses;

public class VoucherValidateResponse
{
    public bool IsValid { get; set; }

    public string? Message { get; set; }

    public decimal DiscountAmount { get; set; }
}
