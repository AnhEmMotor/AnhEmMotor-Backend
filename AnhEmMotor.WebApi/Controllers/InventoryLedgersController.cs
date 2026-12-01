using Application.ApiContracts.InventoryLedger.Responses;
using Application.Common.Models;
using Application.Features.InventoryLedgers.Queries.ExportInventoryLedger;
using Application.Features.InventoryLedgers.Queries.GetInventoryLedger;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route("[controller]/[action]")]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public class InventoryLedgersController(IMediator mediator) : ApiController
    {
        [HttpGet]
        [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
        [ProducesResponseType(typeof(List<InventoryLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInventoryLedgerAsync(
            [FromQuery] GetInventoryLedgerQuery query,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportInventoryLedgerAsync(
            [FromQuery] ExportInventoryLedgerQuery query,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
            return HandleResult(result);
        }
    }
}
