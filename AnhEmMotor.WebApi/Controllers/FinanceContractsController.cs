using Application.ApiContracts.FinanceContract.Requests;
using Application.Common.Models;
using Application.Features.FinanceContracts.Commands.CreateFinanceContract;
using Application.Features.FinanceContracts.Commands.DeleteFinanceContract;
using Application.Features.FinanceContracts.Commands.UpdateCavetState;
using Application.Features.FinanceContracts.Commands.UpdateDisbursementPayment;
using Application.Features.FinanceContracts.Commands.UpdateFinanceContract;
using Application.Features.FinanceContracts.Commands.UploadDisbursementEvidence;
using Application.Features.FinanceContracts.Queries.GetFinanceContractDetail;
using Application.Features.FinanceContracts.Queries.GetFinanceContractsList;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;
using WebAPI.Models;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class FinanceContractsController(ISender sender) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Admin.FinanceContractManagement.View)]
    public async Task<IActionResult> GetFinanceContractsList([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetFinanceContractsListQuery { SieveModel = sieveModel };
        var result = await sender.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet(Name = "GetFinanceContractDetail")]
    [HasPermission(Permissions.Admin.FinanceContractManagement.View)]
    public async Task<IActionResult> GetFinanceContractDetail([FromQuery] Guid financeContractId, CancellationToken cancellationToken)
    {
        var query = new GetFinanceContractDetailQuery(
            new GetFinanceContractDetailRequest(financeContractId),
            Guid.Empty);
        var result = await sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Create)]
    public async Task<IActionResult> CreateFinanceContract([FromBody] CreateFinanceContractRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateFinanceContractCommand(request, Guid.Empty);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetFinanceContractDetail), new { financeContractId = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    public async Task<IActionResult> UpdateFinanceContract([FromQuery] Guid financeContractId, [FromBody] UpdateFinanceContractRequest request, CancellationToken cancellationToken)
    {
        request.Id = financeContractId;
        var command = new UpdateFinanceContractCommand(financeContractId, request, Guid.Empty);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpDelete]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Delete)]
    public async Task<IActionResult> DeleteFinanceContract([FromQuery] Guid financeContractId, CancellationToken cancellationToken)
    {
        var command = new DeleteFinanceContractCommand(financeContractId);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    public async Task<IActionResult> UpdateDisbursementPayment([FromQuery] Guid financeContractId, [FromBody] UpdateDisbursementPaymentRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateDisbursementPaymentCommand(financeContractId, request, Guid.Empty), cancellationToken);
        return Ok(new { success = true });
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    public async Task<IActionResult> UpdateCavetState([FromQuery] Guid financeContractId, [FromBody] UpdateCavetStateRequest request, CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateCavetStateCommand(financeContractId, request, Guid.Empty), cancellationToken);
        return Ok(new { success = true });
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    public async Task<IActionResult> UploadDisbursementEvidence([FromQuery] Guid financeContractId, [FromForm] UploadDisbursementEvidenceForm form, CancellationToken cancellationToken)
    {
        if (form?.File == null)
            return BadRequest(new { success = false, message = "File is required" });
        using var stream = form.File.OpenReadStream();
        await sender.Send(
            new UploadDisbursementEvidenceCommand(
                financeContractId,
                new UploadDisbursementEvidenceRequest { FileContent = stream, FileName = form.File.FileName },
                Guid.Empty),
            cancellationToken);
        return Ok(new { success = true });
    }
}
