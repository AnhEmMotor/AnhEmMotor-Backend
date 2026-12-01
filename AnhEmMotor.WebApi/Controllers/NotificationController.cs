using Application.Common.Models;
using Application.Features.Notifications.Queries.GetNotificationStream;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class NotificationController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetNotificationStreamAsync(CancellationToken cancellationToken)
    {
        var stream = await mediator.Send(new GetNotificationStreamQuery(), cancellationToken).ConfigureAwait(false);
        return HandleSseResult(stream);
    }
}
