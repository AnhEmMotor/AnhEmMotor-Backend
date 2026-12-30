using Application.Common.Models;
using Application.Interfaces.Repositories.InventoryLedger;
using Application.Interfaces.Services.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Application.Features.InventoryLedgers.Queries.ExportInventoryLedger
{
    public class ExportInventoryLedgerQueryHandler(
        IInventoryLedgerRepository ledgerRepository,
        IInventoryLedgerExcelService excelService) : IRequestHandler<ExportInventoryLedgerQuery, Result<FileStreamResult>>
    {
        public async Task<Result<FileStreamResult>> Handle(
            ExportInventoryLedgerQuery request,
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
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var pattern = $"%{request.SearchTerm.Trim()}%";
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
            var items = await query
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            if (!items.Any())
            {
                return Result<FileStreamResult>.Failure("Không có dữ liệu sổ cái tồn kho trong khoảng thời gian này.");
            }
            var content = excelService.ExportInventoryLedger(items, request.StartDate, request.EndDate);
            var fileResult = new FileStreamResult(
                content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"So_cai_ton_kho_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            return Result<FileStreamResult>.Success(fileResult);
        }
    }
}
