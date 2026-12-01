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
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using SixLabors.ImageSharp;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class MediaFileController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<MediaFileResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFilesAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetFilesListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.ProductManagement.View, Permissions.Order.ProductManagement.View)]
    [ProducesResponseType(typeof(PagedResult<MediaFileResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeletedFilesAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetDeletedFilesListQuery() { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet(Name = MediaFile.GetById)]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(MediaFileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFileByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = new GetFileByIdQuery() { Id = id };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(MediaFileResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadProductImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadProductImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, MediaFile.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(MediaFileResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadNewsImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadNewsImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, MediaFile.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(MediaFileResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadBannerImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        var command = new UploadBannerImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, MediaFile.GetById, new { id = result.IsSuccess ? result.Value.Id : null });
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(List<MediaFileResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadManyProductImagesAsync(
        List<IFormFile> files,
        CancellationToken cancellationToken)
    {
        var command = new UploadManyProductImagesCommand
        {
            Files =
                files.Select(f => new FileParameter { Content = f.OpenReadStream(), FileName = f.FileName }).ToList()
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProductFileAsync(string storagePath, CancellationToken cancellationToken)
    {
        var command = new DeleteProductImageCommand() { StoragePath = storagePath };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteFilesAsync(
        [FromBody] DeleteManyFilesCommand request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(MediaFileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreFileAsync(string storagePath, CancellationToken cancellationToken)
    {
        var command = new RestoreFileCommand() with { StoragePath = storagePath };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.ProductManagement.Edit,
        Permissions.Order.ProductManagement.Edit,
        Permissions.Warehouse.ProductManagement.Create,
        Permissions.Order.ProductManagement.Create)]
    [ProducesResponseType(typeof(List<MediaFileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreFilesAsync(
        [FromBody] RestoreManyFilesCommand request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadManualImageAsync(
        IFormFile file,
        [FromQuery] string targetFileName,
        [FromServices] IWebHostEnvironment environment,
        CancellationToken cancellationToken)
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
                await file.CopyToAsync(fileStream, cancellationToken).ConfigureAwait(false);
            }
            var publicUrl = $"/api/v1/MediaFile/view-image/manuals/{targetFileName}.webp";
            return Ok(new { PublicUrl = publicUrl });
        } catch (Exception ex)
        {
            return BadRequest(new ErrorResponse(ex.Message));
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ViewImageWithResizeAsync(
        string storagePath,
        [FromQuery] int? width,
        [FromQuery] bool download,
        CancellationToken cancellationToken)
    {
        var query = new ViewImageQuery { StoragePath = storagePath, Width = width };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
