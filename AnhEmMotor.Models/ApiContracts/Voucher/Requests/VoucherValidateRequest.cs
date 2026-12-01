using System.ComponentModel.DataAnnotations;

namespace Application.ApiContracts.Voucher.Requests;

public class VoucherValidateRequest
{
    [Required]
    public int VoucherId { get; set; }

    public int? OutputId { get; set; }

    public decimal? OrderTotal { get; set; }
}
