using Application.ApiContracts.ProductCategory.Responses;
using Application.Common.Models;
using Application.Features.ProductCategories.Commands.CreateProductCategory;
using Application.Features.ProductCategories.Commands.DeleteManyProductCategories;
using Application.Features.ProductCategories.Commands.DeleteProductCategory;
using Application.Features.ProductCategories.Commands.RestoreManyProductCategories;
using Application.Features.ProductCategories.Commands.RestoreProductCategory;
using Application.Features.ProductCategories.Commands.UpdateProductCategory;
using Application.Features.ProductCategories.Queries.ExportProductCategories;
using Application.Features.ProductCategories.Queries.GetDeletedProductCategoriesList;
using Application.Features.ProductCategories.Queries.GetProductCategoriesList;
using Application.Features.ProductCategories.Queries.GetProductCategoryById;
using Application.Features.ProductCategories.Queries.GetProductCategoryStats;
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Constants.Product;
using Domain.Constants.RouteNames;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class ProductCategoryController(IMediator mediator) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    public IActionResult GetProductManagementTypes()
    {
        return Ok(ProductManagementType.GetActiveList());
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    [ProducesResponseType(typeof(ProductCategoryStatsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductCategoryStatsAsync(CancellationToken cancellationToken)
    {
        var query = new GetProductCategoryStatsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportProductCategoriesAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new ExportProductCategoriesQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductCategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductCategoriesAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetProductCategoriesListQuery() { SieveModel = sieveModel, ProductOnly = false };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<ProductCategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductCategoriesForManagerAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetProductCategoriesListQuery() { SieveModel = sieveModel, ProductOnly = true };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<ProductCategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeletedProductCategoriesAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetDeletedProductCategoriesListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet(Name = ProductCategory.GetById)]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    [ProducesResponseType(typeof(ProductCategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductCategoryByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = new GetProductCategoryByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.Create)]
    [ProducesResponseType(typeof(ProductCategoryResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateProductCategoryAsync(
        [FromBody] CreateProductCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateProductCategoryCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, ProductCategory.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPut]
    [HasPermission(Permissions.Warehouse.ProductManagement.Edit)]
    [ProducesResponseType(typeof(ProductCategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductCategoryAsync(
        int id,
        [FromBody] UpdateProductCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateProductCategoryCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProductCategoryAsync(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCategoryCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteProductCategoriesAsync(
        [FromBody] DeleteManyProductCategoriesCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManyProductCategoriesCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    [ProducesResponseType(typeof(ProductCategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreProductCategoryAsync(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreProductCategoryCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    [ProducesResponseType(typeof(List<ProductCategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreProductCategoriesAsync(
        [FromBody] RestoreManyProductCategoriesCommand request,
        CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManyProductCategoriesCommand>();
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}

