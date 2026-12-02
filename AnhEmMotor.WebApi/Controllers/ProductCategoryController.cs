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
using Domain.Constants.Permission;
using Domain.Constants.Product;
using Domain.Constants.RouteNames;
using Infrastructure.Authorization.Attribute;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class ProductCategoryController(IMediator mediator) : ApiController
{
    [HttpGet]
    public IActionResult GetProductManagementTypes()
    {
        return Ok(ProductManagementType.GetActiveList());
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetProductCategoryStats(CancellationToken cancellationToken)
    {
        var query = new GetProductCategoryStatsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> ExportProductCategories([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new ExportProductCategoriesQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductCategories([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetProductCategoriesListQuery() { SieveModel = sieveModel, ProductOnly = false };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetProductCategoriesForManager([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetProductCategoriesListQuery() { SieveModel = sieveModel, ProductOnly = true };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetDeletedProductCategories([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDeletedProductCategoriesListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = ProductCategory.GetById)]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetProductCategoryById(int id, CancellationToken cancellationToken)
    {
        var query = new GetProductCategoryByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.Create)]
    public async Task<IActionResult> CreateProductCategory([FromBody] CreateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<CreateProductCategoryCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, ProductCategory.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPut]
    [HasPermission(Permissions.Warehouse.ProductManagement.Edit)]
    public async Task<IActionResult> UpdateProductCategory(int id, [FromBody] UpdateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<UpdateProductCategoryCommand>() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    public async Task<IActionResult> DeleteProductCategory(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCategoryCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    public async Task<IActionResult> DeleteProductCategories([FromBody] DeleteManyProductCategoriesCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<DeleteManyProductCategoriesCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    public async Task<IActionResult> RestoreProductCategory(int id, CancellationToken cancellationToken)
    {
        var command = new RestoreProductCategoryCommand() with { Id = id };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    public async Task<IActionResult> RestoreProductCategories([FromBody] RestoreManyProductCategoriesCommand request, CancellationToken cancellationToken)
    {
        var command = request.Adapt<RestoreManyProductCategoriesCommand>();
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}

