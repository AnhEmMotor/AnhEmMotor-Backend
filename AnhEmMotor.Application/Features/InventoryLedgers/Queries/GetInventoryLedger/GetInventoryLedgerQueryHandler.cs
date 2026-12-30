using Application.ApiContracts.InventoryLedger.Responses;
using Application.Common.Models;
using Application.Interfaces.Repositories.InventoryLedger;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Application.Features.InventoryLedgers.Queries.GetInventoryLedger
{
    public class GetInventoryLedgerQueryHandler(IInventoryLedgerRepository ledgerRepository) : IRequestHandler<GetInventoryLedgerQuery, Result<List<InventoryLedgerResponse>>>
    {
        public async Task<Result<List<InventoryLedgerResponse>>> Handle(
            GetInventoryLedgerQuery request,
            CancellationToken cancellationToken)
        {
            var query = ledgerRepository.GetQueryableWithDetails();
            if (!string.IsNullOrWhiteSpace(request.Type) &&
                !string.Equals(request.Type, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(request.Type, "IMPORT", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => x.ImportQty > 0);
                } else if (string.Equals(request.Type, "EXPORT", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => x.ExportQty > 0);
                } else if (string.Equals(request.Type, "ADJUST", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(x => x.ImportQty == 0 && x.ExportQty == 0);
                }
            }
            if (request.StartDate.HasValue)
            {
                query = query.Where(x => x.TransactionDate >= request.StartDate.Value);
            }
            if (request.EndDate.HasValue)
            {
                query = query.Where(x => x.TransactionDate <= request.EndDate.Value);
            }
            if (!string.IsNullOrWhiteSpace(request.SearchQuery))
            {
                var pattern = $"%{request.SearchQuery.Trim()}%";
                query = query.Where(
                    x => (x.DocumentCode != null && EF.Functions.Like(x.DocumentCode, pattern)) ||
                        (x.PartnerName != null && EF.Functions.Like(x.PartnerName, pattern)) ||
                        (x.ProductVariant != null &&
                            x.ProductVariant.Product != null &&
                            EF.Functions.Like(x.ProductVariant.Product.Name, pattern)) ||
                        (x.ProductVariant != null &&
                            x.ProductVariant.VariantName != null &&
                            EF.Functions.Like(x.ProductVariant.VariantName, pattern)) ||
                        (x.ProductVariantColor != null &&
                            x.ProductVariantColor.ColorName != null &&
                            EF.Functions.Like(x.ProductVariantColor.ColorName, pattern)));
            }
            var response = await query.Select(
                x => new InventoryLedgerResponse
                {
                    Id = x.Id,
                    Date = x.TransactionDate,
                    VoucherCode = x.DocumentCode,
                    Type = x.ImportQty > 0 ? "IMPORT" : (x.ExportQty > 0 ? "EXPORT" : "ADJUST"),
                    ProductName = x.ProductVariant != null && x.ProductVariant.Product != null ? x.ProductVariant.Product.Name ?? string.Empty : string.Empty,
                    VariantName = x.ProductVariant != null ? x.ProductVariant.VariantName ?? string.Empty : string.Empty,
                    ColorName = x.ProductVariantColor != null ? x.ProductVariantColor.ColorName : null,
                    Partner = x.PartnerName,
                    ImportQty = x.ImportQty,
                    ExportQty = x.ExportQty,
                    UnitPrice = x.UnitPrice,
                    TotalAmount = x.TotalAmount,
                    Balance = x.StockAfter
                })
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            return Result<List<InventoryLedgerResponse>>.Success(response);
        }
    }
}
