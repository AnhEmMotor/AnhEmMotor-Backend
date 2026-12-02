using Application.ApiContracts.File.Requests;
using Application.ApiContracts.File.Responses;
using Application.Common.Models;
using Application.Features.Files.Commands.DeleteFile;
using Application.Features.Files.Commands.DeleteManyFiles;
using Application.Features.Files.Commands.RestoreFile;
using Application.Features.Files.Commands.RestoreManyFiles;
using Application.Features.Files.Commands.UploadBannerImage;
using Application.Features.Files.Commands.UploadManyProductImages;
using Application.Features.Files.Commands.UploadNewsImage;
using Application.Features.Files.Commands.UploadProductImage;
using Application.Features.Files.Queries.GetDeletedFilesList;
using Application.Features.Files.Queries.GetFileById;
using Application.Features.Files.Queries.GetFilesList;
using Application.Features.Files.Queries.ViewImage;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using SixLabors.ImageSharp;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class MediaFileController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetFiles([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetFilesListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetDeletedFiles([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDeletedFilesListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = MediaFile.GetById)]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> GetFileById(int id, CancellationToken cancellationToken)
    {
        var query = new GetFileByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> UploadProductImage(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadProductImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, MediaFile.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> UploadNewsImage(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadNewsImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, MediaFile.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> UploadBannerImage(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadBannerImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, MediaFile.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> UploadManyProductImages(List<IFormFile> files, CancellationToken cancellationToken)
    {
        var command = new UploadManyProductImagesCommand
        {
            Files =
                files.Select(f => new FileParameter { Content = f.OpenReadStream(), FileName = f.FileName }).ToList()
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> DeleteProductFile(string storagePath, CancellationToken cancellationToken)
    {
        var command = new DeleteProductImageCommand() { StoragePath = storagePath };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> DeleteFiles([FromBody] DeleteManyFilesCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> RestoreFile(string storagePath, CancellationToken cancellationToken)
    {
        var command = new RestoreFileCommand() with { StoragePath = storagePath };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.Edit, Permissions.Order.ProductManagement.Edit, Permissions.Warehouse.ProductManagement.Create, Permissions.Order.ProductManagement.Create)]
    public async Task<IActionResult> RestoreFiles([FromBody] RestoreManyFilesCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> UploadManualImage(IFormFile file, [FromQuery] string targetFileName, [FromServices] IWebHostEnvironment environment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        if (string.IsNullOrWhiteSpace(targetFileName))
        {
            return BadRequest(new ErrorResponse("Target file name is required."));
        }
        var webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;
        var manualsDir = Path.Combine(webRoot, "uploads", "manuals");
        if (!Directory.Exists(manualsDir))
        {
            Directory.CreateDirectory(manualsDir);
        }
        var ext = Path.GetExtension(file.FileName).ToLower();
        if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".webp")
        {
            return BadRequest(new ErrorResponse("Only image files (.png, .jpg, .jpeg, .webp) are allowed."));
        }
        var targetFile = Path.Combine(manualsDir, $"{targetFileName}.webp");
        try
        {
            using (var fileStream = new FileStream(targetFile, FileMode.Create))
            {
                await file.CopyToAsync(fileStream, cancellationToken);
            }
            var publicUrl = $"/api/v1/MediaFile/view-image/manuals/{targetFileName}.webp";
            return Ok(new { PublicUrl = publicUrl });
        } catch (Exception ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }

    [HttpGet]
    public async Task<IActionResult> ViewImageWithResize(string storagePath, [FromQuery] int? width, [FromQuery] bool download, CancellationToken cancellationToken)
    {
        var query = new ViewImageQuery { StoragePath = storagePath, Width = width };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }
}
