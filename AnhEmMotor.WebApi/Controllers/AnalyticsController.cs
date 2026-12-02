using Application.Features.Admin.Analytics;
using Application.Features.Marketing.Queries.GetProductViewHistory;
using Application.Features.Marketing.Queries.GetVisitorTracking;
using Application.Features.SalesReports.Queries.GetSalesReport;
using Application.Features.Statistical.Queries.GetDashboardSummary;
using Application.Features.Statistical.Queries.GetPnlReport;
using Application.Features.Statistical.Queries.GetRecentTransactions;
using Application.Features.Statistical.Queries.GetStaffPerformance;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.DBContexts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class AnalyticsController(IMediator mediator, ApplicationDBContext db) : ApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetSummary([FromQuery] DateTime? start, [FromQuery] DateTime? end, CancellationToken cancellationToken)
        {
            var startDate = DateTime.SpecifyKind(start ?? DateTime.Today, DateTimeKind.Utc);
            var endDate = DateTime.SpecifyKind(end ?? DateTime.Today.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            var result = await mediator.Send(new GetDashboardSummaryQuery(startDate, endDate), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetPnl([FromQuery] int month, [FromQuery] int year, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetPnlReportQuery(month, year), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetStaff([FromQuery] DateTime? start, [FromQuery] DateTime? end, CancellationToken cancellationToken)
        {
            var startDate = NormalizeReportDate(start ?? DateTime.Today.AddDays(-30));
            var endDate = NormalizeReportDate(end ?? DateTime.Today);
            var result = await mediator.Send(new GetStaffPerformanceQuery(startDate, endDate), cancellationToken);
            return HandleResult(result);
        }

        internal static DateTime NormalizeReportDate(DateTime value)
        {
            return DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentTransactions(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetRecentTransactionsQuery(), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task GetTransactionStream(CancellationToken cancellationToken)
        {
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");
            var result = await mediator.Send(new GetRecentTransactionsQuery(), cancellationToken);
            if (result.IsSuccess)
            {
                foreach (var log in result.Value)
                {
                    var data = JsonSerializer.Serialize(log);
                    await Response.WriteAsync($"data: {data}\n\n", cancellationToken);
                }
            }
            await Response.Body.FlushAsync(cancellationToken);
        }

        [HttpGet]
        [HasPermission(Permissions.Admin.DashboardManagement.View)]
        public async Task<IActionResult> GetKpis([FromQuery] string period = "month", CancellationToken cancellationToken = default)
        {
            var result = await mediator.Send(new GetDashboardKpisQuery(period), cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Admin.DashboardManagement.View)]
        public async Task<IActionResult> GetCharts(CancellationToken cancellationToken = default)
        {
            var result = await mediator.Send(new GetAnalyticsChartsQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [HasPermission(Permissions.Admin.DashboardManagement.View)]
        public async Task<IActionResult> GetRecentAuditLogs([FromQuery] int limit = 20, [FromQuery] string[]? categories = null, [FromQuery] DateTimeOffset? fromDate = null, CancellationToken ct = default)
        {
            var cutoff = (fromDate ?? DateTimeOffset.UtcNow.AddDays(-30)).ToUniversalTime();
            var categorySet = categories != null && categories.Length > 0
                ? new HashSet<string>(categories, StringComparer.OrdinalIgnoreCase)
                : null;
            var logs = new List<object>();
            if (categorySet == null || categorySet.Contains("order"))
            {
                var orderLogs = await db.OrderStatusHistories
                    .IgnoreQueryFilters()
                    .Where(h => h.ChangedAt >= cutoff)
                    .OrderByDescending(h => h.ChangedAt)
                    .Take(limit)
                    .Select(
                        h => new
                        {
                            timestamp = h.ChangedAt,
                            category = "order",
                            action = "cập nhật",
                            actorId = h.ChangedBy,
                            actorName = h.ChangedByUser != null ? h.ChangedByUser.FullName : "Hệ thống",
                            targetType = "đơn hàng",
                            targetId = (int?)h.OutputId,
                            targetName = string.Empty,
                            details = h.Note ?? string.Empty
                        })
                    .ToListAsync(ct);
                logs.AddRange(orderLogs);
            }
            if (categorySet == null || categorySet.Contains("order_created"))
            {
                var newOrders = await db.OutputOrders
                    .IgnoreQueryFilters()
                    .Where(o => o.CreatedAt >= cutoff)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(limit)
                    .Select(
                        o => new
                        {
                            timestamp = o.CreatedAt,
                            category = "order",
                            action = "tạo",
                            actorId = o.CreatedBy,
                            actorName = o.CreatedByUser != null ? o.CreatedByUser.FullName : "Hệ thống",
                            targetType = "đơn hàng",
                            targetId = (int?)o.Id,
                            targetName = o.CustomerName ?? string.Empty,
                            details = $"Đơn hàng mới - {o.CustomerName ?? "N/A"}"
                        })
                    .ToListAsync(ct);
                logs.AddRange(newOrders);
            }
            if (categorySet == null || categorySet.Contains("finance"))
            {
                var expenseLogs = await db.Expenses
                    .OrderByDescending(e => e.ExpenseDate)
                    .Take(limit)
                    .Select(
                        e => new
                        {
                            timestamp = (DateTimeOffset?)e.ExpenseDate,
                            category = "finance",
                            action = "phát sinh",
                            actorId = (Guid?)null,
                            actorName = "Hệ thống",
                            targetType = "chi phí",
                            targetId = (int?)e.Id,
                            targetName = e.Name ?? string.Empty,
                            details = $"Chi phí: {e.Name} - {e.Amount:N0} VNĐ"
                        })
                    .ToListAsync(ct);
                logs.AddRange(expenseLogs);
            }
            var result = logs.OrderByDescending(l => ((dynamic)l).timestamp).Take(limit).ToList();
            return Ok(result);
        }

        [HttpGet("/SalesReports/GetSalesReport")]
        [RequiresAnyPermissions(Permissions.Admin.DashboardManagement.View, Permissions.Accountant.DashboardManagement.View, Permissions.Factory.DashboardManagement.View)]
        public async Task<IActionResult> GetSalesReport(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetSalesReportQuery(), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("/Marketing/GetVisitorTracking")]
        public async Task<IActionResult> GetVisitorTracking([FromQuery] int take = 100, CancellationToken cancellationToken = default)
        {
            var result = await mediator.Send(new GetVisitorTrackingQuery(take), cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("/Marketing/GetProductViewHistory")]
        public async Task<IActionResult> GetProductViewHistory([FromQuery] GetProductViewHistoryQuery query, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
