using Application.ApiContracts.PurchaseInvoice.Requests;
using Application.ApiContracts.PurchaseInvoice.Responses;
using Application.Common.Models;
using Application.Features.PurchaseInvoices.Commands.CreatePurchaseInvoice;
using Application.Features.PurchaseInvoices.Queries.GetPurchaseInvoiceById;
using Application.Features.PurchaseInvoices.Queries.GetPurchaseInvoices;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1
{
    [Route("[controller]/[action]")]
    public class PurchaseInvoicesController(IMediator mediator) : ApiController
    {
        [HttpPost]
        [HasPermission(PurchaseInvoices.Create)]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseInvoiceRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new CreatePurchaseInvoiceCommand
                {
                    PurchaseRequestId = request.PurchaseRequestId,
                    InvoiceNumber = request.InvoiceNumber,
                    InvoiceDate = request.InvoiceDate,
                    DueDate = request.DueDate,
                    SupplierId = request.SupplierId,
                    SupplierName = request.SupplierName,
                    SupplierPhone = request.SupplierPhone,
                    SupplierAddress = request.SupplierAddress,
                    SupplierTaxCode = request.SupplierTaxCode,
                    CustomerName = request.CustomerName,
                    CustomerPhone = request.CustomerPhone,
                    CustomerAddress = request.CustomerAddress,
                    CustomerIdCard = request.CustomerIdCard,
                    PaymentMethod = request.PaymentMethod,
                    Notes = request.Notes,
                    Items = request.Items,
                },
                cancellationToken);
            return HandleCreated(result);
        }

        [HttpGet]
        [HasPermission(PurchaseInvoices.View)]
        public async Task<IActionResult> GetAll([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetPurchaseInvoicesQuery { SieveModel = sieveModel },
                cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [HasPermission(PurchaseInvoices.View)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetPurchaseInvoiceByIdQuery(id), cancellationToken);
            return HandleResult(result);
        }
    }
}
