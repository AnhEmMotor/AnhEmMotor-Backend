namespace Application.Models.Request;

public record CreatePurchaseRequestForChatRequest
{
    public string ItemsJson { get; init; } = "[]";

    public string? Note { get; init; }
}

public record ListNewsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetDebtLogsMissingProofsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetConversionToolsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetPayrollSummaryForChatRequest
{
    public int? EmployeeId { get; init; }

    public int? Month { get; init; }

    public int? Year { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetCommissionRecordsForChatRequest
{
    public int? EmployeeId { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetStoreSettingsForChatRequest
{
}

public record ListUsersAndRolesForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetActiveShipmentsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetLogisticsDashboardForChatRequest
{
    public string Range { get; init; } = "today";
}

public record GetFulfillmentOrdersForChatRequest
{
    public string? Status { get; init; }

    public string? Carrier { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record CalculateShippingFeeForChatRequest
{
    public int ProvinceId { get; init; }

    public string WardId { get; init; } = string.Empty;

    public int ProductVariantId { get; init; }

    public int Quantity { get; init; } = 1;
}

public record GetSupplierDebtDetailForChatRequest
{
    public int SupplierId { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListExpensesForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListPurchaseInvoicesForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetProductPriceListForChatRequest
{
    public string? Keyword { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListBrandsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListCategoriesForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetSupplierPricesForVariantForChatRequest
{
    public int VariantId { get; init; }

    public int Limit { get; init; } = 10;
}

public record SearchSuppliersForChatRequest
{
    public string? Keyword { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetSupplierStatisticsForChatRequest
{
}

public record GetInventoryLedgerForChatRequest
{
    public int? ProductId { get; init; }

    public int? VariantId { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListInventoryReceiptsForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetInventoryReceiptDetailForChatRequest
{
    public required string Keyword { get; init; }
}

public record ListPurchaseRequestsForChatRequest
{
    public string? StatusId { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetPurchaseRequestDetailForChatRequest
{
    public required string Keyword { get; init; }
}

public record GetRevenueByCategoryForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetSalesReportForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetRecentTransactionsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListSalesContractsForChatRequest
{
    public string? StatusId { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListFinanceContractsForChatRequest
{
    public string? StatusId { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListSupplierContractsForChatRequest
{
    public string? StatusId { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListVouchersForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetLeadPipelineForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetLeadDetailForChatRequest
{
    public required string Keyword { get; init; }
}

public record ListContactsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetLoyaltyMembersForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetWarrantyClaimDetailForChatRequest
{
    public required string Keyword { get; init; }
}

public record GetWarrantyTermsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListWorkshopPaymentsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListBookingsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListServicesForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetWorkshopDashboardForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

public record GetVehiclePortfolioForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record ListEmployeesForChatRequest
{
    public string? Keyword { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetEmployeeKpiForChatRequest
{
    public int EmployeeId { get; init; }
}

public record GetStaffPerformanceForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetWarehouseReportForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

public record GetRevenueAnalysisForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

public record GetProductDetailForChatRequest
{
    public int ProductId { get; init; }
}

public record GetInventoryReportForChatRequest
{
    public int Limit { get; init; } = 10;

    public string? SearchTerm { get; init; }

    public int? Month { get; init; }

    public int? Year { get; init; }
}

public record ListOrdersForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public string? StatusId { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetOrderStatisticsForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

public record GetCustomerProfileForChatRequest
{
    public int CustomerId { get; init; }
}

public record SearchCustomersForChatRequest
{
    public string? Keyword { get; init; }

    public int Limit { get; init; } = 10;
}

public record ListRepairOrdersForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetRepairOrderDetailForChatRequest
{
    public required string Keyword { get; init; }
}

public record ListWarrantyClaimsForChatRequest
{
    public string? StatusId { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetPnlReportForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

public record GetSuppliersWithDebtForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetShipmentTrackingForChatRequest
{
    public required string Keyword { get; init; }
}

public record GetDashboardOverviewForChatRequest
{
}

public record GetGa4TrafficForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public string Breakdown { get; init; } = string.Empty;

    public int Limit { get; init; } = 10;
}

public record ListBookingAppointmentsForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record SearchProductsForChatRequest
{
    public string? Keyword { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetProductStockForChatRequest
{
    public int ProductId { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetLowStockProductsForChatRequest
{
    public int Limit { get; init; } = 10;
}

public record GetOrderStatusForChatRequest
{
    public required string Keyword { get; init; }
}

public record GetSalesSummaryForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public record GetTopSellingForChatRequest
{
    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }

    public int Limit { get; init; } = 10;
}

public class GetProductViewHistoryForChatRequest
{
    public string? VisitorKey { get; set; }
    public string? CustomerKeyword { get; set; }
    public int Limit { get; set; } = 10;
}
