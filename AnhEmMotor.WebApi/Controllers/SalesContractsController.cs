using Application.ApiContracts.SalesContracts.Requests;
using Application.ApiContracts.SalesContracts.Responses;
using Application.Common.Models;
using Application.Features.SalesContracts.Commands.CreateSalesContract;
using Application.Features.SalesContracts.Commands.DeleteSalesContract;
using Application.Features.SalesContracts.Commands.UpdateSalesContract;
using Application.Features.SalesContracts.Commands.UpdateSalesContractStatus;
using Application.Features.SalesContracts.Commands.UploadSalesContractScan;
using Application.Features.SalesContracts.Queries.GetSalesContractById;
using Application.Features.SalesContracts.Queries.GetSalesContractsList;
using Application.Features.SalesContracts.Queries.GetSalesContractStatistics;
using Asp.Versioning;
using Domain.Constants;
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
public class SalesContractsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<SalesContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetSalesContractsAsync(
        [FromQuery] SieveModel sieveModel,
        [FromQuery] string? keyword,
        CancellationToken cancellationToken)
    {
        var query = new GetSalesContractsListQuery { SieveModel = sieveModel, Keyword = keyword };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Order.ContractManagement.View)]
    [ProducesResponseType(typeof(SalesContractStatisticsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetStatisticsAsync(CancellationToken cancellationToken)
    {
        var query = new GetSalesContractStatisticsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet(Name = nameof(GetSalesContractByIdAsync))]
    [HasPermission(Permissions.Order.ContractManagement.View)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSalesContractByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetSalesContractByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ContractManagement.Create)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSalesContractAsync(
        [FromBody] CreateSalesContractRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateSalesContractCommand(request);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(
            result,
            nameof(GetSalesContractByIdAsync),
            new { id = result.IsSuccess ? result.Value?.Id : Guid.Empty });
    }

    [HttpPut]
    [HasPermission(Permissions.Order.ContractManagement.Edit)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSalesContractAsync(
        Guid id,
        [FromBody] UpdateSalesContractRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSalesContractCommand(id, request);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Order.ContractManagement.Edit)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSalesContractStatusAsync(
        Guid id,
        [FromBody] UpdateContractStatusRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSalesContractStatusCommand(id, request.Status, request.RejectReason);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ContractManagement.Edit)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitSalesContractForApprovalAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new UpdateSalesContractStatusCommand(id, SalesContractStatus.PendingApproval);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.ContractManagement.Edit)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApproveSalesContractAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new UpdateSalesContractStatusCommand(id, SalesContractStatus.Approved, IsAdminApproval: true);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.ContractManagement.Edit)]
    [ProducesResponseType(typeof(SalesContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RejectSalesContractAsync(
        Guid id, 
        [FromBody] RejectContractRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateSalesContractStatusCommand(id, SalesContractStatus.Rejected, request.RejectReason, IsAdminApproval: true);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ContractManagement.Edit)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadSalesContractScanAsync(
        Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "File hợp đồng trống hoặc không hợp lệ." });
        await using var stream = file.OpenReadStream();
        var result = await mediator.Send(
            new UploadSalesContractScanCommand(id, stream, file.FileName),
            cancellationToken)
            .ConfigureAwait(false);
        return result.IsSuccess ? Ok(new { scannedFileUrl = result.Value }) : HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Order.ContractManagement.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSalesContractAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteSalesContractCommand(id);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
