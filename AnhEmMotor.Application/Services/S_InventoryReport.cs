using Application.ApiContracts.InventoryReport.Responses;
using Application.Common.Models;
using Application.Interfaces.Repositories.InventoryOnHand;
using Application.Interfaces.Repositories.InventoryReceipt;
using Application.Interfaces.Repositories.Product;
using Application.Interfaces.Services.Excel;
using Application.Models.Common;
using Application.Models.Request;
using Domain.Constants.InventoryReceipt;
using Domain.Constants.Order;
using Domain.Primitives;

namespace Infrastructure.Services;

public interface IS_InventoryReport
{
    public Task<ResponseData<PagedResult<InventoryReportSummaryResponse>>> GetInventoryReportSummary(MReq_InventoryReport_Summary request);
    public Task<ResponseData<FileStreamResult>> ExportInventoryReport(MReq_InventoryReport_Export request);
    public Task<ResponseData<InventoryReportDetailResponse>> GetInventoryReportDetail(int variantId, int? colorId);
}

public class S_InventoryReport : IS_InventoryReport
{
    private readonly IInventoryOnHandReadRepository _inventoryOnHandReadRepository;
    private readonly IInventoryReportExcelService _excelService;
    private readonly IProductReadRepository _productRepository;
    private readonly IInventoryReceiptReadRepository _receiptRepository;

    public S_InventoryReport(
        IInventoryOnHandReadRepository inventoryOnHandReadRepository,
        IInventoryReportExcelService excelService,
        IProductReadRepository productRepository,
        IInventoryReceiptReadRepository receiptRepository)
    {
        _inventoryOnHandReadRepository = inventoryOnHandReadRepository;
        _excelService = excelService;
        _productRepository = productRepository;
        _receiptRepository = receiptRepository;
    }

    public async Task<ResponseData<PagedResult<InventoryReportSummaryResponse>>> GetInventoryReportSummary(MReq_InventoryReport_Summary request)
    {
        var res = new ResponseData<PagedResult<InventoryReportSummaryResponse>>();
        try
        {
            request ??= new MReq_InventoryReport_Summary();
            var page = await _inventoryOnHandReadRepository.GetInventoryReportSummaryAsync(
                request.PageNumber,
                request.PageSize,
                request.SearchTerm,
                request.Month,
                request.Year,
                CancellationToken.None);

            res.result = 1;
            res.error.code = 200;
            res.data = new PagedResult<InventoryReportSummaryResponse>(
                page.Items,
                page.TotalCount,
                page.PageNumber,
                page.PageSize);
            return res;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<FileStreamResult>> ExportInventoryReport(MReq_InventoryReport_Export request)
    {
        var res = new ResponseData<FileStreamResult>();
        try
        {
            request ??= new MReq_InventoryReport_Export();
            var targetMonth = request.Month ?? DateTimeOffset.UtcNow.Month;
            var targetYear = request.Year ?? DateTimeOffset.UtcNow.Year;
            var items = await _inventoryOnHandReadRepository.GetInventoryReportSummaryRowsAsync(
                request.SearchTerm,
                request.Month,
                request.Year,
                CancellationToken.None);

            if (items == null || !items.Any())
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = $"Không có dữ liệu xuất nhập tồn trong tháng {targetMonth}/{targetYear}.";
                return res;
            }

            var content = _excelService.ExportInventoryReport(items, targetMonth, targetYear);
            res.result = 1;
            res.error.code = 200;
            res.data = new FileStreamResult(
                content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Bao_cao_xuat_nhap_ton_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            return res;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<InventoryReportDetailResponse>> GetInventoryReportDetail(int variantId, int? colorId)
    {
        var res = new ResponseData<InventoryReportDetailResponse>();
        try
        {
            var variant = await _productRepository.GetVariantByIdWithDetailsAsync(variantId, CancellationToken.None);
            if (variant == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = $"Không tìm thấy biến thể sản phẩm có ID {variantId}";
                return res;
            }

            var hasColors = variant.ProductVariantColors != null && variant.ProductVariantColors.Any();
            if (hasColors && colorId == null)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = "Mã màu sắc (colorId) là bắt buộc đối với biến thể có nhiều màu sắc";
                return res;
            }

            var receiptInfos = await _receiptRepository.GetInfosByVariantAsync(variantId, colorId, CancellationToken.None);
            var imports = receiptInfos
                .Where(ii => ii.InventoryReceipt != null && InventoryReceiptStatus.IsFinished(ii.InventoryReceipt.StatusId))
                .Select(ii => new InventoryTransactionResponse
                {
                    Id = ii.InventoryReceipt!.Id,
                    PartnerName = ii.PurchaseRequestItem?.Supplier?.Name ?? "Nhà cung cấp",
                    Qty = ii.Count ?? 0,
                    Price = (int)(ii.PurchaseRequestItem?.UnitPrice ?? 0),
                    Date = ii.InventoryReceipt!.InventoryReceiptDate ?? ii.InventoryReceipt.CreatedAt ?? DateTimeOffset.MinValue
                })
                .OrderByDescending(x => x.Date)
                .ToList();

            var exports = variant.OutputInfos
                .Where(oi => oi.OutputOrder != null && string.Equals(oi.OutputOrder.StatusId, OrderStatus.Completed, StringComparison.OrdinalIgnoreCase))
                .Where(oi => !hasColors || oi.ProductVariantColorId == colorId)
                .Select(oi => new InventoryTransactionResponse
                {
                    Id = oi.OutputOrder!.Id,
                    PartnerName = oi.OutputOrder!.CustomerName ?? "Khách hàng",
                    Qty = oi.Count ?? 0,
                    Price = oi.Price ?? 0,
                    Date = oi.OutputOrder.LastStatusChangedAt ?? oi.OutputOrder.CreatedAt ?? DateTimeOffset.MinValue
                })
                .OrderByDescending(x => x.Date)
                .ToList();

            res.result = 1;
            res.error.code = 200;
            res.data = new InventoryReportDetailResponse { Imports = imports, Exports = exports };
            return res;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }
}
