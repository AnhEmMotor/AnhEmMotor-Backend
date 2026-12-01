using Application.ApiContracts.Client.Invoices;
using Application.Interfaces.Repositories.Invoice;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace Application.Features.Client.Invoices
{
    public record GetMyInvoicesQuery(Guid UserId) : IRequest<List<InvoiceSummaryResponse>>;

    public record GetInvoiceDetailQuery(int Id) : IRequest<InvoiceDetailResponse?>;

    public class GetMyInvoicesHandler : IRequestHandler<GetMyInvoicesQuery, List<InvoiceSummaryResponse>>
    {
        private readonly IInvoiceReadRepository _repository;

        public GetMyInvoicesHandler(IInvoiceReadRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<InvoiceSummaryResponse>> Handle(
            GetMyInvoicesQuery request,
            CancellationToken cancellationToken)
        {
            var invoices = await _repository.GetByUserIdAsync(request.UserId.ToString(), cancellationToken);
            return invoices.Select(
                inv => new InvoiceSummaryResponse(inv.Id, inv.InvoiceNumber, inv.IssueDate, inv.TotalAmount, inv.Type))
                .ToList();
        }
    }

    public class GetInvoiceDetailHandler : IRequestHandler<GetInvoiceDetailQuery, InvoiceDetailResponse?>
    {
        private readonly IInvoiceReadRepository _repository;
        private readonly IConfiguration _configuration;

        public GetInvoiceDetailHandler(IInvoiceReadRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<InvoiceDetailResponse?> Handle(
            GetInvoiceDetailQuery request,
            CancellationToken cancellationToken)
        {
            var invoice = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (invoice == null)
                return null;
            var storageBaseUrl = (_configuration["Storage:BaseUrl"] ?? "https://storage.anhemmotor.vn").TrimEnd('/');
            return new InvoiceDetailResponse(
                invoice.Id,
                invoice.InvoiceNumber,
                invoice.IssueDate,
                invoice.TotalAmount,
                new List<InvoiceItemDto>
                {
                    new InvoiceItemDto(invoice.Type, 1, invoice.TotalAmount, invoice.TotalAmount)
                },
                $"{storageBaseUrl}/invoices/{invoice.InvoiceNumber.ToLower()}.pdf");
        }
    }
}
