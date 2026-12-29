using Application.ApiContracts.SupplierContracts.Requests;
using Application.ApiContracts.SupplierContracts.Responses;
using Application.Common.Models;
using Application.Features.SupplierContracts.Commands.CreateSupplierContract;
using Application.Features.SupplierContracts.Commands.DeleteSupplierContract;
using Application.Features.SupplierContracts.Commands.RestoreSupplierContract;
using Application.Features.SupplierContracts.Commands.UpdateSupplierContract;
using Application.Features.SupplierContracts.Commands.UploadSupplierContractFile;
using Application.Features.SupplierContracts.Queries.GetDeletedSupplierContractsList;
using Application.Features.SupplierContracts.Queries.GetSupplierContractAuditLogs;
using Application.Features.SupplierContracts.Queries.GetSupplierContractById;
using Application.Features.SupplierContracts.Queries.GetSupplierContractsList;
using Application.Features.SupplierContracts.Queries.GetSupplierContractStatistics;
using Application.Features.Suppliers.Queries.GetSuppliersList;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class SupplierContractsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Warehouse.SupplierManagement.View, Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> GetSupplierContracts([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetSupplierContractsListQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> GetDeletedSupplierContracts([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetDeletedSupplierContractsListQuery { SieveModel = sieveModel };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = SupplierContract.GetById)]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> GetSupplierContractById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetSupplierContractByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> GetSupplierContractAuditLogs(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetSupplierContractAuditLogsQuery { SupplierContractId = id };
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.Create, Permissions.Accountant.SupplierContractManagement.Create)]
    public async Task<IActionResult> CreateSupplierContract([FromBody] CreateSupplierContractCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return HandleCreated(
            result,
            SupplierContract.GetById,
            new { id = result.IsSuccess ? result.Value?.Id : Guid.Empty });
    }

    [HttpPut]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.Edit, Permissions.Accountant.SupplierContractManagement.Edit)]
    public async Task<IActionResult> UpdateSupplierContract(Guid id, [FromBody] UpdateSupplierContractRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateSupplierContractCommand(id, request);
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.Edit, Permissions.Accountant.SupplierContractManagement.Edit)]
    public async Task<IActionResult> UpdateSupplierContractStatus([FromQuery] Guid id, [FromQuery] short status, CancellationToken cancellationToken)
    {
        var statusText = EN_SupplierContract_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Application.Common.Models.Result.Failure(Application.Common.Models.Error.BadRequest($"Trạng thái '{status}' không hợp lệ.", "status")));
        }
        var command = new UpdateSupplierContractCommand(id, new UpdateSupplierContractRequest { Status = statusText });
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.Edit, Permissions.Accountant.SupplierContractManagement.Edit)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<IActionResult> UploadSupplierContractFile(Guid id, IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "File hợp đồng trống hoặc không hợp lệ." });
        await using var stream = file.OpenReadStream();
        var result = await mediator.Send(new UploadSupplierContractFileCommand(id, stream, file.FileName), cancellationToken);
        return result.IsSuccess ? Ok(new { contractFilePath = result.Value }) : HandleResult(result);
    }

    [HttpDelete]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.Delete, Permissions.Accountant.SupplierContractManagement.Delete)]
    public async Task<IActionResult> DeleteSupplierContract(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteSupplierContractCommand(id);
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.Delete, Permissions.Accountant.SupplierContractManagement.Delete)]
    public async Task<IActionResult> RestoreSupplierContract(Guid id, CancellationToken cancellationToken)
    {
        var command = new RestoreSupplierContractCommand(id);
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Warehouse.SupplierManagement.View, Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> GetSupplierContractStatistics(CancellationToken cancellationToken)
    {
        var query = new GetSupplierContractStatisticsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Warehouse.SupplierManagement.View, Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> GetSuppliersForSelect(CancellationToken cancellationToken)
    {
        var query = new GetSuppliersListQuery { SieveModel = new SieveModel { PageSize = 1000, Page = 1 } };
        var result = await mediator.Send(query, cancellationToken);
        if (!result.IsSuccess || result.Value?.Items == null)
            return Ok(new List<object>());
        var selectList = result.Value.Items.Select(s => new { id = s.Id, name = s.Name }).Cast<object>().ToList();
        return Ok(selectList);
    }
}
