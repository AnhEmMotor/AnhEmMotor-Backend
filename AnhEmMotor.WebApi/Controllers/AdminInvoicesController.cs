using Application.ApiContracts.Admin.Invoices;
using Application.Common.Models;
using Application.Features.Admin.Invoices.Commands.CreateAdminInvoice;
using Application.Features.Admin.Invoices.Commands.UpdateAdminInvoice;
using Application.Features.Admin.Invoices.Commands.UpdateInvoiceStatus;
using Application.Features.Admin.Invoices.Queries.GetAdminInvoiceDetail;
using Application.Features.Admin.Invoices.Queries.GetAdminInvoices;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class AdminInvoicesController(IMediator mediator) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetInvoices([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetAdminInvoicesQuery(sieveModel);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet(Name = nameof(GetInvoiceDetail))]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetInvoiceDetail(int id, CancellationToken cancellationToken)
    {
        var query = new GetAdminInvoiceDetailQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.Create)]
    public async Task<IActionResult> CreateInvoice([FromBody] CreateAdminInvoiceRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateAdminInvoiceCommand(request);
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(
            result,
            nameof(GetInvoiceDetail),
            new { id = result.IsSuccess ? result.Value?.Id : 0 });
    }

    [HttpPut]
    [HasPermission(Permissions.Order.OrderManagement.Edit)]
    public async Task<IActionResult> UpdateInvoice(int id, [FromBody] UpdateAdminInvoiceRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateAdminInvoiceCommand(id, request);
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Order.OrderManagement.ChangeStatus)]
    public async Task<IActionResult> UpdateInvoiceStatus(int id, [FromBody] UpdateInvoiceStatusRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateInvoiceStatusCommand(id, request);
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
