using Application.Features.ProductQuotations.Queries.GetSupplierPricesForVariant;
using Application.Features.Products.Queries.GetActiveVariantLiteListForInventoryReceipt;
using Application.Features.Products.Queries.GetActiveVariantLiteListForManager;
using Application.Features.Products.Queries.GetActiveVariantLiteListForOutput;
using Application.Features.Products.Queries.GetProductById;
using Application.Features.Products.Queries.GetVariantCartDetailsBatch;
using Application.Features.Products.Queries.GetVariantLiteByProductId;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers;

[Route("[controller]/[action]")]
public class ProductVariantController(ISender sender) : ApiController
{
    [HttpGet]
    [HttpGet("/Product/GetActiveVariantLiteProducts")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetActiveVariantLiteProducts([FromQuery] SieveModel request, CancellationToken cancellationToken = default)
    {
        var query = GetActiveVariantLiteListForManagerQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HttpGet("/Product/GetActiveVariantLiteProductsForInventoryReceipt")]
    [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Edit, Permissions.Warehouse.ReceiptManagement.Create, Permissions.Warehouse.PurchaseRequestManagement.Edit, Permissions.Warehouse.PurchaseRequestManagement.Create)]
    public async Task<IActionResult> GetActiveVariantLiteProductsForInventoryReceipt([FromQuery] SieveModel request, CancellationToken cancellationToken = default)
    {
        var query = GetActiveVariantLiteListForInventoryReceiptQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HttpGet("/Product/GetActiveVariantLiteProductsForOutput")]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.Edit, Permissions.Order.OrderManagement.Create)]
    public async Task<IActionResult> GetActiveVariantLiteProductsForOutput([FromQuery] SieveModel request, CancellationToken cancellationToken = default)
    {
        var query = GetActiveVariantLiteListForOutputQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HttpGet("/Product/GetVariantByIdForManager", Name = Product.GetVariantByIdForManager)]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetVariantByIdForManager(int id, CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetProductByIdQuery() { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HttpGet("/Product/GetVariantLiteByProductIdActive")]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetVariantLiteByProductIdActive(int id, CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetVariantLiteByProductIdQuery() { IncludeDeleted = false, ProductId = id },
            cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HttpGet("/Product/GetSupplierPricesForVariant")]
    public async Task<IActionResult> GetSupplierPricesForVariant(int variantId, [FromQuery] int? colorId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSupplierPricesForVariantQuery(variantId, colorId), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HttpPost("/Product/GetVariantCartDetailsBatch")]
    public async Task<IActionResult> GetVariantCartDetailsBatch([FromBody] List<int> variantIds, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetVariantCartDetailsBatchQuery { VariantIds = variantIds }, cancellationToken);
        return HandleResult(result);
    }
}
