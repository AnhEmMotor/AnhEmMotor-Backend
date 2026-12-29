using Application.Common.Models;
using Application.Features.Products.Commands.AttachTechnologies;
using Application.Features.Products.Commands.CreateProduct;
using Application.Features.Products.Commands.DeleteManyProducts;
using Application.Features.Products.Commands.DeleteProduct;
using Application.Features.Products.Commands.RestoreManyProducts;
using Application.Features.Products.Commands.RestoreProduct;
using Application.Features.Products.Commands.SetProductCompatibility;
using Application.Features.Products.Commands.UpdateManyProductStatuses;
using Application.Features.Products.Commands.UpdateProduct;
using Application.Features.Products.Commands.UpdateProductStatus;
using Application.Features.Products.Commands.UploadProductContentImage;
using Application.Features.Products.Queries.CheckSlugAvailability;
using Application.Features.Products.Queries.ExportProducts;
using Application.Features.Products.Queries.GetDeletedProductsList;
using Application.Features.Products.Queries.GetProductsListForManager;
using Application.Models.Request;
using Domain.Constants;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class ProductController(ISender sender, IS_Product s_Product) : ApiController
{
    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> Create([FromQuery] MReq_Product request)
    {
        var res = await s_Product.Create(request);
        return Ok(res);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> Update([FromQuery] MReq_Product request)
    {
        var res = await s_Product.Update(request);
        return Ok(res);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> Delete([FromQuery] int id)
    {
        var res = await s_Product.Delete(id);
        return Ok(res);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var res = await s_Product.GetById(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_Product_FullParam request)
    {
        var res = await s_Product.GetListByFullParam(request);
        return Ok(res);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetProductsForManager([FromQuery] SieveModel request, [FromQuery] short? status, CancellationToken cancellationToken)
    {
        if (status.HasValue)
        {
            var statusText = EN_Product_StatusExtensions.ToDbStatus(status.Value);
            if (statusText is null)
            {
                return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status.Value}' không hợp lệ. Chỉ chấp nhận: 0 (OutOfBusiness), 1 (ForSale).", "status")));
            }
            request.Filters = string.IsNullOrWhiteSpace(request.Filters)
                ? $"StatusId=={statusText}"
                : $"{request.Filters},StatusId=={statusText}";
        }
        var query = GetProductsListForManagerQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetDeletedProducts([FromQuery] SieveModel request, CancellationToken cancellationToken)
    {
        var query = GetDeletedProductsListQuery.FromRequest(request);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> ExportProducts([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new ExportProductsQuery { SieveModel = sieveModel };
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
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

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create, Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> CheckSlugAvailability([FromQuery] string slug, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CheckSlugAvailabilityQuery() { Slug = slug }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(request, cancellationToken);
        return HandleCreated(
            result,
            Product.GetVariantByIdForManager,
            new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var command = request with { Id = id };
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteProductCommand() { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> DeleteProducts([FromBody] DeleteManyProductsCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteManyProductsCommand() { Ids = request.Ids }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> RestoreProduct(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RestoreProductCommand() { Id = id }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Delete, Permissions.Order.ProductManagement.Delete)]
    public async Task<IActionResult> RestoreProducts([FromBody] RestoreManyProductsCommand request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RestoreManyProductsCommand() { Ids = request.Ids }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.ChangeStatus, Permissions.Order.ProductManagement.ChangeStatus)]
    public async Task<IActionResult> UpdateProductStatus([FromQuery] int id, [FromQuery] short status, CancellationToken cancellationToken)
    {
        var statusText = EN_Product_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status}' không hợp lệ. Chỉ chấp nhận: 0 (OutOfBusiness), 1 (ForSale).", "status")));
        }
        var result = await sender.Send(new UpdateProductStatusCommand() { Id = id, StatusId = statusText }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.ChangeStatus, Permissions.Order.ProductManagement.ChangeStatus)]
    public async Task<IActionResult> UpdateManyProductStatuses([FromQuery] short status, [FromBody] UpdateManyProductStatusesCommand request, CancellationToken cancellationToken)
    {
        var statusText = EN_Product_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status}' không hợp lệ. Chỉ chấp nhận: 0 (OutOfBusiness), 1 (ForSale).", "status")));
        }
        var result = await sender.Send(new UpdateManyProductStatusesCommand() { Ids = request.Ids, StatusId = statusText }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> SetCompatibility(int id, [FromBody] SetProductCompatibilityCommand request, CancellationToken cancellationToken)
    {
        var command = request with { ProductId = id };
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> AttachTechnologies(int id, [FromBody] AttachTechnologiesCommand request, CancellationToken cancellationToken)
    {
        var command = request with { ProductId = id };
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit)]
    public async Task<IActionResult> UploadContentImage(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadProductContentImageCommand { File = file };
        var result = await sender.Send(command, cancellationToken);
        return Ok(result);
    }
}
