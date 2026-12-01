using Application.Common.Models;
using Application.Features.NewsComments.Commands.CreateNewsComment;
using Application.Features.NewsComments.Queries.GetNewsComments;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class NewsCommentsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Marketing.NewsManagement.View)]
    [ProducesResponseType(typeof(List<NewsCommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCommentsQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.NewsManagement.View)]
    [ProducesResponseType(typeof(List<NewsCommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByNewsId(int newsId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCommentsQuery(newsId), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<NewsCommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublicComments(
        [FromQuery] string? articleType,
        [FromQuery] string? articleSlug,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCommentsQuery(null, articleType, articleSlug), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePublicComment(
        [FromBody] CreateNewsCommentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
