using Application.Models.Request;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers;

[Route("[controller]/[action]")]
[Authorize]
[Attributes.LocalhostOnly]
[DisableRateLimiting]
public class InternalChatToolsController : ApiController
{
    private readonly IS_InternalChatTools _s_InternalChatTools;

    public InternalChatToolsController(IS_InternalChatTools internalChatToolsService)
    {
        _s_InternalChatTools = internalChatToolsService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetManifest()
    {
        var tools = _s_InternalChatTools.GetActiveTools();
        var buildId = typeof(InternalChatToolsController).Assembly.GetName().Version?.ToString() ?? "dev";
        return Ok(new { tools, buildId });
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> SearchProducts([FromBody] SearchProductsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.SearchProducts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetProductStock([FromBody] GetProductStockForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetProductStock(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetLowStockProducts([FromBody] GetLowStockProductsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetLowStockProducts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetOrderStatus([FromBody] GetOrderStatusForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetOrderStatus(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetSalesSummary([FromBody] GetSalesSummaryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetSalesSummary(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetTopSelling([FromBody] GetTopSellingForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetTopSelling(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetGa4Traffic([FromBody] GetGa4TrafficForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetGa4Traffic(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetProductDetail([FromBody] GetProductDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetProductDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.InventoryReportManagement.View)]
    public async Task<IActionResult> GetInventoryReport([FromBody] GetInventoryReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetInventoryReport(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> ListOrders([FromBody] ListOrdersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListOrders(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetOrderStatistics([FromBody] GetOrderStatisticsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetOrderStatistics(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.CustomerManagement.View)]
    public async Task<IActionResult> GetCustomerProfile([FromBody] GetCustomerProfileForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetCustomerProfile(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.CustomerManagement.View)]
    public async Task<IActionResult> SearchCustomers([FromBody] SearchCustomersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.SearchCustomers(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> ListRepairOrders([FromBody] ListRepairOrdersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListRepairOrders(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetRepairOrderDetail([FromBody] GetRepairOrderDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetRepairOrderDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> ListWarrantyClaims([FromBody] ListWarrantyClaimsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListWarrantyClaims(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.DashboardManagement.View)]
    public async Task<IActionResult> GetPnlReport([FromBody] GetPnlReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetPnlReport(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetSuppliersWithDebt([FromBody] GetSuppliersWithDebtForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetSuppliersWithDebt(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetShipmentTracking([FromBody] GetShipmentTrackingForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetShipmentTracking(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetDashboardOverview([FromBody] GetDashboardOverviewForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetDashboardOverview(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.View)]
    public async Task<IActionResult> ListBookingAppointments([FromBody] ListBookingAppointmentsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListBookingAppointments(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ProductManagement.View)]
    public async Task<IActionResult> GetProductPriceList([FromBody] GetProductPriceListForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetProductPriceList(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> ListBrands([FromBody] ListBrandsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListBrands(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> ListCategories([FromBody] ListCategoriesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListCategories(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> GetSupplierPricesForVariant([FromBody] GetSupplierPricesForVariantForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetSupplierPricesForVariant(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> SearchSuppliers([FromBody] SearchSuppliersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.SearchSuppliers(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.SupplierManagement.View)]
    public async Task<IActionResult> GetSupplierStatistics([FromBody] GetSupplierStatisticsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetSupplierStatistics(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.LedgerManagement.View)]
    public async Task<IActionResult> GetInventoryLedger([FromBody] GetInventoryLedgerForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetInventoryLedger(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> ListInventoryReceipts([FromBody] ListInventoryReceiptsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListInventoryReceipts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> GetInventoryReceiptDetail([FromBody] GetInventoryReceiptDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetInventoryReceiptDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
    public async Task<IActionResult> ListPurchaseRequests([FromBody] ListPurchaseRequestsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListPurchaseRequests(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.View)]
    public async Task<IActionResult> GetPurchaseRequestDetail([FromBody] GetPurchaseRequestDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetPurchaseRequestDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetRevenueByCategory([FromBody] GetRevenueByCategoryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetRevenueByCategory(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetSalesReport([FromBody] GetSalesReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetSalesReport(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.DashboardManagement.View)]
    public async Task<IActionResult> GetRecentTransactions([FromBody] GetRecentTransactionsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetRecentTransactions(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.ContractManagement.View)]
    public async Task<IActionResult> ListSalesContracts([FromBody] ListSalesContractsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListSalesContracts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.FinanceContractManagement.View)]
    public async Task<IActionResult> ListFinanceContracts([FromBody] ListFinanceContractsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListFinanceContracts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.SupplierContractManagement.View)]
    public async Task<IActionResult> ListSupplierContracts([FromBody] ListSupplierContractsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListSupplierContracts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.CustomerVoucherManagement.View)]
    public async Task<IActionResult> ListVouchers([FromBody] ListVouchersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListVouchers(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.LeadManagement.View)]
    public async Task<IActionResult> GetLeadPipeline([FromBody] GetLeadPipelineForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetLeadPipeline(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.LeadManagement.View)]
    public async Task<IActionResult> GetLeadDetail([FromBody] GetLeadDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetLeadDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.ContactManagement.View)]
    public async Task<IActionResult> ListContacts([FromBody] ListContactsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListContacts(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.CustomerCareManagement.View)]
    public async Task<IActionResult> GetLoyaltyMembers([FromBody] GetLoyaltyMembersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetLoyaltyMembers(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetWarrantyClaimDetail([FromBody] GetWarrantyClaimDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetWarrantyClaimDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> GetWarrantyTerms([FromBody] GetWarrantyTermsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetWarrantyTerms(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> ListWorkshopPayments([FromBody] ListWorkshopPaymentsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListWorkshopPayments(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.BookingManagement.View)]
    public async Task<IActionResult> ListBookings([FromBody] ListBookingsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListBookings(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.RepairOrderManagement.View)]
    public async Task<IActionResult> ListServices([FromBody] ListServicesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListServices(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.DashboardManagement.View)]
    public async Task<IActionResult> GetWorkshopDashboard([FromBody] GetWorkshopDashboardForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetWorkshopDashboard(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.CustomerManagement.View)]
    public async Task<IActionResult> GetVehiclePortfolio([FromBody] GetVehiclePortfolioForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetVehiclePortfolio(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.EmployeeManagement.View)]
    public async Task<IActionResult> ListEmployees([FromBody] ListEmployeesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListEmployees(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.EmployeeManagement.View)]
    public async Task<IActionResult> GetEmployeeKpi([FromBody] GetEmployeeKpiForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetEmployeeKpi(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetStaffPerformance([FromBody] GetStaffPerformanceForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetStaffPerformance(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetWarehouseReport([FromBody] GetWarehouseReportForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetWarehouseReport(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.DashboardManagement.View)]
    public async Task<IActionResult> GetRevenueAnalysis([FromBody] GetRevenueAnalysisForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetRevenueAnalysis(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetSupplierDebtDetail([FromBody] GetSupplierDebtDetailForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetSupplierDebtDetail(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.DashboardManagement.View)]
    public async Task<IActionResult> ListExpenses([FromBody] ListExpensesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListExpenses(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ReceiptManagement.View)]
    public async Task<IActionResult> ListPurchaseInvoices([FromBody] ListPurchaseInvoicesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListPurchaseInvoices(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetActiveShipments([FromBody] GetActiveShipmentsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetActiveShipments(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetLogisticsDashboard([FromBody] GetLogisticsDashboardForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetLogisticsDashboard(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> GetFulfillmentOrders([FromBody] GetFulfillmentOrdersForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetFulfillmentOrders(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Order.OrderManagement.View)]
    public async Task<IActionResult> CalculateShippingFee([FromBody] CalculateShippingFeeForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.CalculateShippingFee(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.PurchaseRequestManagement.Create)]
    public async Task<IActionResult> CreatePurchaseRequest([FromBody] CreatePurchaseRequestForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.CreatePurchaseRequest(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.NewsManagement.View)]
    public async Task<IActionResult> ListNews([FromBody] ListNewsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListNews(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Accountant.DebtPaymentManagement.View)]
    public async Task<IActionResult> GetDebtLogsMissingProofs([FromBody] GetDebtLogsMissingProofsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetDebtLogsMissingProofs(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> GetConversionTools([FromBody] GetConversionToolsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetConversionTools(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.PayrollManagement.View)]
    public async Task<IActionResult> GetPayrollSummary([FromBody] GetPayrollSummaryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetPayrollSummary(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.PayrollManagement.View)]
    public async Task<IActionResult> GetCommissionRecords([FromBody] GetCommissionRecordsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetCommissionRecords(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.SettingManagement.View)]
    public async Task<IActionResult> GetStoreSettings([FromBody] GetStoreSettingsForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetStoreSettings(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Admin.UserManagement.View)]
    public async Task<IActionResult> ListUsersAndRoles([FromBody] ListUsersAndRolesForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.ListUsersAndRoles(request, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.CustomerCareManagement.View)]
    public async Task<IActionResult> GetProductViewHistory([FromBody] GetProductViewHistoryForChatRequest request, CancellationToken cancellationToken)
    {
        var result = await _s_InternalChatTools.GetProductViewHistory(request, cancellationToken);
        return HandleResult(result);
    }
}