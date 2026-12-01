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
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Primitives;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;
using WebAPI.Models;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class FinanceContractsController(ISender sender) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Admin.FinanceContractManagement.View)]
    [ProducesResponseType(typeof(PagedResult<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetFinanceContractsList(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetFinanceContractsListQuery { SieveModel = sieveModel };
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet(Name = "GetFinanceContractDetail")]
    [HasPermission(Permissions.Admin.FinanceContractManagement.View)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetFinanceContractDetail(
        [FromRoute] Guid financeContractId,
        CancellationToken cancellationToken)
    {
        var query = new GetFinanceContractDetailQuery(
            new GetFinanceContractDetailRequest(financeContractId),
            Guid.Empty);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Create)]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateFinanceContract(
        [FromBody] CreateFinanceContractRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateFinanceContractCommand(request, Guid.Empty);
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetFinanceContractDetail), new { financeContractId = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateFinanceContract(
        [FromRoute] Guid financeContractId,
        [FromBody] UpdateFinanceContractRequest request,
        CancellationToken cancellationToken)
    {
        request.Id = financeContractId;
        var command = new UpdateFinanceContractCommand(financeContractId, request, Guid.Empty);
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpDelete]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteFinanceContract(
        [FromRoute] Guid financeContractId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteFinanceContractCommand(financeContractId);
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateDisbursementPayment(
        [FromRoute] Guid financeContractId,
        [FromBody] UpdateDisbursementPaymentRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new UpdateDisbursementPaymentCommand(financeContractId, request, Guid.Empty),
            cancellationToken)
            .ConfigureAwait(false);
        return Ok(new { success = true });
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateCavetState(
        [FromRoute] Guid financeContractId,
        [FromBody] UpdateCavetStateRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateCavetStateCommand(financeContractId, request, Guid.Empty), cancellationToken)
            .ConfigureAwait(false);
        return Ok(new { success = true });
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [HasPermission(Permissions.Admin.FinanceContractManagement.Edit)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UploadDisbursementEvidence(
        [FromRoute] Guid financeContractId,
        [FromForm] UploadDisbursementEvidenceForm form,
        CancellationToken cancellationToken)
    {
        if (form?.File == null)
            return BadRequest(new { success = false, message = "File is required" });
        using var stream = form.File.OpenReadStream();
        await sender.Send(
            new UploadDisbursementEvidenceCommand(
                financeContractId,
                new UploadDisbursementEvidenceRequest { FileContent = stream, FileName = form.File.FileName },
                Guid.Empty),
            cancellationToken)
            .ConfigureAwait(false);
        return Ok(new { success = true });
    }
}
