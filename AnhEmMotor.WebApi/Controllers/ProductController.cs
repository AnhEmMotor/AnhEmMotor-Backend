using Application.ApiContracts.Product.Requests;
using Application.ApiContracts.Product.Responses;
using Application.ApiContracts.PurchaseRequest.Responses;
using Application.Common.Models;
using Application.Features.ProductQuotations.Queries.GetSupplierPricesForVariant;
using Application.Features.Products.Commands.AttachTechnologies;
using Application.Features.Products.Commands.CreateProduct;
using Application.Features.Products.Commands.DeleteManyProducts;
using Application.Features.Products.Commands.DeleteProduct;
using Application.Features.Products.Commands.RestoreManyProducts;
using Application.Features.Products.Commands.RestoreProduct;
using Application.Features.Products.Commands.SetProductCompatibility;
using Application.Features.Products.Commands.TrackProductView;
using Application.Features.Products.Commands.UpdateManyProductPrices;
using Application.Features.Products.Commands.UpdateManyProductStatuses;
using Application.Features.Products.Commands.UpdateManyVariantPrices;
using Application.Features.Products.Commands.UpdateProduct;
using Application.Features.Products.Commands.UpdateProductPrice;
using Application.Features.Products.Commands.UpdateProductStatus;
using Application.Features.Products.Commands.UpdateVariantPrice;
using Application.Features.Products.Commands.UploadProductContentImage;
using Application.Features.Products.Queries.CheckSlugAvailability;
using Application.Features.Products.Queries.ExportProducts;
using Application.Features.Products.Queries.GetActiveVariantLiteListForInventoryReceipt;
using Application.Features.Products.Queries.GetActiveVariantLiteListForManager;
using Application.Features.Products.Queries.GetActiveVariantLiteListForOutput;
using Application.Features.Products.Queries.GetDeletedProductsList;
using Application.Features.Products.Queries.GetPersonalizedRecommendations;
using Application.Features.Products.Queries.GetProductAttributeLabels;
using Application.Features.Products.Queries.GetProductById;
using Application.Features.Products.Queries.GetProductsList;
using Application.Features.Products.Queries.GetProductsListForManager;
using Application.Features.Products.Queries.GetProductsListForPriceManagement;
using Application.Features.Products.Queries.GetProductStoreDetailBySlug;
using Application.Features.Products.Queries.GetSitemapSlugs;
using Application.Features.Products.Queries.GetVariantCartDetailsBatch;
using Application.Features.Products.Queries.GetVariantLiteByProductId;
using Asp.Versioning;
using Domain.Constants;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class ProductController(ISender sender) : ApiController
{
    [HttpGet]
    [LocalhostOnly]
    [ProducesResponseType(typeof(SitemapSlugsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSitemapSlugsAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSitemapSlugsQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductListStoreResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsAsync(
        [FromQuery] GetProductsRequest request,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        CancellationToken cancellationToken)
    {
        var query = GetProductsListQuery.FromRequest(request, minPrice, maxPrice);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductListStoreResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecommendationsAsync(
        [FromQuery] int pageSize,
        [FromQuery] string? visitorKey,
        CancellationToken cancellationToken)
    {
        var query = new GetPersonalizedRecommendationsQuery(pageSize <= 0 ? 4 : pageSize, visitorKey);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> TrackViewAsync(
        int id,
        [FromBody] TrackProductViewRequest request,
        CancellationToken cancellationToken)
    {
        var command = new TrackProductViewCommand(id, request.DwellTimeMs, request.VisitorKey, request.VariantId, request.VariantColorId);
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<ProductDetailForManagerResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsForManagerAsync(
        [FromQuery] SieveModel request,
        CancellationToken cancellationToken)
    {
        var query = GetProductsListForManagerQuery
            .FromRequest(request);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<ProductPriceLiteResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductsForPriceManagementAsync(
        [FromQuery] SieveModel request,
        CancellationToken cancellationToken)
    {
        var query = GetProductsListForPriceManagementQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<ProductDetailForManagerResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeletedProductsAsync(
        [FromQuery] SieveModel request,
        CancellationToken cancellationToken)
    {
        var query = GetDeletedProductsListQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<ProductVariantLiteResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveVariantLiteProductsAsync(
        [FromQuery] SieveModel request,
        CancellationToken cancellationToken = default)
    {
        var query = GetActiveVariantLiteListForManagerQuery
            .FromRequest(request);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ReceiptManagement.Edit,
        Permissions.Warehouse.ReceiptManagement.Create,
        Permissions.Warehouse.PurchaseRequestManagement.Edit,
        Permissions.Warehouse.PurchaseRequestManagement.Create)]
    [ProducesResponseType(typeof(PagedResult<ProductVariantLiteResponseForInventoryReceipt>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveVariantLiteProductsForInventoryReceiptAsync(
        [FromQuery] SieveModel request,
        CancellationToken cancellationToken = default)
    {
        var query = GetActiveVariantLiteListForInventoryReceiptQuery
            .FromRequest(request);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Order.OrderManagement.Edit, Permissions.Order.OrderManagement.Create)]
    [ProducesResponseType(typeof(PagedResult<ProductVariantLiteResponseForOutput>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveVariantLiteProductsForOutputAsync(
        [FromQuery] SieveModel request,
        CancellationToken cancellationToken = default)
    {
        var query = GetActiveVariantLiteListForOutputQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportProductsAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new ExportProductsQuery { SieveModel = sieveModel };
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
    public IActionResult GetInventoryStatuses()
    {
        var statuses = new[]
        {
            new { key = nameof(InventoryStatus.OutOfStock), label = "Hết hàng" },
            new { key = nameof(InventoryStatus.LowStock), label = "Sắp hết hàng" },
            new { key = nameof(InventoryStatus.InStock), label = "Còn hàng" }
        };
        return Ok(statuses);
    }

    [HttpGet(Name = Product.GetVariantByIdForManager)]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(ProductDetailForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVariantByIdForManagerAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetProductByIdQuery() { Id = id }, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(List<ProductVariantLiteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVariantLiteByProductIdActiveAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetVariantLiteByProductIdQuery() { IncludeDeleted = false, ProductId = id },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create,
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit)]
    [ProducesResponseType(typeof(SlugAvailabilityResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckSlugAvailabilityAsync(
        [FromQuery] string slug,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CheckSlugAvailabilityQuery() { Slug = slug }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(ProductDetailForManagerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProductAsync(
        [FromBody] CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(request, cancellationToken).ConfigureAwait(false);
        return HandleCreated(
            result,
            Product.GetVariantByIdForManager,
            new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    [ProducesResponseType(typeof(ProductDetailForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProductAsync(
        int id,
        [FromBody] UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var command = request with { Id = id };
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProductAsync(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteProductCommand() { Id = id }, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteProductsAsync(
        [FromBody] DeleteManyProductsCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteManyProductsCommand() { Ids = request.Ids }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    [ProducesResponseType(typeof(ProductDetailForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreProductAsync(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RestoreProductCommand() { Id = id }, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    [ProducesResponseType(typeof(List<ProductDetailForManagerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreProductsAsync(
        [FromBody] RestoreManyProductsCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RestoreManyProductsCommand() { Ids = request.Ids }, cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.EditPrice,
        Permissions.Order.ProductManagement.EditPrice)]
    [ProducesResponseType(typeof(ProductDetailForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductPriceAsync(
        int id,
        [FromBody] UpdateProductPriceCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateProductPriceCommand() { Id = id, Price = request.Price },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.EditPrice,
        Permissions.Order.ProductManagement.EditPrice)]
    [ProducesResponseType(typeof(List<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateManyProductPricesAsync(
        [FromBody] UpdateManyProductPricesCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateManyProductPricesCommand() { Ids = request.Ids, Price = request.Price },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PurchaseRequestQuotedPriceResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSupplierPricesForVariantAsync(
        int variantId,
        [FromQuery] int? colorId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSupplierPricesForVariantQuery(variantId, colorId), cancellationToken)
            .ConfigureAwait(true);
        return HandleResult(result);
    }

    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.EditPrice,
        Permissions.Order.ProductManagement.EditPrice)]
    [HttpPatch]
    [ProducesResponseType(typeof(ProductVariantLiteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateVariantPriceAsync(
        int variantId,
        [FromBody] UpdateVariantPriceCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateVariantPriceCommand() { Price = request.Price, VariantId = variantId },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.EditPrice,
        Permissions.Order.ProductManagement.EditPrice)]
    [ProducesResponseType(typeof(List<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateManyVariantPricesAsync(
        [FromBody] UpdateManyVariantPricesCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateManyVariantPricesCommand() { Ids = request.Ids, Price = request.Price },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.ChangeStatus,
        Permissions.Order.ProductManagement.ChangeStatus)]
    [ProducesResponseType(typeof(ProductDetailForManagerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductStatusAsync(
        int id,
        [FromBody] UpdateProductStatusCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateProductStatusCommand() { Id = id, StatusId = request.StatusId },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.ChangeStatus,
        Permissions.Order.ProductManagement.ChangeStatus)]
    [ProducesResponseType(typeof(List<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateManyProductStatusesAsync(
        [FromBody] UpdateManyProductStatusesCommand request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateManyProductStatusesCommand() { Ids = request.Ids, StatusId = request.StatusId },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ProductStoreDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductDetailBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductStoreDetailBySlugQuery(slug), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(Dictionary<string, string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAttributeLabelsAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductAttributeLabelsQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(List<VariantCartDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVariantCartDetailsBatchAsync(
        [FromBody] List<int> variantIds,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetVariantCartDetailsBatchQuery { VariantIds = variantIds },
            cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> SetCompatibilityAsync(
        int id,
        [FromBody] SetProductCompatibilityCommand request,
        CancellationToken cancellationToken)
    {
        var command = request with { ProductId = id };
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> AttachTechnologiesAsync(
        int id,
        [FromBody] AttachTechnologiesCommand request,
        CancellationToken cancellationToken)
    {
        var command = request with { ProductId = id };
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> UploadContentImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadProductContentImageCommand { File = file };
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(true);
        return Ok(result);
    }
}

