using Application.Common.Models;
using Application.Features.NewsComments.Commands.CreateNewsComment;
using Application.Features.NewsComments.Queries.GetNewsComments;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class NewsCommentsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Marketing.NewsManagement.View)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCommentsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.NewsManagement.View)]
    public async Task<IActionResult> GetByNewsId(int newsId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCommentsQuery(newsId), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublicComments([FromQuery] string? articleType, [FromQuery] string? articleSlug, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCommentsQuery(null, articleType, articleSlug), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreatePublicComment([FromBody] CreateNewsCommentCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
