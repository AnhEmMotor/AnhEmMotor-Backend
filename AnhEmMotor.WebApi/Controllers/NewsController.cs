using Application.ApiContracts.News.Responses;
using Application.ApiContracts.NewsCategory.Responses;
using Application.Common.Models;
using Application.Features.News.Commands.CreateNews;
using Application.Features.News.Commands.DeleteNews;
using Application.Features.News.Commands.UpdateNews;
using Application.Features.News.Commands.UpdateNewsStatus;
using Application.Features.News.Commands.UploadNewsContentImage;
using Application.Features.News.Commands.UploadNewsCoverImage;
using Application.Features.News.Queries.GetLatestNewsPublic;
using Application.Features.News.Queries.GetNewsById;
using Application.Features.News.Queries.GetNewsBySlug;
using Application.Features.News.Queries.GetNewsList;
using Application.Features.News.Queries.GetNewsListForStore;
using Application.Features.News.Queries.GetProductsForNews;
using Application.Features.News.Queries.GetRelatedNewsPublic;
using Application.Features.NewsCategories.Queries.GetNewsCategoryList;
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class NewsController(IMediator mediator) : ApiController
{
    [HttpPost]
    [HasPermission(Permissions.Marketing.NewsManagement.Create)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateNewsCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<NewsSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsListQuery { SieveModel = sieveModel }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<NewsSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublicListAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsListForStoreQuery { SieveModel = sieveModel }, cancellationToken)
            .ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<NewsSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatestPublicAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLatestNewsPublicQuery(), cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<NewsSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRelatedPublicAsync(string slug, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRelatedNewsPublicQuery(slug), cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<NewsCategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoryListAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCategoryListQuery { SieveModel = sieveModel }, cancellationToken)
            .ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductsForSelectionAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductsForNewsQuery { SieveModel = sieveModel }, cancellationToken)
            .ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Marketing.NewsManagement.Edit)]
    public async Task<IActionResult> UpdateAsync(
        int id,
        [FromBody] UpdateNewsCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateNewsCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Marketing.NewsManagement.Delete)]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteNewsCommand(id), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(NewsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsByIdQuery { Id = id }, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(NewsForStoreResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlugPublicAsync(string slug, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsBySlugQuery { Slug = slug }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Marketing.NewsManagement.Edit)]
    public async Task<IActionResult> UpdateStatusAsync(
        int id,
        [FromBody] UpdateNewsStatusCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateNewsStatusCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> UploadCoverImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File không hợp lệ.");
        }
        var command = new UploadNewsCoverImageCommand
        {
            FileStream = file.OpenReadStream(),
            FileName = file.FileName,
            BaseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}{HttpContext.Request.PathBase}"
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> UploadContentImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadNewsContentImageCommand { File = file };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(true);
        return Ok(result);
    }
}

