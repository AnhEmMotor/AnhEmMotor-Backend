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
using Domain.Constants.Permission;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class NewsController(IMediator mediator) : ApiController
{
    [HttpPost]
    [HasPermission(Permissions.Marketing.NewsManagement.Create)]
    public async Task<IActionResult> Create([FromBody] CreateNewsCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsListQuery { SieveModel = sieveModel }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublicList([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsListForStoreQuery { SieveModel = sieveModel }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetLatestPublic(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLatestNewsPublicQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetRelatedPublic(string slug, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRelatedNewsPublicQuery(slug), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetCategoryList([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsCategoryListQuery { SieveModel = sieveModel }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductsForSelection([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductsForNewsQuery { SieveModel = sieveModel }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut]
    [HasPermission(Permissions.Marketing.NewsManagement.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateNewsCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateNewsCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Marketing.NewsManagement.Delete)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteNewsCommand(id), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsByIdQuery { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlugPublic(string slug, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNewsBySlugQuery { Slug = slug }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Marketing.NewsManagement.Edit)]
    public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] short status, CancellationToken cancellationToken)
    {
        if (status != (short)EN_News_Status.Draft && status != (short)EN_News_Status.Published)
        {
            return HandleResult(Application.Common.Models.Result<Unit>.Failure("Trạng thái bài viết không hợp lệ. Chỉ chấp nhận: 0 (Draft), 1 (Published)."));
        }
        var command = new UpdateNewsStatusCommand { Id = id, IsPublished = status == (short)EN_News_Status.Published };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> UploadCoverImage(IFormFile file, CancellationToken cancellationToken)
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
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> UploadContentImage(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadNewsContentImageCommand { File = file };
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }
}

