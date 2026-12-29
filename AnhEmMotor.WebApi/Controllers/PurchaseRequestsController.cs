using Application.ApiContracts.PurchaseRequest.Requests;
using Application.ApiContracts.PurchaseRequest.Responses;
using Application.Common.Models;
using Application.Features.PurchaseRequests.Commands.ApproveRejectPurchaseRequest;
using Application.Features.PurchaseRequests.Commands.CloneManyPurchaseRequests;
using Application.Features.PurchaseRequests.Commands.CreatePurchaseRequest;
using Application.Features.PurchaseRequests.Commands.DeleteManyPurchaseRequests;
using Application.Features.PurchaseRequests.Commands.DeletePurchaseRequest;
using Application.Features.PurchaseRequests.Commands.ImportPurchaseRequests;
using Application.Features.PurchaseRequests.Commands.RestoreManyPurchaseRequests;
using Application.Features.PurchaseRequests.Commands.RestorePurchaseRequest;
using Application.Features.PurchaseRequests.Commands.SendPurchaseRequest;
using Application.Features.PurchaseRequests.Commands.UpdatePurchaseRequest;
using Application.Features.PurchaseRequests.Queries.ExportPurchaseRequests;
using Application.Features.PurchaseRequests.Queries.GetApprovedPurchaseRequestById;
using Application.Features.PurchaseRequests.Queries.GetApprovedPurchaseRequests;
using Application.Features.PurchaseRequests.Queries.GetDeletedPurchaseRequestsList;
using Application.Features.PurchaseRequests.Queries.GetImportPurchaseRequestTemplate;
using Application.Features.PurchaseRequests.Queries.GetPurchaseRequestAuditLogs;
using Application.Features.PurchaseRequests.Queries.GetPurchaseRequestById;
using Application.Features.PurchaseRequests.Queries.GetPurchaseRequests;
using Application.Features.PurchaseRequests.Queries.GetPurchaseRequestStatusList;
using Domain.Constants.Permission;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1
{
    [Route("[controller]/[action]")]
    public class PurchaseRequestsController(IMediator mediator) : ApiController
    {
        [HttpPost]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Create)]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseRequestCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new CreatePurchaseRequestCommand { Note = command.Note, Items = command.Items, },
                cancellationToken);
            return HandleResult(result);
        }

        [HttpPut]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Edit)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePurchaseRequestCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new UpdatePurchaseRequestCommand { Id = id, Note = command.Note, Items = command.Items },
                cancellationToken);
            return HandleResult(result);
        }

        [HttpDelete]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Delete)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeletePurchaseRequestCommand(id), cancellationToken);
            return HandleResult(result);
        }

        [HttpPost]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Send)]
        public async Task<IActionResult> Send(int id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new SendPurchaseRequestCommand(id), cancellationToken);
            return HandleResult(result);
        }

        [HttpPatch]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.ApproveReject)]
        public async Task<IActionResult> ApproveReject([FromQuery] int id, [FromQuery] short status, CancellationToken cancellationToken)
        {
            var statusText = EN_PurchaseRequest_StatusExtensions.ToDbStatus(status);
            if (statusText is null)
            {
                return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status}' không hợp lệ. Chỉ chấp nhận: 2 (Approve), 3 (Reject).", "status")));
            }
            var result = await mediator.Send(new ApproveRejectPurchaseRequestCommand(id, statusText), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [RequiresAnyPermissions(Permissions.Warehouse.PurchaseRequestManagement.View, Permissions.Warehouse.PurchaseRequestManagement.Create, Permissions.Warehouse.PurchaseRequestManagement.Edit)]
        public async Task<IActionResult> GetPurchaseRequestStatuses(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetPurchaseRequestStatusListQuery(), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
        public async Task<IActionResult> GetAll([FromQuery] SieveModel sieveModel, [FromQuery] short? status, CancellationToken cancellationToken)
        {
            if (status.HasValue)
            {
                var statusText = EN_PurchaseRequest_StatusExtensions.ToDbStatus(status.Value);
                if (statusText is null)
                {
                    return HandleResult(Result.Failure(Error.BadRequest($"Trạng thái '{status.Value}' không hợp lệ.", "status")));
                }
                sieveModel.Filters = string.IsNullOrWhiteSpace(sieveModel.Filters)
                    ? $"Status=={statusText}"
                    : $"{sieveModel.Filters},Status=={statusText}";
            }
            var result = await mediator.Send(
                new GetPurchaseRequestsQuery { SieveModel = sieveModel },
                cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Create, Permissions.Warehouse.ReceiptManagement.Edit)]
        public async Task<IActionResult> GetApproved([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetApprovedPurchaseRequestsQuery { SieveModel = sieveModel },
                cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [RequiresAnyPermissions(Permissions.Warehouse.ReceiptManagement.Create, Permissions.Warehouse.ReceiptManagement.Edit)]
        public async Task<IActionResult> GetApprovedById(int id, [FromQuery] int? excludePurchaseOrderId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetApprovedPurchaseRequestByIdQuery(id, excludePurchaseOrderId), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetPurchaseRequestByIdQuery(id), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
        public async Task<IActionResult> GetPurchaseRequestAuditLogs(int id, CancellationToken cancellationToken)
        {
            var query = new GetPurchaseRequestAuditLogsQuery { Id = id };
            var result = await mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpDelete]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Delete)]
        public async Task<IActionResult> DeleteManyPurchaseRequests([FromBody] DeleteManyPurchaseRequestsCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Delete)]
        public async Task<IActionResult> RestorePurchaseRequest(int id, CancellationToken cancellationToken)
        {
            var command = new RestorePurchaseRequestCommand { Id = id };
            var result = await mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Delete)]
        public async Task<IActionResult> RestoreManyPurchaseRequests([FromBody] RestoreManyPurchaseRequestsCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Create)]
        public async Task<IActionResult> CloneManyPurchaseRequests([FromBody] CloneManyPurchaseRequestsCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Create)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportPurchaseRequests([FromForm] ImportPurchaseRequestsCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Create)]
        public async Task<IActionResult> GetImportTemplate(CancellationToken cancellationToken)
        {
            var query = new GetImportPurchaseRequestTemplateQuery();
            var result = await mediator.Send(query, cancellationToken);
            if (result.IsSuccess)
            {
                return File(
                    result.Value,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Mau_nhap_yeu_cau_mua_hang.xlsx");
            }
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
        public async Task<IActionResult> ExportPurchaseRequests([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
        {
            var query = new ExportPurchaseRequestsQuery { SieveModel = sieveModel };
            var result = await mediator.Send(query, cancellationToken);
            return File(
                result,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Danh_sach_yeu_cau_mua_hang.xlsx");
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
        public async Task<IActionResult> GetDeletedPurchaseRequests([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
        {
            var query = new GetDeletedPurchaseRequestsListQuery { SieveModel = sieveModel };
            var result = await mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
