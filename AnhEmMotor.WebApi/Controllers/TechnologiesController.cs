using Application.ApiContracts.Technology.Responses;
using Application.Features.Technologies.Commands.CreateTechnology;
using Application.Features.Technologies.Commands.CreateTechnologyCategory;
using Application.Features.Technologies.Commands.DeleteTechnology;
using Application.Features.Technologies.Commands.UpdateTechnology;
using Application.Features.Technologies.Queries.GetAllTechnologies;
using Application.Features.Technologies.Queries.GetAllTechnologyCategories;
using Application.Features.Technologies.Queries.GetTechnologiesList;
using Asp.Versioning;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
public class TechnologiesController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(List<TechnologyResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTechnologiesAsync(CancellationToken cancellationToken)
    {
        var query = new GetTechnologiesListQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] int? category_id,
        [FromQuery] int? brand_id,
        CancellationToken cancellationToken)
    {
        return HandleResult(
            await mediator.Send(new GetAllTechnologiesQuery(category_id, brand_id), cancellationToken)
                .ConfigureAwait(false));
    }

    [HttpGet]
    public async Task<IActionResult> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return HandleResult(
            await mediator.Send(new GetAllTechnologyCategoriesQuery(), cancellationToken).ConfigureAwait(false));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateTechnologyCommand command,
        CancellationToken cancellationToken)
    {
        return HandleResult(await mediator.Send(command, cancellationToken).ConfigureAwait(false));
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateAsync(
        int id,
        [FromBody] UpdateTechnologyCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateTechnologyCommand>() with { Id = id };
        return HandleResult(await mediator.Send(command, cancellationToken).ConfigureAwait(false));
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return HandleResult(
            await mediator.Send(new DeleteTechnologyCommand(id), cancellationToken).ConfigureAwait(false));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateCategoryAsync(
        [FromBody] CreateTechnologyCategoryCommand command,
        CancellationToken cancellationToken)
    {
        return HandleResult(await mediator.Send(command, cancellationToken).ConfigureAwait(false));
    }
}
