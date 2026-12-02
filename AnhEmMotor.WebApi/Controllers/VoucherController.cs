using Application.ApiContracts.Voucher.Requests;
using Application.Common.Models;
using Application.Features.Vouchers.Commands.ApplyVoucher;
using Application.Features.Vouchers.Commands.CreateVoucher;
using Application.Features.Vouchers.Commands.DeleteVoucher;
using Application.Features.Vouchers.Commands.RemoveVoucher;
using Application.Features.Vouchers.Commands.UpdateVoucher;
using Application.Features.Vouchers.Queries.GetVoucherByCode;
using Application.Features.Vouchers.Queries.GetVoucherById;
using Application.Features.Vouchers.Queries.GetVoucherList;
using Application.Features.Vouchers.Queries.ValidateVoucher;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class VoucherController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetVouchers([FromQuery] GetVouchersRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVouchersQuery { Request = request }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetVoucherById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVoucherByIdQuery(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetVoucherByCode(string code, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVoucherByCodeQuery(code), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateVoucher([FromBody] CreateVoucherRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateVoucherCommand { Request = request }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateVoucher(int id, [FromBody] UpdateVoucherRequest request, CancellationToken cancellationToken)
    {
        if (id != request.Id)
            return BadRequest("Id không hợp lệ");
        var result = await mediator.Send(new UpdateVoucherCommand { Request = request }, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteVoucher(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteVoucherCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ValidateVoucher([FromBody] VoucherValidateRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VoucherValidateQuery(request.VoucherId, request.OutputId, request.OrderTotal), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ApplyVoucher([FromBody] ApplyVoucherRequest request, CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        var result = await mediator.Send(
            new ApplyVoucherCommand
            {
                VoucherId = request.VoucherId,
                OutputId = request.OutputId,
                CurrentUserId = currentUserId
            },
            cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> RemoveVoucher(int orderVoucherId, CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        var result = await mediator.Send(new RemoveVoucherCommand(orderVoucherId, currentUserId), cancellationToken);
        return HandleResult(result);
    }

    private Guid GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return string.IsNullOrEmpty(userIdStr) ? Guid.Empty : Guid.Parse(userIdStr);
    }
}
