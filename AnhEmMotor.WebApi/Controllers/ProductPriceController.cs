using Application.Features.Products.Commands.UpdateManyProductPrices;
using Application.Features.Products.Commands.UpdateManyVariantPrices;
using Application.Features.Products.Commands.UpdateProductPrice;
using Application.Features.Products.Commands.UpdateVariantPrice;
using Application.Features.Products.Queries.GetProductsListForPriceManagement;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers;

[Route("[controller]/[action]")]
public class ProductPriceController(ISender sender) : ApiController
{
    [HttpGet]
    [HttpGet("/Product/GetProductsForPriceManagement")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetProductsForPriceManagement([FromQuery] SieveModel request, CancellationToken cancellationToken)
    {
        var query = GetProductsListForPriceManagementQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HttpPatch("/Product/UpdateProductPrice")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.EditPrice, Permissions.Order.ProductManagement.EditPrice)]
    public async Task<IActionResult> UpdateProductPrice(int id, [FromBody] UpdateProductPriceCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateProductPriceCommand() { Id = id, Price = request.Price }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HttpPatch("/Product/UpdateManyProductPrices")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.EditPrice, Permissions.Order.ProductManagement.EditPrice)]
    public async Task<IActionResult> UpdateManyProductPrices([FromBody] UpdateManyProductPricesCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateManyProductPricesCommand() { Ids = request.Ids, Price = request.Price }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HttpPatch("/Product/UpdateVariantPrice")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.EditPrice, Permissions.Order.ProductManagement.EditPrice)]
    public async Task<IActionResult> UpdateVariantPrice(int variantId, [FromBody] UpdateVariantPriceCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateVariantPriceCommand() { Price = request.Price, VariantId = variantId }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HttpPatch("/Product/UpdateManyVariantPrices")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.EditPrice, Permissions.Order.ProductManagement.EditPrice)]
    public async Task<IActionResult> UpdateManyVariantPrices([FromBody] UpdateManyVariantPricesCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateManyVariantPricesCommand() { Ids = request.Ids, Price = request.Price }, cancellationToken);
        return HandleResult(result);
    }
}
