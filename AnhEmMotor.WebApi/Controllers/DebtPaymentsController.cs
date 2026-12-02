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
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class DebtPaymentsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetSuppliersWithDebt([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetSuppliersWithDebtQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> ExportSupplierDebts(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportSupplierDebtsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetReceiptsWithDebtBySupplierId([FromQuery] int supplierId, CancellationToken cancellationToken)
    {
        var query = new GetReceiptsWithDebtBySupplierIdQuery { SupplierId = supplierId };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.Create, Permissions.Accountant.DebtPaymentManagement.Create)]
    public async Task<IActionResult> PaySupplierDebt([FromQuery] int supplierId, [FromBody] PaySupplierDebtRequest request, CancellationToken cancellationToken)
    {
        var command = new PaySupplierDebtCommand
        {
            SupplierId = supplierId,
            Amount = request.Amount,
            ProofImageUrls = request.ProofImageUrls
        };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetSupplierDebtLogs([FromQuery] int supplierId, CancellationToken cancellationToken)
    {
        var query = new GetSupplierDebtLogsQuery { SupplierId = supplierId };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.Create, Permissions.Accountant.DebtPaymentManagement.Create)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadDebtProofImage(IFormFile file, CancellationToken cancellationToken)
    {
        var command = new UploadDebtProofImageCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> ViewDebtProofImage([FromQuery] int mediaFileId, CancellationToken cancellationToken)
    {
        var query = new ViewDebtProofImageQuery { MediaFileId = mediaFileId };
        var result = await mediator.Send(query, cancellationToken);
        if (result.IsFailure)
        {
            return HandleResult(result);
        }
        return File(result.Value.Content, result.Value.ContentType);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetDebtLogsMissingProofs([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDebtLogsMissingProofsQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.View, Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetDebtLogProofImages(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDebtLogProofImagesQuery { DebtLogId = id }, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.DebtPaymentManagement.Create, Permissions.Accountant.DebtPaymentManagement.Create)]
    public async Task<IActionResult> UpdateDebtProofImages(int id, [FromBody] UpdateDebtProofImagesRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateDebtProofImagesCommand { DebtLogId = id, ProofImageUrls = request.ProofImageUrls };
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
