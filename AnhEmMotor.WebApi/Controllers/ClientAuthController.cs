using Application.ApiContracts.Client.Auth;
using Application.Features.Client.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1.Client
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ClientAuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClientAuthController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> LoginPhone([FromBody] LoginPhoneRequest request)
        {
            var result = await _mediator.Send(new LoginPhoneCommand(request.PhoneNumber));
            return result ? Ok(new { message = "OTP sent successfully" }) : BadRequest("Failed to send OTP");
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            var result = await _mediator.Send(new VerifyOtpCommand(request.PhoneNumber, request.OtpCode));
            return result != null ? Ok(result) : BadRequest("Invalid OTP");
        }
    }
}
