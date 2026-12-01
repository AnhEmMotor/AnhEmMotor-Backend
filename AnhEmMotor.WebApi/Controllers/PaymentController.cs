using Application.ApiContracts.Payment.Requests;
using Application.Features.Outputs.Queries.GetPaymentLink;
using Application.Features.Payments.Commands.ProcessPayOSCallback;
using Application.Features.Payments.Commands.ProcessPayOSWebhook;
using Application.Features.Payments.Commands.ProcessVNPayIPN;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class PaymentController(ISender sender) : ApiController
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> PayOSWebhook([FromBody] PayOSWebhookData data, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ProcessPayOSWebhookCommand(data), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetPaymentLink(int orderId, CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await sender.Send(new GetPaymentLinkQuery(orderId, currentUserId), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> VNPayCallback(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ProcessVNPayIPNCommand(Request.Query), cancellationToken)
            .ConfigureAwait(false);
        return HandlePaymentRedirect(
            result,
            method: "VNPay",
            getOrderId: val => val?.OrderId,
            fallbackOrderId: null,
            checkCustomSuccess: val => string.Compare(val?.VnPayResponseCode, "00") == 0);
    }

    [HttpGet]
    public async Task<IActionResult> PayOSCallback([FromQuery] long? orderCode, CancellationToken cancellationToken)
    {
        var command = new ProcessPayOSCallbackCommand(orderCode);
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandlePaymentRedirect(
            result,
            method: "PayOS",
            getOrderId: val => val.ToString(),
            fallbackOrderId: command.OrderId.ToString());
    }
}
