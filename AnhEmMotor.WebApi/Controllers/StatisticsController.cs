using Application.Api.Contracts.Statistical.Responses;
using Application.ApiContracts.Statistical.Responses;
using Application.Common.Models;
using Application.Features.Order.Queries.GetOrderStatistics;
using Application.Features.Statistical.Queries.GetAdminDashboardOverview;
using Application.Features.Statistical.Queries.GetAdminProductReport;
using Application.Features.Statistical.Queries.GetAdminRevenueAnalysis;
using Application.Features.Statistical.Queries.GetAdminWarehouseReport;
using Application.Features.Statistical.Queries.GetDailyCategoryRevenue;
using Application.Features.Statistical.Queries.GetDailyRevenue;
using Application.Features.Statistical.Queries.GetDailyRevenueDetail;
using Application.Features.Statistical.Queries.GetDashboardStats;
using Application.Features.Statistical.Queries.GetMonthlyRevenueProfit;
using Application.Features.Statistical.Queries.GetOrderStatusCounts;
using Application.Features.Statistical.Queries.GetProductReportLastMonth;
using Application.Features.Statistical.Queries.GetProductStockAndPrice;
using Application.Features.Statistical.Queries.GetRevenueByCategory;
using Application.Interfaces.Repositories.Statistical;

using Asp.Versioning;
using Domain.Constants.Order;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.DBContexts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class StatisticsController(
    IMediator mediator,
    IStatisticalReadRepository repository,
    ApplicationDBContext dbContext) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<DailyRevenueResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDailyRevenueAsync(
        [FromQuery] int days = 7,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDailyRevenueQuery() { Days = days };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<DailyRevenueDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDailyRevenueDetailAsync(
        [FromQuery] string reportDay,
        [FromQuery] int days = 7,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDailyRevenueDetailQuery { ReportDay = reportDay, Days = days };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(DashboardStatsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboardStatsAsync(CancellationToken cancellationToken)
    {
        var query = new GetDashboardStatsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<MonthlyRevenueProfitResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMonthlyRevenueProfitAsync(
        [FromQuery] int months = 12,
        CancellationToken cancellationToken = default)
    {
        var query = new GetMonthlyRevenueProfitQuery() { Months = months };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<OrderStatusCountResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderStatusCountsAsync(CancellationToken cancellationToken)
    {
        var query = new GetOrderStatusCountsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<ProductReportResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProductReportLastMonthAsync(CancellationToken cancellationToken)
    {
        var query = new GetProductReportLastMonthQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(AdminProductReportResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminProductReportAsync(CancellationToken cancellationToken)
    {
        var query = new GetAdminProductReportQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(AdminWarehouseReportResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminWarehouseReportAsync(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var query = new GetAdminWarehouseReportQuery { StartDate = startDate, EndDate = endDate };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(AdminRevenueAnalysisResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminRevenueAnalysisAsync(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var query = new GetAdminRevenueAnalysisQuery { StartDate = startDate, EndDate = endDate };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(ProductStockPriceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductStockAndPriceAsync(int variantId, CancellationToken cancellationToken)
    {
        var query = new GetProductStockAndPriceQuery() { VariantId = variantId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(CustomerAnalyticsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomerAnalyticsAsync(CancellationToken cancellationToken)
    {
        var result = await repository.GetCustomerAnalyticsAsync(cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(CustomerServiceAnalyticsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomerServiceAnalyticsAsync(CancellationToken cancellationToken)
    {
        var result = await repository.GetCustomerServiceAnalyticsAsync(cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View,
        Permissions.Order.OrderManagement.View)]
    [ProducesResponseType(typeof(OrderStatisticsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderStatisticsAsync(
        [FromQuery] DateTimeOffset? startDate,
        [FromQuery] DateTimeOffset? endDate,
        [FromQuery] string? channel,
        [FromQuery] string? paymentMethod,
        [FromQuery] string? statusId,
        CancellationToken cancellationToken)
    {
        var query = new GetOrderStatisticsQuery
        {
            StartDate = startDate,
            EndDate = endDate,
            Channel = channel,
            PaymentMethod = paymentMethod,
            StatusId = statusId
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(AdminDashboardOverviewResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminDashboardOverviewAsync(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var query = new GetAdminDashboardOverviewQuery { StartDate = startDate, EndDate = endDate };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(WorkshopDashboardResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkshopDashboardOverviewAsync(
        [FromQuery] string? from,
        [FromQuery] string? to,
        CancellationToken cancellationToken)
    {
        var response = await repository.GetWorkshopDashboardOverviewAsync(
            from ?? string.Empty,
            to ?? string.Empty,
            cancellationToken)
            .ConfigureAwait(false);
        return Ok(response);
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.DashboardManagement.View, Permissions.Accountant.DashboardManagement.View)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkshopOverviewAsync(
        [FromQuery] DateTimeOffset? start,
        [FromQuery] DateTimeOffset? end,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var periodStart = (start ?? new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero)).ToUniversalTime();
        var periodEnd = (end ?? now).ToUniversalTime();
        var inProgressCount = await dbContext.MaintenanceHistory
            .IgnoreQueryFilters()
            .CountAsync(m => m.TotalCost == 0, cancellationToken)
            .ConfigureAwait(false);
        var workshopRevenue = await dbContext.WorkshopPayments
            .IgnoreQueryFilters()
            .Where(p => p.CreatedAt >= periodStart && p.CreatedAt <= periodEnd)
            .SumAsync(p => p.TotalAmount, cancellationToken)
            .ConfigureAwait(false);
        var overdueCutoff = now.AddHours(-48);
        var overdueCount = await dbContext.MaintenanceHistory
            .IgnoreQueryFilters()
            .CountAsync(m => m.TotalCost == 0 && m.CreatedAt <= overdueCutoff, cancellationToken)
            .ConfigureAwait(false);
        var activeOrders = await dbContext.MaintenanceHistory
            .IgnoreQueryFilters()
            .Where(m => (m.CreatedAt >= periodStart && m.CreatedAt <= periodEnd) || m.TotalCost == 0)
            .OrderByDescending(m => m.CreatedAt)
            .Take(50)
            .Select(
                m => new
                {
                    m.Id,
                    m.MaintenanceNumber,
                    m.VehicleId,
                    m.Description,
                    m.LaborCost,
                    m.PartsCost,
                    m.TotalCost,
                    m.PartsJson,
                    m.CreatedAt,
                    m.TechnicianId
                })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var vehicleIds = activeOrders.Select(o => o.VehicleId).Distinct().ToList();
        var vehicleDict = new Dictionary<int, string>();
        var customerDict = new Dictionary<int, string>();
        var empDict = new Dictionary<int, string>();
        if (vehicleIds.Count > 0)
        {
            var vehicleList = await dbContext.Vehicles
                .IgnoreQueryFilters()
                .Include(v => v.User)
                .Include(v => v.Lead)
                .Where(v => vehicleIds.Contains(v.Id))
                .Select(
                    v => new
                    {
                        v.Id,
                        VehicleInfo = !string.IsNullOrEmpty(v.LicensePlate) ? v.LicensePlate : v.VinNumber,
                        CustomerName = v.User != null ? v.User.FullName : (v.Lead != null ? v.Lead.FullName : "-")
                    })
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            vehicleDict = vehicleList.ToDictionary(x => x.Id, x => x.VehicleInfo);
            customerDict = vehicleList.ToDictionary(x => x.Id, x => x.CustomerName);
            empDict = await dbContext.EmployeeProfiles
                .IgnoreQueryFilters()
                .Include(e => e.User)
                .ToDictionaryAsync(
                    e => e.Id,
                    e => e.User != null ? e.User.FullName : "Chưa phân công",
                    cancellationToken)
                .ConfigureAwait(false);
        }
        var repairOrders = activeOrders.Select(
            o =>
            {
                decimal totalFee = o.TotalCost > 0 ? o.TotalCost : (o.LaborCost + o.PartsCost);
                if (totalFee == 0 && !string.IsNullOrEmpty(o.PartsJson))
                {
                    try
                    {
                        using var doc = System.Text.Json.JsonDocument.Parse(o.PartsJson);
                        if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.Array)
                        {
                            foreach (var elem in doc.RootElement.EnumerateArray())
                            {
                                if (elem.TryGetProperty("Price", out var pProp) || elem.TryGetProperty("price", out pProp))
                                {
                                    decimal p = pProp.GetDecimal();
                                    int q = 1;
                                    if (elem.TryGetProperty("Quantity", out var qProp) || elem.TryGetProperty("quantity", out qProp) || elem.TryGetProperty("Qty", out qProp) || elem.TryGetProperty("qty", out qProp))
                                    {
                                        q = qProp.GetInt32();
                                    }
                                    totalFee += p * q;
                                }
                            }
                        }
                    }
                    catch { }
                }

                string status = o.TotalCost > 0 ? "Đã hoàn thành" : (o.TechnicianId.HasValue ? "Đang sửa chữa" : "Chờ sửa chữa");
                if (!string.IsNullOrEmpty(o.Description) && o.Description.Contains("bảo hành", StringComparison.OrdinalIgnoreCase))
                {
                    status = "Bảo hành";
                }

                return new
                {
                    id = o.Id,
                    orderCode = o.MaintenanceNumber,
                    customerName = customerDict.TryGetValue(o.VehicleId, out var cn) ? cn : "-",
                    vehicleInfo = vehicleDict.TryGetValue(o.VehicleId, out var vi) ? vi : "-",
                    technicianName = (o.TechnicianId is int tid && empDict.TryGetValue(tid, out var tn))
                        ? tn
                        : "Chưa phân công",
                    status = status,
                    startedAt = o.CreatedAt,
                    laborFee = totalFee
                };
            })
            .ToList();
        var chartData = new List<object>();
        for (int i = 5; i >= 0; i--)
        {
            var monthDate = now.AddMonths(-i);
            var startOfMonth = new DateTimeOffset(monthDate.Year, monthDate.Month, 1, 0, 0, 0, TimeSpan.Zero);
            var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);
            var monthWorkshopRev = await dbContext.WorkshopPayments
                .IgnoreQueryFilters()
                .Where(p => p.CreatedAt >= startOfMonth && p.CreatedAt <= endOfMonth)
                .SumAsync(p => p.TotalAmount, cancellationToken)
                .ConfigureAwait(false);
            var monthRetailRev = await dbContext.OutputOrders
                .IgnoreQueryFilters()
                .Where(
                    o => o.CreatedAt >= startOfMonth && o.CreatedAt <= endOfMonth && o.StatusId == OrderStatus.Completed)
                .SelectMany(o => o.OutputInfos)
                .SumAsync(oi => (oi.Price ?? 0) * (oi.Count ?? 0), cancellationToken)
                .ConfigureAwait(false);
            chartData.Add(
                new
                {
                    month = monthDate.ToString("MM/yyyy"),
                    workshopRevenue = monthWorkshopRev,
                    retailRevenue = monthRetailRev
                });
        }
        return Ok(
            new
            {
                kpi = new { inProgressCount, avgCompletionHours = 2.5, monthlyRevenue = workshopRevenue, overdueCount },
                revenueComparisonChart = chartData,
                repairOrders
            });
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(InvoiceOverviewResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInvoiceOverviewAsync(
        [FromQuery] string startDate,
        [FromQuery] string endDate,
        CancellationToken cancellationToken = default)
    {
        DateTimeOffset start;
        if (!DateTimeOffset.TryParse(startDate, out start))
        {
            start = DateTimeOffset.UtcNow.AddDays(-30);
        }
        DateTimeOffset end;
        if (!DateTimeOffset.TryParse(endDate, out end))
        {
            end = DateTimeOffset.UtcNow;
        } else
        {
            end = end.AddDays(1).AddTicks(-1);
        }
        var ordersQuery = dbContext.OutputOrders
            .IgnoreQueryFilters()
            .Include(o => o.OutputInfos)
            .ThenInclude(oi => oi.ProductVariant)
            .ThenInclude(pv => pv!.Product)
            .ThenInclude(p => p!.ProductCategory)
            .Where(o => o.CreatedAt >= start && o.CreatedAt <= end);
        var orders = await ordersQuery.ToListAsync(cancellationToken).ConfigureAwait(false);
        var orderIds = orders.Select(o => o.Id).ToList();
        var shipments = await dbContext.Set<Domain.Entities.Logistics.Shipment>()
            .Where(s => s.OutputId.HasValue && orderIds.Contains(s.OutputId.Value))
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        var shipmentDict = shipments.GroupBy(s => s.OutputId!.Value).ToDictionary(g => g.Key, g => g.FirstOrDefault());

        decimal totalInvoiced = 0;
        decimal collectedCash = 0;
        decimal pendingTransit = 0;
        decimal canceledAmount = 0;
        var trendDataDict = new Dictionary<string, (decimal Offline, decimal Online)>();
        var productDataDict = new Dictionary<string, decimal>();
        var paymentDataDict = new Dictionary<string, decimal>();
        var invoicesData = new List<InvoiceListItem>();
        for (var d = start.Date; d <= end.Date; d = d.AddDays(1))
        {
            trendDataDict[d.ToString("dd/MM")] = (0, 0);
        }
        foreach (var o in orders)
        {
            decimal orderTotal = o.OutputInfos?.Sum(oi => (oi.Price ?? 0) * (oi.Count ?? 0)) ?? 0;
            if (o.StatusId != OrderStatus.Cancelled)
            {
                totalInvoiced += orderTotal;
                if (o.StatusId == OrderStatus.Completed || o.PaymentStatus == "paid")
                    collectedCash += orderTotal;
                else if (o.StatusId == OrderStatus.Delivering || o.PaymentMethod == "cod")
                    pendingTransit += orderTotal;
            } else
            {
                canceledAmount += orderTotal;
            }
            var dayStr = o.CreatedAt.HasValue ? o.CreatedAt.Value.ToString("dd/MM") : string.Empty;
            bool isOnline = o.CreatedBy == null || o.LeadId != null;
            if (trendDataDict.ContainsKey(dayStr))
            {
                var cur = trendDataDict[dayStr];
                if (isOnline)
                    trendDataDict[dayStr] = (cur.Offline, cur.Online + orderTotal);
                else
                    trendDataDict[dayStr] = (cur.Offline + orderTotal, cur.Online);
            }
            string mainCategory = "Khác";
            if (o.OutputInfos != null && o.OutputInfos.Any())
            {
                var firstCat = o.OutputInfos.FirstOrDefault()?.ProductVariant?.Product?.ProductCategory?.Name;
                if (!string.IsNullOrEmpty(firstCat))
                    mainCategory = firstCat;
                foreach (var oi in o.OutputInfos)
                {
                    var catName = oi.ProductVariant?.Product?.ProductCategory?.Name ?? "Khác";
                    var itemTotal = (oi.Price ?? 0) * (oi.Count ?? 0);
                    if (productDataDict.ContainsKey(catName))
                        productDataDict[catName] += itemTotal;
                    else
                        productDataDict[catName] = itemTotal;
                }
            }
            var payMethod = string.IsNullOrEmpty(o.PaymentMethod) ? "Khác" : o.PaymentMethod;
            if (paymentDataDict.ContainsKey(payMethod))
                paymentDataDict[payMethod] += orderTotal;
            else
                paymentDataDict[payMethod] = orderTotal;
            var items = new List<InvoiceListItemPart>();
            string vName = string.Empty, vVin = string.Empty, vEngine = string.Empty;
            if (o.OutputInfos != null)
            {
                foreach (var oi in o.OutputInfos)
                {
                    items.Add(
                        new InvoiceListItemPart(
                            oi.Count ?? 0,
                            oi.ProductVariant?.Product?.Name ?? string.Empty,
                            oi.ProductVariant?.SKU ?? string.Empty));
                    if (mainCategory.Contains("Xe") && string.IsNullOrEmpty(vName))
                    {
                        vName = oi.ProductVariant?.Product?.Name ?? string.Empty;
                    }
                }
            }
            var shipment = shipmentDict.GetValueOrDefault(o.Id);
            invoicesData.Add(
                new InvoiceListItem(
                    $"HD{o.Id:D5}",
                    o.CreatedAt.HasValue ? o.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm") : string.Empty,
                    isOnline ? "Online" : "Offline",
                    mainCategory,
                    payMethod,
                    orderTotal,
                    o.StatusId == OrderStatus.Completed
                        ? "Đã thu đủ"
                        : (o.StatusId == OrderStatus.Cancelled ? "Đã hủy" : "Chờ đối soát"),
                    new InvoiceListItemDetails(
                        o.CustomerName ?? "-",
                        o.CustomerPhone ?? "-",
                        vName,
                        vVin,
                        vEngine,
                        shipment?.Carrier ?? "Nội bộ",
                        string.IsNullOrEmpty(shipment?.TrackingNumber) ? "-" : shipment.TrackingNumber,
                        items)));
        }
        var trendDataList = trendDataDict
            .Select(kvp => new InvoiceTrendData(kvp.Key, kvp.Value.Offline, kvp.Value.Online))
            .ToList();
        var productDataList = productDataDict.Select(kvp => new InvoiceProductData(kvp.Key, kvp.Value)).ToList();
        var paymentDataList = paymentDataDict.Select(kvp => new InvoicePaymentData(kvp.Key, kvp.Value)).ToList();
        return Ok(
            new InvoiceOverviewResponse(
                new InvoiceOverviewKpi(totalInvoiced, collectedCash, pendingTransit, canceledAmount),
                trendDataList,
                productDataList,
                paymentDataList,
                invoicesData.OrderByDescending(x => x.Date).ToList()));
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.DashboardManagement.View, Permissions.Accountant.ContractManagement.View)]
    [ProducesResponseType(typeof(ContractOverviewResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetContractOverviewAsync(
        [FromQuery] string startDate,
        [FromQuery] string endDate,
        CancellationToken cancellationToken = default)
    {
        if (!DateTimeOffset.TryParse(startDate, out var parsedStart) ||
            !DateTimeOffset.TryParse(endDate, out var parsedEnd))
        {
            return BadRequest("Khoảng thời gian báo cáo không hợp lệ.");
        }
        if (parsedStart.Date > parsedEnd.Date)
        {
            return BadRequest("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }
        var start = DateTime.SpecifyKind(parsedStart.Date, DateTimeKind.Utc);
        var end = DateTime.SpecifyKind(parsedEnd.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
        var salesContracts = await dbContext.SalesContracts
            .IgnoreQueryFilters()
            .Where(c => c.CreatedAt >= start && c.CreatedAt <= end)
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var supplierContracts = await dbContext.SupplierContracts
            .IgnoreQueryFilters()
            .Include(c => c.Supplier)
            .Where(c => c.EffectiveDate >= start && c.EffectiveDate <= end)
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        int totalSalesCount = salesContracts.Count;
        decimal totalSalesValue = salesContracts.Sum(c => c.ActualSalePrice);
        int totalSupplierCount = supplierContracts.Count;
        decimal totalSupplierValue = supplierContracts.Sum(c => c.ContractValue);
        var trendDataDict = new Dictionary<string, (decimal Sales, decimal Supplier)>();
        var statusDataDict = new Dictionary<string, int>();
        var topSupplierDict = new Dictionary<string, decimal>();
        var contractsData = new List<ContractListItem>();
        for (var d = start.Date; d <= end.Date; d = d.AddDays(1))
        {
            trendDataDict[d.ToString("dd/MM")] = (0, 0);
        }
        foreach (var sc in salesContracts)
        {
            var dayStr = sc.CreatedAt?.ToString("dd/MM") ?? start.ToString("dd/MM");
            if (trendDataDict.ContainsKey(dayStr))
            {
                var cur = trendDataDict[dayStr];
                trendDataDict[dayStr] = (cur.Sales + sc.ActualSalePrice, cur.Supplier);
            }
            var statusName = sc.Status ?? "Nháp";
            if (statusDataDict.ContainsKey(statusName))
                statusDataDict[statusName]++;
            else
                statusDataDict[statusName] = 1;
            contractsData.Add(
                new ContractListItem(
                    sc.Id.ToString(),
                    sc.ContractNumber ?? "HD-BX-...",
                    "Bán xe",
                    sc.CustomerFullName ?? "Khách lẻ",
                    sc.ActualSalePrice,
                    statusName,
                    sc.CreatedAt?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty));
        }
        foreach (var supc in supplierContracts)
        {
            var dayStr = supc.EffectiveDate.ToString("dd/MM");
            if (trendDataDict.ContainsKey(dayStr))
            {
                var cur = trendDataDict[dayStr];
                trendDataDict[dayStr] = (cur.Sales, cur.Supplier + supc.ContractValue);
            }
            var statusName = supc.Status ?? "Draft";
            if (statusDataDict.ContainsKey(statusName))
                statusDataDict[statusName]++;
            else
                statusDataDict[statusName] = 1;
            var supplierName = supc.Supplier?.Name ?? "NCC Khác";
            if (topSupplierDict.ContainsKey(supplierName))
                topSupplierDict[supplierName] += supc.ContractValue;
            else
                topSupplierDict[supplierName] = supc.ContractValue;
            contractsData.Add(
                new ContractListItem(
                    supc.Id.ToString(),
                    supc.ContractNumber ?? "HD-NCC-...",
                    "Nhà cung cấp",
                    supplierName,
                    supc.ContractValue,
                    statusName,
                    supc.EffectiveDate.ToString("dd/MM/yyyy")));
        }
        var trendDataList = trendDataDict
            .Select(kvp => new ContractTrendData(kvp.Key, kvp.Value.Sales, kvp.Value.Supplier))
            .ToList();
        var statusDataList = statusDataDict.Select(kvp => new ContractStatusData(kvp.Key, kvp.Value)).ToList();
        var topSuppliersList = topSupplierDict
            .OrderByDescending(x => x.Value)
            .Take(5)
            .Select(kvp => new ContractTopSupplierData(kvp.Key, kvp.Value))
            .ToList();
        return Ok(
            new ContractOverviewResponse(
                new ContractOverviewKpi(totalSalesCount, totalSalesValue, totalSupplierCount, totalSupplierValue),
                trendDataList,
                statusDataList,
                topSuppliersList,
                contractsData.OrderByDescending(x => x.Date).ToList()));
    }

    [HttpGet]
    [RequiresAnyPermissions(Permissions.Admin.DashboardManagement.View, Permissions.Accountant.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<RevenueByCategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRevenueByCategoryAsync(
        [FromQuery] DateTimeOffset start,
        [FromQuery] DateTimeOffset end,
        CancellationToken cancellationToken)
    {
        var query = new GetRevenueByCategoryQuery(start, end);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(IEnumerable<DailyCategoryRevenueResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDailyCategoryRevenueAsync(
        [FromQuery] int days = 7,
        [FromQuery] DateTimeOffset? start = null,
        [FromQuery] DateTimeOffset? end = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDailyCategoryRevenueQuery(days, start, end);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
