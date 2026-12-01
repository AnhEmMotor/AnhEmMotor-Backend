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
using Asp.Versioning;
using Domain.Primitives;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class VoucherController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(PagedResult<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetVouchers(
        [FromQuery] GetVouchersRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVouchersQuery { Request = request }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetVoucherById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVoucherByIdQuery(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVoucherByCode(string code, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVoucherByCodeQuery(code), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateVoucher(
        [FromBody] CreateVoucherRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateVoucherCommand { Request = request }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPut]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateVoucher(
        int id,
        [FromBody] UpdateVoucherRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
            return BadRequest("Id không hợp lệ");
        var result = await mediator.Send(new UpdateVoucherCommand { Request = request }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteVoucher(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteVoucherCommand(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ValidateVoucher(
        [FromBody] VoucherValidateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new VoucherValidateQuery(request.VoucherId, request.OutputId, request.OrderTotal),
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ApplyVoucher(
        [FromBody] ApplyVoucherRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        var result = await mediator.Send(
            new ApplyVoucherCommand
            {
                VoucherId = request.VoucherId,
                OutputId = request.OutputId,
                CurrentUserId = currentUserId
            },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveVoucher(int orderVoucherId, CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        var result = await mediator.Send(new RemoveVoucherCommand(orderVoucherId, currentUserId), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    private Guid GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return string.IsNullOrEmpty(userIdStr) ? Guid.Empty : Guid.Parse(userIdStr);
    }
}
