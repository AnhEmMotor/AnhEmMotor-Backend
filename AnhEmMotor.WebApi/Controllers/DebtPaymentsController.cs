using Application.ApiContracts.DebtPayment.Requests;
using Application.ApiContracts.DebtPayment.Responses;
using Application.Common.Models;
using Application.Features.DebtPayments.Commands.PaySupplierDebt;
using Application.Features.DebtPayments.Commands.UpdateDebtProofImages;
using Application.Features.DebtPayments.Commands.UploadDebtProofImage;
using Application.Features.DebtPayments.Queries.ExportSupplierDebts;
using Application.Features.DebtPayments.Queries.GetDebtLogProofImages;
using Application.Features.DebtPayments.Queries.GetDebtLogsMissingProofs;
using Application.Features.DebtPayments.Queries.GetReceiptsWithDebtBySupplierId;
using Application.Features.DebtPayments.Queries.GetSupplierDebtLogs;
using Application.Features.DebtPayments.Queries.GetSuppliersWithDebt;
using Application.Features.DebtPayments.Queries.ViewDebtProofImage;
using Asp.Versioning;
using Domain.Constants.Permission;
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
public class DebtPaymentsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(typeof(PagedResult<SupplierDebtResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSuppliersWithDebtAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetSuppliersWithDebtQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportSupplierDebtsAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportSupplierDebtsQuery(), cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(typeof(List<InventoryReceiptDebtLineResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReceiptsWithDebtBySupplierIdAsync(
        [FromRoute] int supplierId,
        CancellationToken cancellationToken)
    {
        var query = new GetReceiptsWithDebtBySupplierIdQuery { SupplierId = supplierId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.Create,
        Permissions.Accountant.DebtPaymentManagement.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PaySupplierDebtAsync(
        [FromRoute] int supplierId,
        [FromBody] PaySupplierDebtRequest request,
        CancellationToken cancellationToken)
    {
        var command = new PaySupplierDebtCommand
        {
            SupplierId = supplierId,
            Amount = request.Amount,
            ProofImageUrls = request.ProofImageUrls
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(typeof(List<SupplierDebtLogResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSupplierDebtLogsAsync(
        [FromRoute] int supplierId,
        CancellationToken cancellationToken)
    {
        var query = new GetSupplierDebtLogsQuery { SupplierId = supplierId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.Create,
        Permissions.Accountant.DebtPaymentManagement.Create)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadDebtProofImageResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadDebtProofImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadDebtProofImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ViewDebtProofImageAsync(
        [FromRoute] int mediaFileId,
        CancellationToken cancellationToken)
    {
        var query = new ViewDebtProofImageQuery { MediaFileId = mediaFileId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        if (result.IsFailure)
        {
            return HandleResult(result);
        }
        return File(result.Value.Content, result.Value.ContentType);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(typeof(PagedResult<SupplierDebtLogResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDebtLogsMissingProofsAsync(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetDebtLogsMissingProofsQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.View,
        Permissions.Accountant.DebtPaymentManagement.View)]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDebtLogProofImagesAsync(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDebtLogProofImagesQuery { DebtLogId = id }, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut]
    [RequiresAnyPermissions(
        Permissions.Warehouse.DebtPaymentManagement.Create,
        Permissions.Accountant.DebtPaymentManagement.Create)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateDebtProofImagesAsync(
        int id,
        [FromBody] UpdateDebtProofImagesRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateDebtProofImagesCommand { DebtLogId = id, ProofImageUrls = request.ProofImageUrls };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }
}
