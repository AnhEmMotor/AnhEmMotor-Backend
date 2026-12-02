using Application.ApiContracts.Technology.Responses;
using Application.Features.Technologies.Commands.CreateTechnology;
using Application.Features.Technologies.Commands.CreateTechnologyCategory;
using Application.Features.Technologies.Commands.DeleteTechnology;
using Application.Features.Technologies.Commands.UpdateTechnology;
using Application.Features.Technologies.Queries.GetAllTechnologies;
using Application.Features.Technologies.Queries.GetAllTechnologyCategories;
using Application.Features.Technologies.Queries.GetTechnologiesList;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class TechnologiesController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetTechnologies(CancellationToken cancellationToken)
    {
        var query = new GetTechnologiesListQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? category_id, [FromQuery] int? brand_id, CancellationToken cancellationToken)
    {
        return HandleResult(
            await mediator.Send(new GetAllTechnologiesQuery(category_id, brand_id), cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
    {
        return HandleResult(
            await mediator.Send(new GetAllTechnologyCategoriesQuery(), cancellationToken));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateTechnologyCommand command, CancellationToken cancellationToken)
    {
        return HandleResult(await mediator.Send(command, cancellationToken));
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTechnologyCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateTechnologyCommand>() with { Id = id };
        return HandleResult(await mediator.Send(command, cancellationToken));
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return HandleResult(
            await mediator.Send(new DeleteTechnologyCommand(id), cancellationToken));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateCategory([FromBody] CreateTechnologyCategoryCommand command, CancellationToken cancellationToken)
    {
        return HandleResult(await mediator.Send(command, cancellationToken));
    }
}
