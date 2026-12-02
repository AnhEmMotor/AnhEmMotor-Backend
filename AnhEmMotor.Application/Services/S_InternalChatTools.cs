using Application.Common.Models;
using Application.Features.ChatTools.Common;
using Application.Features.ChatTools.Commands.CreatePurchaseRequestForChat;
using Application.Features.ChatTools.Queries.CalculateShippingFeeForChat;
using Application.Features.ChatTools.Queries.GetActiveShipmentsForChat;
using Application.Features.ChatTools.Queries.GetCommissionRecordsForChat;
using Application.Features.ChatTools.Queries.GetConversionToolsForChat;
using Application.Features.ChatTools.Queries.GetCustomerProfileForChat;
using Application.Features.ChatTools.Queries.GetDashboardOverviewForChat;
using Application.Features.ChatTools.Queries.GetDebtLogsMissingProofsForChat;
using Application.Features.ChatTools.Queries.GetEmployeeKpiForChat;
using Application.Features.ChatTools.Queries.GetFulfillmentOrdersForChat;
using Application.Features.ChatTools.Queries.GetGa4TrafficForChat;
using Application.Features.ChatTools.Queries.GetInventoryLedgerForChat;
using Application.Features.ChatTools.Queries.GetInventoryReceiptDetailForChat;
using Application.Features.ChatTools.Queries.GetInventoryReportForChat;
using Application.Features.ChatTools.Queries.GetLeadDetailForChat;
using Application.Features.ChatTools.Queries.GetLeadPipelineForChat;
using Application.Features.ChatTools.Queries.GetLogisticsDashboardForChat;
using Application.Features.ChatTools.Queries.GetLowStockProductsForChat;
using Application.Features.ChatTools.Queries.GetLoyaltyMembersForChat;
using Application.Features.ChatTools.Queries.GetOrderStatisticsForChat;
using Application.Features.ChatTools.Queries.GetOrderStatusForChat;
using Application.Features.ChatTools.Queries.GetPayrollSummaryForChat;
using Application.Features.ChatTools.Queries.GetPnlReportForChat;
using Application.Features.ChatTools.Queries.GetProductDetailForChat;
using Application.Features.ChatTools.Queries.GetProductPriceListForChat;
using Application.Features.ChatTools.Queries.GetProductStockForChat;
using Application.Features.ChatTools.Queries.GetPurchaseRequestDetailForChat;
using Application.Features.ChatTools.Queries.GetRecentTransactionsForChat;
using Application.Features.ChatTools.Queries.GetRepairOrderDetailForChat;
using Application.Features.ChatTools.Queries.GetRevenueAnalysisForChat;
using Application.Features.ChatTools.Queries.GetRevenueByCategoryForChat;
using Application.Features.ChatTools.Queries.GetSalesReportForChat;
using Application.Features.ChatTools.Queries.GetSalesSummaryForChat;
using Application.Features.ChatTools.Queries.GetShipmentTrackingForChat;
using Application.Features.ChatTools.Queries.GetStaffPerformanceForChat;
using Application.Features.ChatTools.Queries.GetStoreSettingsForChat;
using Application.Features.ChatTools.Queries.GetSupplierDebtDetailForChat;
using Application.Features.ChatTools.Queries.GetSupplierPricesForVariantForChat;
using Application.Features.ChatTools.Queries.GetSupplierStatisticsForChat;
using Application.Features.ChatTools.Queries.GetSuppliersWithDebtForChat;
using Application.Features.ChatTools.Queries.GetTopSellingForChat;
using Application.Features.ChatTools.Queries.GetVehiclePortfolioForChat;
using Application.Features.ChatTools.Queries.GetWarehouseReportForChat;
using Application.Features.ChatTools.Queries.GetWarrantyClaimDetailForChat;
using Application.Features.ChatTools.Queries.GetWarrantyTermsForChat;
using Application.Features.ChatTools.Queries.GetWorkshopDashboardForChat;
using Application.Features.ChatTools.Queries.ListBookingAppointmentsForChat;
using Application.Features.ChatTools.Queries.ListBookingsForChat;
using Application.Features.ChatTools.Queries.ListBrandsForChat;
using Application.Features.ChatTools.Queries.ListCategoriesForChat;
using Application.Features.ChatTools.Queries.ListContactsForChat;
using Application.Features.ChatTools.Queries.ListEmployeesForChat;
using Application.Features.ChatTools.Queries.ListExpensesForChat;
using Application.Features.ChatTools.Queries.ListFinanceContractsForChat;
using Application.Features.ChatTools.Queries.ListInventoryReceiptsForChat;
using Application.Features.ChatTools.Queries.ListNewsForChat;
using Application.Features.ChatTools.Queries.ListOrdersForChat;
using Application.Features.ChatTools.Queries.ListPurchaseInvoicesForChat;
using Application.Features.ChatTools.Queries.ListPurchaseRequestsForChat;
using Application.Features.ChatTools.Queries.ListRepairOrdersForChat;
using Application.Features.ChatTools.Queries.ListSalesContractsForChat;
using Application.Features.ChatTools.Queries.ListServicesForChat;
using Application.Features.ChatTools.Queries.ListSupplierContractsForChat;
using Application.Features.ChatTools.Queries.ListUsersAndRolesForChat;
using Application.Features.ChatTools.Queries.ListVouchersForChat;
using Application.Features.ChatTools.Queries.ListWarrantyClaimsForChat;
using Application.Features.ChatTools.Queries.ListWorkshopPaymentsForChat;
using Application.Features.ChatTools.Queries.SearchCustomersForChat;
using Application.Features.ChatTools.Queries.SearchProductsForChat;
using Application.Features.ChatTools.Queries.SearchSuppliersForChat;
using Application.Features.Marketing.Queries.GetProductViewHistoryForChat;
using Application.Interfaces.Repositories.Product;
using Application.Interfaces.Services;
using Application.Models.Request;
using MediatR;
using System.Text.Json;

namespace Infrastructure.Services;

public interface IS_InternalChatTools
{
    public List<string> GetActiveTools();
    public Task<Result<ChatToolEnvelope<ChatProductSearchDto>>> SearchProducts(SearchProductsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatProductStockDto>>> GetProductStock(GetProductStockForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatLowStockProductDto>>> GetLowStockProducts(GetLowStockProductsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatOrderStatusDto>>> GetOrderStatus(GetOrderStatusForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatDailyRevenueDto>>> GetSalesSummary(GetSalesSummaryForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatTopSellingProductDto>>> GetTopSelling(GetTopSellingForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<Ga4TrafficRowDto>>> GetGa4Traffic(GetGa4TrafficForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatProductDetailDto>>> GetProductDetail(GetProductDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatInventoryReportItemDto>>> GetInventoryReport(GetInventoryReportForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatOrderListItemDto>>> ListOrders(ListOrdersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatOrderStatisticsDto>>> GetOrderStatistics(GetOrderStatisticsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatCustomerProfileDto>>> GetCustomerProfile(GetCustomerProfileForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatCustomerSearchResultDto>>> SearchCustomers(SearchCustomersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatRepairOrderListItemDto>>> ListRepairOrders(ListRepairOrdersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatRepairOrderDetailDto>>> GetRepairOrderDetail(GetRepairOrderDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatWarrantyClaimListItemDto>>> ListWarrantyClaims(ListWarrantyClaimsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatPnlReportDto>>> GetPnlReport(GetPnlReportForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSupplierDebtListItemDto>>> GetSuppliersWithDebt(GetSuppliersWithDebtForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatShipmentTrackingDto>>> GetShipmentTracking(GetShipmentTrackingForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatDashboardOverviewDto>>> GetDashboardOverview(GetDashboardOverviewForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatBookingAppointmentListItemDto>>> ListBookingAppointments(ListBookingAppointmentsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatProductPriceListItemDto>>> GetProductPriceList(GetProductPriceListForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatBrandListItemDto>>> ListBrands(ListBrandsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatCategoryListItemDto>>> ListCategories(ListCategoriesForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSupplierPriceListItemDto>>> GetSupplierPricesForVariant(GetSupplierPricesForVariantForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSupplierSearchResultDto>>> SearchSuppliers(SearchSuppliersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSupplierStatisticsDto>>> GetSupplierStatistics(GetSupplierStatisticsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatInventoryLedgerItemDto>>> GetInventoryLedger(GetInventoryLedgerForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatInventoryReceiptListItemDto>>> ListInventoryReceipts(ListInventoryReceiptsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatInventoryReceiptDetailDto>>> GetInventoryReceiptDetail(GetInventoryReceiptDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatPurchaseRequestListItemDto>>> ListPurchaseRequests(ListPurchaseRequestsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatPurchaseRequestDetailDto>>> GetPurchaseRequestDetail(GetPurchaseRequestDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatRevenueByCategoryItemDto>>> GetRevenueByCategory(GetRevenueByCategoryForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSalesReportItemDto>>> GetSalesReport(GetSalesReportForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatRecentTransactionDto>>> GetRecentTransactions(GetRecentTransactionsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSalesContractListItemDto>>> ListSalesContracts(ListSalesContractsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatFinanceContractListItemDto>>> ListFinanceContracts(ListFinanceContractsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSupplierContractListItemDto>>> ListSupplierContracts(ListSupplierContractsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatVoucherListItemDto>>> ListVouchers(ListVouchersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatLeadPipelineItemDto>>> GetLeadPipeline(GetLeadPipelineForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatLeadDetailDto>>> GetLeadDetail(GetLeadDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatContactListItemDto>>> ListContacts(ListContactsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatLoyaltyMemberDto>>> GetLoyaltyMembers(GetLoyaltyMembersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatWarrantyClaimDetailDto>>> GetWarrantyClaimDetail(GetWarrantyClaimDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatWarrantyTermDto>>> GetWarrantyTerms(GetWarrantyTermsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatWorkshopPaymentListItemDto>>> ListWorkshopPayments(ListWorkshopPaymentsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatBookingListItemDto>>> ListBookings(ListBookingsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatServiceListItemDto>>> ListServices(ListServicesForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatWorkshopDashboardDto>>> GetWorkshopDashboard(GetWorkshopDashboardForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatVehiclePortfolioItemDto>>> GetVehiclePortfolio(GetVehiclePortfolioForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatEmployeeListItemDto>>> ListEmployees(ListEmployeesForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatEmployeeKpiDto>>> GetEmployeeKpi(GetEmployeeKpiForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatStaffPerformanceItemDto>>> GetStaffPerformance(GetStaffPerformanceForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatWarehouseReportDto>>> GetWarehouseReport(GetWarehouseReportForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatRevenueAnalysisDto>>> GetRevenueAnalysis(GetRevenueAnalysisForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatSupplierDebtDetailDto>>> GetSupplierDebtDetail(GetSupplierDebtDetailForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatExpenseListItemDto>>> ListExpenses(ListExpensesForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatPurchaseInvoiceListItemDto>>> ListPurchaseInvoices(ListPurchaseInvoicesForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatActiveShipmentListItemDto>>> GetActiveShipments(GetActiveShipmentsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatLogisticsDashboardDto>>> GetLogisticsDashboard(GetLogisticsDashboardForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatFulfillmentOrderListItemDto>>> GetFulfillmentOrders(GetFulfillmentOrdersForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatShippingFeeDto>>> CalculateShippingFee(CalculateShippingFeeForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatCreatePurchaseRequestResultDto>>> CreatePurchaseRequest(CreatePurchaseRequestForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatNewsListItemDto>>> ListNews(ListNewsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatDebtLogMissingProofItemDto>>> GetDebtLogsMissingProofs(GetDebtLogsMissingProofsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatConversionToolDto>>> GetConversionTools(GetConversionToolsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatPayrollSummaryItemDto>>> GetPayrollSummary(GetPayrollSummaryForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatCommissionRecordItemDto>>> GetCommissionRecords(GetCommissionRecordsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatStoreSettingsDto>>> GetStoreSettings(GetStoreSettingsForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ChatUserRoleListItemDto>>> ListUsersAndRoles(ListUsersAndRolesForChatRequest request, CancellationToken cancellationToken);
    public Task<Result<ChatToolEnvelope<ProductViewHistoryDto>>> GetProductViewHistory(GetProductViewHistoryForChatRequest request, CancellationToken cancellationToken);
}

public class S_InternalChatTools : IS_InternalChatTools
{
    private readonly ISender _sender;
    private readonly IChatToolCatalogProvider _catalogProvider;

    public S_InternalChatTools(ISender sender, IChatToolCatalogProvider catalogProvider)
    {
        _sender = sender;
        _catalogProvider = catalogProvider;
    }

    public List<string> GetActiveTools()
    {
        return _catalogProvider.GetCatalog().Where(t => t.Status == "active").Select(t => t.Name).ToList();
    }

    public async Task<Result<ChatToolEnvelope<ChatProductSearchDto>>> SearchProducts(SearchProductsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new SearchProductsForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatProductStockDto>>> GetProductStock(GetProductStockForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductStockForChatQuery { ProductId = request.ProductId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatLowStockProductDto>>> GetLowStockProducts(GetLowStockProductsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetLowStockProductsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatOrderStatusDto>>> GetOrderStatus(GetOrderStatusForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetOrderStatusForChatQuery { Keyword = request.Keyword }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatDailyRevenueDto>>> GetSalesSummary(GetSalesSummaryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetSalesSummaryForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatTopSellingProductDto>>> GetTopSelling(GetTopSellingForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetTopSellingForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<Ga4TrafficRowDto>>> GetGa4Traffic(GetGa4TrafficForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetGa4TrafficForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Breakdown = request.Breakdown,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatProductDetailDto>>> GetProductDetail(GetProductDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductDetailForChatQuery { ProductId = request.ProductId },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatInventoryReportItemDto>>> GetInventoryReport(GetInventoryReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetInventoryReportForChatQuery
            {
                Limit = request.Limit,
                SearchTerm = request.SearchTerm,
                Month = request.Month,
                Year = request.Year
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatOrderListItemDto>>> ListOrders(ListOrdersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListOrdersForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                StatusId = request.StatusId,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatOrderStatisticsDto>>> GetOrderStatistics(GetOrderStatisticsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetOrderStatisticsForChatQuery { FromDate = request.FromDate, ToDate = request.ToDate },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatCustomerProfileDto>>> GetCustomerProfile(GetCustomerProfileForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetCustomerProfileForChatQuery { CustomerId = request.CustomerId },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatCustomerSearchResultDto>>> SearchCustomers(SearchCustomersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new SearchCustomersForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatRepairOrderListItemDto>>> ListRepairOrders(ListRepairOrdersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListRepairOrdersForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatRepairOrderDetailDto>>> GetRepairOrderDetail(GetRepairOrderDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetRepairOrderDetailForChatQuery { Keyword = request.Keyword },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatWarrantyClaimListItemDto>>> ListWarrantyClaims(ListWarrantyClaimsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListWarrantyClaimsForChatQuery { StatusId = request.StatusId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatPnlReportDto>>> GetPnlReport(GetPnlReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPnlReportForChatQuery { FromDate = request.FromDate, ToDate = request.ToDate },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSupplierDebtListItemDto>>> GetSuppliersWithDebt(GetSuppliersWithDebtForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetSuppliersWithDebtForChatQuery { Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatShipmentTrackingDto>>> GetShipmentTracking(GetShipmentTrackingForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetShipmentTrackingForChatQuery { Keyword = request.Keyword },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatDashboardOverviewDto>>> GetDashboardOverview(GetDashboardOverviewForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetDashboardOverviewForChatQuery(), cancellationToken);
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatBookingAppointmentListItemDto>>> ListBookingAppointments(ListBookingAppointmentsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListBookingAppointmentsForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatProductPriceListItemDto>>> GetProductPriceList(GetProductPriceListForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductPriceListForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatBrandListItemDto>>> ListBrands(ListBrandsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListBrandsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatCategoryListItemDto>>> ListCategories(ListCategoriesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListCategoriesForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSupplierPriceListItemDto>>> GetSupplierPricesForVariant(GetSupplierPricesForVariantForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetSupplierPricesForVariantForChatQuery { VariantId = request.VariantId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSupplierSearchResultDto>>> SearchSuppliers(SearchSuppliersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new SearchSuppliersForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSupplierStatisticsDto>>> GetSupplierStatistics(GetSupplierStatisticsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSupplierStatisticsForChatQuery(), cancellationToken);
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatInventoryLedgerItemDto>>> GetInventoryLedger(GetInventoryLedgerForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetInventoryLedgerForChatQuery
            {
                ProductId = request.ProductId,
                VariantId = request.VariantId,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatInventoryReceiptListItemDto>>> ListInventoryReceipts(ListInventoryReceiptsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListInventoryReceiptsForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatInventoryReceiptDetailDto>>> GetInventoryReceiptDetail(GetInventoryReceiptDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetInventoryReceiptDetailForChatQuery { Keyword = request.Keyword },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatPurchaseRequestListItemDto>>> ListPurchaseRequests(ListPurchaseRequestsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListPurchaseRequestsForChatQuery { StatusId = request.StatusId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatPurchaseRequestDetailDto>>> GetPurchaseRequestDetail(GetPurchaseRequestDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPurchaseRequestDetailForChatQuery { Keyword = request.Keyword },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatRevenueByCategoryItemDto>>> GetRevenueByCategory(GetRevenueByCategoryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetRevenueByCategoryForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSalesReportItemDto>>> GetSalesReport(GetSalesReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetSalesReportForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatRecentTransactionDto>>> GetRecentTransactions(GetRecentTransactionsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetRecentTransactionsForChatQuery { Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSalesContractListItemDto>>> ListSalesContracts(ListSalesContractsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListSalesContractsForChatQuery { StatusId = request.StatusId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatFinanceContractListItemDto>>> ListFinanceContracts(ListFinanceContractsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListFinanceContractsForChatQuery { StatusId = request.StatusId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSupplierContractListItemDto>>> ListSupplierContracts(ListSupplierContractsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListSupplierContractsForChatQuery { StatusId = request.StatusId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatVoucherListItemDto>>> ListVouchers(ListVouchersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListVouchersForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatLeadPipelineItemDto>>> GetLeadPipeline(GetLeadPipelineForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetLeadPipelineForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatLeadDetailDto>>> GetLeadDetail(GetLeadDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetLeadDetailForChatQuery { Keyword = request.Keyword }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatContactListItemDto>>> ListContacts(ListContactsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListContactsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatLoyaltyMemberDto>>> GetLoyaltyMembers(GetLoyaltyMembersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetLoyaltyMembersForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatWarrantyClaimDetailDto>>> GetWarrantyClaimDetail(GetWarrantyClaimDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetWarrantyClaimDetailForChatQuery { Keyword = request.Keyword },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatWarrantyTermDto>>> GetWarrantyTerms(GetWarrantyTermsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetWarrantyTermsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatWorkshopPaymentListItemDto>>> ListWorkshopPayments(ListWorkshopPaymentsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListWorkshopPaymentsForChatQuery { Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatBookingListItemDto>>> ListBookings(ListBookingsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListBookingsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatServiceListItemDto>>> ListServices(ListServicesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListServicesForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatWorkshopDashboardDto>>> GetWorkshopDashboard(GetWorkshopDashboardForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetWorkshopDashboardForChatQuery { FromDate = request.FromDate, ToDate = request.ToDate },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatVehiclePortfolioItemDto>>> GetVehiclePortfolio(GetVehiclePortfolioForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetVehiclePortfolioForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatEmployeeListItemDto>>> ListEmployees(ListEmployeesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListEmployeesForChatQuery { Keyword = request.Keyword, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatEmployeeKpiDto>>> GetEmployeeKpi(GetEmployeeKpiForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmployeeKpiForChatQuery(request.EmployeeId), cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatStaffPerformanceItemDto>>> GetStaffPerformance(GetStaffPerformanceForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetStaffPerformanceForChatQuery
            {
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatWarehouseReportDto>>> GetWarehouseReport(GetWarehouseReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetWarehouseReportForChatQuery { FromDate = request.FromDate, ToDate = request.ToDate },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatRevenueAnalysisDto>>> GetRevenueAnalysis(GetRevenueAnalysisForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetRevenueAnalysisForChatQuery { FromDate = request.FromDate, ToDate = request.ToDate },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatSupplierDebtDetailDto>>> GetSupplierDebtDetail(GetSupplierDebtDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetSupplierDebtDetailForChatQuery { SupplierId = request.SupplierId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatExpenseListItemDto>>> ListExpenses(ListExpensesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListExpensesForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatPurchaseInvoiceListItemDto>>> ListPurchaseInvoices(ListPurchaseInvoicesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ListPurchaseInvoicesForChatQuery { Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatActiveShipmentListItemDto>>> GetActiveShipments(GetActiveShipmentsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetActiveShipmentsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatLogisticsDashboardDto>>> GetLogisticsDashboard(GetLogisticsDashboardForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetLogisticsDashboardForChatQuery { Range = request.Range },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatFulfillmentOrderListItemDto>>> GetFulfillmentOrders(GetFulfillmentOrdersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetFulfillmentOrdersForChatQuery
            {
                Status = request.Status,
                Carrier = request.Carrier,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatShippingFeeDto>>> CalculateShippingFee(CalculateShippingFeeForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CalculateShippingFeeForChatQuery
            {
                ProvinceId = request.ProvinceId,
                WardId = request.WardId,
                ProductVariantId = request.ProductVariantId,
                Quantity = request.Quantity
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatCreatePurchaseRequestResultDto>>> CreatePurchaseRequest(CreatePurchaseRequestForChatRequest request, CancellationToken cancellationToken)
    {
        var items = JsonSerializer.Deserialize<List<ChatCreatePurchaseRequestItemInput>>(
                request.ItemsJson,
                JsonSerializerOptions.Web) ??
            [];
        var result = await _sender.Send(
            new CreatePurchaseRequestForChatCommand { Items = items, Note = request.Note },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatNewsListItemDto>>> ListNews(ListNewsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListNewsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatDebtLogMissingProofItemDto>>> GetDebtLogsMissingProofs(GetDebtLogsMissingProofsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetDebtLogsMissingProofsForChatQuery { Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatConversionToolDto>>> GetConversionTools(GetConversionToolsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetConversionToolsForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatPayrollSummaryItemDto>>> GetPayrollSummary(GetPayrollSummaryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetPayrollSummaryForChatQuery
            {
                EmployeeId = request.EmployeeId,
                Month = request.Month,
                Year = request.Year,
                Limit = request.Limit
            },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatCommissionRecordItemDto>>> GetCommissionRecords(GetCommissionRecordsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetCommissionRecordsForChatQuery { EmployeeId = request.EmployeeId, Limit = request.Limit },
            cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatStoreSettingsDto>>> GetStoreSettings(GetStoreSettingsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetStoreSettingsForChatQuery(), cancellationToken);
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ChatUserRoleListItemDto>>> ListUsersAndRoles(ListUsersAndRolesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new ListUsersAndRolesForChatQuery { Limit = request.Limit }, cancellationToken)
            ;
        return result;
    }

    public async Task<Result<ChatToolEnvelope<ProductViewHistoryDto>>> GetProductViewHistory(GetProductViewHistoryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductViewHistoryForChatQuery(request.VisitorKey, request.CustomerKeyword, request.Limit),
            cancellationToken)
            ;
        return result;
    }
}