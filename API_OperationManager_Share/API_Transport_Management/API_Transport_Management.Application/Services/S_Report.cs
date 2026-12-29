using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_Report
    {
        Task<ResponseData<MRes_Report_Overview>> GetOverview(MReq_Report_Overview request);
        Task<ResponseData<MRes_Report_OperationDetail>> GetOperationDetail(MReq_Report_OperationDetail request);
        Task<ResponseData<MRes_Report_ExpenseDetail>> GetExpenseDetail(MReq_Report_ExpenseDetail request);
        Task<ResponseData<MRes_Report_IncidentDetail>> GetIncidentDetail(MReq_Report_IncidentDetail request);
        Task<ResponseData<MRes_Report_FleetUsageDetail>> GetFleetUsageDetail(MReq_Report_FleetUsageDetail request);
    }

    public class S_Report : IS_Report
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_Report(MainDbContext context, ICurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        /// <summary>Scope Supplier của các đơn vị; giữ đơn vị đã xóa để đọc nghiệp vụ lịch sử.</summary>
        private IQueryable<BusinessUnit> Scoped()
        {
            return _context.BusinessUnits
                .Where(x => _currentUser.AccountType == EN_Account_Type.ADM
                    || x.SupplierId == _currentUser.SupplierId);
        }

        /// <summary>Tổng hợp Request theo ngày tạo, mủ dự kiến và Trip theo ngày bắt đầu; không tải graph nghiệp vụ.</summary>
        public async Task<ResponseData<MRes_Report_OperationDetail>> GetOperationDetail(MReq_Report_OperationDetail request)
        {
            var res = new ResponseData<MRes_Report_OperationDetail>();
            try
            {
                if (request == null || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn đủ khoảng ngày; ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                    return accessError;

                var data = new MRes_Report_OperationDetail { FromDate = request.FromDate.Value, ToDate = request.ToDate.Value };
                var fromDate = data.FromDate.ToDateTime(TimeOnly.MinValue);
                DateTime? untilDate = data.ToDate == DateOnly.MaxValue ? null
                    : data.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
                var supplierUnitIds = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId).Select(x => x.Id);
                var requests = _context.TransportRequests.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.BusinessUnitId) && x.Status != -1
                        && (x.BusinessUnit.Status != -1 || x.Status == (short)EN_TransportRequest_Status.Completed
                            || x.Status == (short)EN_TransportRequest_Status.Cancelled)
                        && x.CreatedAt >= fromDate);
                var trips = _context.Trips.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.BusinessUnitId) && x.Status != -1
                        && (x.BusinessUnit.Status != -1 || x.Status == (short)EN_Trip_Status.Completed
                            || x.Status == (short)EN_Trip_Status.Cancelled)
                        && x.FromDate >= fromDate);
                if (untilDate.HasValue)
                {
                    requests = requests.Where(x => x.CreatedAt < untilDate.Value);
                    trips = trips.Where(x => x.FromDate < untilDate.Value);
                }

                // Mỗi Request đếm một lần; không join chi tiết mủ trước khi đếm.
                var requestGroups = await requests.GroupBy(x => x.Status)
                    .Select(g => new { Status = g.Key, Count = g.LongCount() }).ToListAsync();
                if (requestGroups.Count > 0)
                {
                    data.TotalRequestCount = requestGroups.Sum(x => x.Count);
                    data.PendingRequestCount = requestGroups.Where(x => x.Status == (short)EN_TransportRequest_Status.PendingDispatch).Sum(x => x.Count);
                    data.DispatchedRequestCount = requestGroups.Where(x => x.Status == (short)EN_TransportRequest_Status.Dispatched).Sum(x => x.Count);
                    data.InProgressRequestCount = requestGroups.Where(x => x.Status == (short)EN_TransportRequest_Status.InProgress).Sum(x => x.Count);
                    data.CompletedRequestCount = requestGroups.Where(x => x.Status == (short)EN_TransportRequest_Status.Completed).Sum(x => x.Count);
                    data.CancelledRequestCount = requestGroups.Where(x => x.Status == (short)EN_TransportRequest_Status.Cancelled).Sum(x => x.Count);
                }
                var estimated = await requests
                    .Where(x => x.Type == (int)EN_TransportRequest_Type.LatexTransport
                        && x.Status != (short)EN_TransportRequest_Status.Cancelled)
                    .GroupBy(x => 1)
                    .Select(g => new
                    {
                        Water = g.Sum(x => x.WeightWater ?? 0m),
                        Impurity = g.Sum(x => x.WeightImpurity ?? 0m)
                    }).FirstOrDefaultAsync();
                if (estimated != null)
                {
                    data.TotalEstimatedWaterKg = estimated.Water;
                    data.TotalEstimatedImpurityKg = estimated.Impurity;
                    data.TotalEstimatedRubberKg = estimated.Water + estimated.Impurity;
                }

                // Trip không nhân theo Request/xe; lượt phân công chỉ đếm Active, cùng Supplier.
                var tripSummary = await trips.GroupBy(x => 1)
                    .Select(g => new { Count = g.LongCount(), DirectCount = g.Sum(x => x.IsDirect ? 1L : 0L) }).FirstOrDefaultAsync();
                if (tripSummary != null)
                {
                    data.TotalTripCount = tripSummary.Count;
                    data.DirectTripCount = tripSummary.DirectCount;
                    data.FromRequestTripCount = tripSummary.Count - tripSummary.DirectCount;
                }
                data.TotalAssignmentCount = await _context.TransportVehicleTrips.AsNoTracking()
                    .LongCountAsync(x => trips.Select(t => t.Id).Contains(x.TripId)
                        && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                        && x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId
                        && x.Driver.SupplierId == request.SupplierId);
                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Tổng tiền phiếu theo trạng thái; tiền đã duyệt theo ngày/đơn vị và chứng từ theo loại.</summary>
        public async Task<ResponseData<MRes_Report_ExpenseDetail>> GetExpenseDetail(MReq_Report_ExpenseDetail request)
        {
            var res = new ResponseData<MRes_Report_ExpenseDetail>();
            try
            {
                if (request == null || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn đủ khoảng ngày; ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                    return accessError;

                var data = new MRes_Report_ExpenseDetail
                {
                    FromDate = request.FromDate.Value, ToDate = request.ToDate.Value, GroupByMonth = request.GroupByMonth
                };
                var fromDate = data.FromDate.ToDateTime(TimeOnly.MinValue);
                DateTime? untilDate = data.ToDate == DateOnly.MaxValue ? null
                    : data.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
                var supplierUnitIds = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId).Select(x => x.Id);
                var expenses = _context.TransportVehicleTripExpenses.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.TransportVehicleTrip.Trip.BusinessUnitId)
                        && (!x.TransportVehicleTrip.BusinessUnitId.HasValue
                            || supplierUnitIds.Contains(x.TransportVehicleTrip.BusinessUnitId.Value))
                        && x.Status != -1 && x.ExpenseDate >= fromDate);
                if (untilDate.HasValue)
                    expenses = expenses.Where(x => x.ExpenseDate < untilDate.Value);

                // Tiền cấp phiếu: ép long trước SUM, không join chứng từ và không tự sửa giá trị FE đã lưu.
                var statusGroups = await expenses.GroupBy(x => x.Status)
                    .Select(g => new { Status = g.Key, Count = g.LongCount(), Amount = g.Sum(x => (long)x.TotalAmount) }).ToListAsync();
                if (statusGroups.Count > 0)
                {
                    data.TotalTicketCount = statusGroups.Sum(x => x.Count);
                    data.PendingCount = statusGroups.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval).Sum(x => x.Count);
                    data.PendingAmount = statusGroups.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval).Sum(x => x.Amount);
                    data.ApprovedCount = statusGroups.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Approved).Sum(x => x.Count);
                    data.ApprovedAmount = statusGroups.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Approved).Sum(x => x.Amount);
                    data.CancelledCount = statusGroups.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Cancelled).Sum(x => x.Count);
                    data.CancelledAmount = statusGroups.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Cancelled).Sum(x => x.Amount);
                }
                var approved = expenses.Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Approved);
                var approvedData = approved.Select(x => new
                {
                    x.ExpenseDate,
                    UnitId = x.TransportVehicleTrip.BusinessUnitId,
                    UnitName = x.TransportVehicleTrip.BusinessUnitId.HasValue ? x.TransportVehicleTrip.BusinessUnit.Name : "",
                    Amount = (long)x.TotalAmount
                });
                var dateGroups = await approvedData.GroupBy(x => new
                    { x.ExpenseDate.Year, x.ExpenseDate.Month, Day = request.GroupByMonth ? 1 : x.ExpenseDate.Day })
                    .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Day, Amount = g.Sum(x => x.Amount) }).ToListAsync();
                data.ByDateObjs = dateGroups.OrderBy(x => x.Year).ThenBy(x => x.Month).ThenBy(x => x.Day)
                    .Select(x => new MRes_Report_ExpenseByDate
                    {
                        Date = new DateOnly(x.Year, x.Month, x.Day),
                        ApprovedAmount = x.Amount
                    }).ToList();
                data.ByUnitObjs = await approvedData.GroupBy(x => new { x.UnitId, x.UnitName })
                    .Select(g => new MRes_Report_ExpenseByUnit
                    {
                        BusinessUnitId = g.Key.UnitId, BusinessUnitName = g.Key.UnitName,
                        TicketCount = g.LongCount(), ApprovedAmount = g.Sum(x => x.Amount)
                    }).OrderBy(x => x.BusinessUnitId).ToListAsync();

                // Tiền phân loại lấy riêng từ chứng từ của phiếu đã duyệt; có thể khác tổng tiền cấp phiếu.
                var documents = _context.TripExpenseDocuments.AsNoTracking()
                    .Where(x => approved.Select(e => e.Id).Contains(x.TransportVehicleTripExpenseId))
                    .Select(x => new { x.ExpenseType, Amount = (long)x.Amount });
                data.ByExpenseTypeObjs = await documents.GroupBy(x => x.ExpenseType)
                    .Select(g => new MRes_Report_ExpenseByType
                    {
                        ExpenseType = g.Key, Count = g.LongCount(), Amount = g.Sum(x => x.Amount)
                    }).OrderBy(x => x.ExpenseType).ToListAsync();
                if (data.ByExpenseTypeObjs.Count > 0)
                    data.TotalDocumentCount = data.ByExpenseTypeObjs.Sum(x => x.Count);
                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Sự cố theo OccurredAt; trả danh sách cơ bản và đếm trạng thái hiện tại trên cùng tập kết quả.</summary>
        public async Task<ResponseData<MRes_Report_IncidentDetail>> GetIncidentDetail(MReq_Report_IncidentDetail request)
        {
            var res = new ResponseData<MRes_Report_IncidentDetail>();
            try
            {
                if (request == null || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn đủ khoảng ngày; ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                    return accessError;

                var data = new MRes_Report_IncidentDetail { FromDate = request.FromDate.Value, ToDate = request.ToDate.Value };
                var fromDate = data.FromDate.ToDateTime(TimeOnly.MinValue);
                var supplierUnitIds = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId).Select(x => x.Id);
                var incidents = _context.TransportIncidentReports.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.TransportVehicleTrip.Trip.BusinessUnitId)
                        && x.TransportVehicleTrip.Trip.BusinessUnit.Status != -1
                        && x.TransportVehicleTrip.Trip.Status != -1 && x.Status != -1 && x.OccurredAt >= fromDate);
                if (data.ToDate != DateOnly.MaxValue)
                {
                    var untilDate = data.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    incidents = incidents.Where(x => x.OccurredAt < untilDate);
                }
                data.IncidentRowObjs = await incidents.OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id)
                    .Select(x => new MRes_Report_IncidentRow
                    {
                        Id = x.Id, Code = x.Code, OccurredAt = x.OccurredAt,
                        BusinessUnitName = x.TransportVehicleTrip.Trip.BusinessUnit.Name,
                        TripId = x.TransportVehicleTrip.TripId, TripCode = x.TransportVehicleTrip.Trip.Code,
                        VehiclePlate = x.TransportVehicleTrip.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId
                            ? x.TransportVehicleTrip.TransportVehicle.LicensePlate : "",
                        DriverObj = x.TransportVehicleTrip.Driver.SupplierId == request.SupplierId
                            ? new MRes_Report_Driver
                            {
                                Id = x.TransportVehicleTrip.DriverId,
                                FirstName = x.TransportVehicleTrip.Driver.FirstName,
                                LastName = x.TransportVehicleTrip.Driver.LastName
                            } : null,
                        Remark = x.Remark, Status = x.Status,
                        ResolutionRemark = x.ResolutionRemark,
                        ResolvedAt = x.Status == (short)EN_TransportIncidentReport_Status.Resolved ? x.UpdatedAt : null
                    }).ToListAsync();
                data.TotalIncidents = data.IncidentRowObjs.Count;
                data.OpenIncidents = data.IncidentRowObjs.LongCount(x => x.Status == (short)EN_TransportIncidentReport_Status.Created);
                data.ResolvedIncidents = data.IncidentRowObjs.LongCount(x => x.Status == (short)EN_TransportIncidentReport_Status.Resolved);
                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Bốn thẻ và bốn bảng đội xe toàn Supplier; tổng hợp phân công Active của chuyến bắt đầu trong kỳ.</summary>
        public async Task<ResponseData<MRes_Report_FleetUsageDetail>> GetFleetUsageDetail(MReq_Report_FleetUsageDetail request)
        {
            var res = new ResponseData<MRes_Report_FleetUsageDetail>();
            try
            {
                if (request == null || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn đủ khoảng ngày; ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }
                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                    return accessError;

                var data = new MRes_Report_FleetUsageDetail
                {
                    FromDate = request.FromDate.Value,
                    ToDate = request.ToDate.Value
                };
                var fromDate = data.FromDate.ToDateTime(TimeOnly.MinValue);
                DateTime? untilDate = data.ToDate == DateOnly.MaxValue ? null
                    : data.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
                var now = DateTime.Now;
                var supplierUnitIds = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId)
                    .Select(x => x.Id);

                // 1. Gom tại DB theo xe/tài xế, không tải từng Trip hoặc nhân số liệu qua các bảng con.
                var assignments = _context.TransportVehicleTrips.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.Trip.BusinessUnitId)
                        && x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId
                        && x.Driver.SupplierId == request.SupplierId
                        && x.Status == (short)EN_TransportVehicleTrip_Status.Active
                        && x.Trip.Status != -1
                        && (x.Trip.BusinessUnit.Status != -1 || x.Trip.Status == (short)EN_Trip_Status.Completed
                            || x.Trip.Status == (short)EN_Trip_Status.Cancelled)
                        && x.Trip.FromDate >= fromDate);
                if (untilDate.HasValue)
                    assignments = assignments.Where(x => x.Trip.FromDate < untilDate.Value);
                var assignmentData = assignments.Select(x => new
                {
                    x.TransportVehicleId,
                    x.DriverId,
                    x.Trip.Status,
                    PlannedKm = x.Trip.Status == (short)EN_Trip_Status.Cancelled ? 0d : (double)x.Trip.Distance
                });
                var vehicleTotals = assignmentData.GroupBy(x => x.TransportVehicleId)
                    .Select(g => new
                    {
                        Id = g.Key,
                        TotalTrips = (long?)g.LongCount(),
                        PlannedKm = (double?)g.Sum(x => x.PlannedKm)
                    });
                var driverTotals = assignmentData.GroupBy(x => x.DriverId)
                    .Select(g => new
                    {
                        Id = g.Key,
                        TotalTrips = (long?)g.LongCount(),
                        CompletedTrips = (long?)g.Sum(x => x.Status == (short)EN_Trip_Status.Completed ? 1L : 0L),
                        PlannedKm = (double?)g.Sum(x => x.PlannedKm)
                    });
                var vehicles = _context.TransportVehicles.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.BusinessUnitId) && x.BusinessUnit.Status != -1
                        && (x.Status == 0 || x.Status == 1));
                var vehicleRows = from v in vehicles
                                  join totals in vehicleTotals on v.Id equals totals.Id into grouped
                                  from totals in grouped.DefaultIfEmpty()
                                  select new MRes_Report_VehiclePerfRow
                                  {
                                      VehicleId = v.Id,
                                      LicensePlate = v.LicensePlate,
                                      Code = v.Code,
                                      BusinessUnitName = v.BusinessUnit.Name,
                                      Type = v.Type,
                                      Odometer = v.Odometer,
                                      Status = v.Status,
                                      TotalTrips = totals.TotalTrips ?? 0,
                                      PlannedKm = totals.PlannedKm ?? 0,
                                      // Khả dụng tại hiện tại, không dùng kỳ báo cáo làm lịch kiểm rảnh.
                                      IsAvailable = v.Status == 1
                                          && !v.VehicleHandovers.Any(h => h.Status == (short)EN_VehicleHandover_Status.Pending)
                                          && !v.VehicleBorrowings.Any(b => b.Status == (short)EN_VehicleBorrowing_Status.Approved
                                              && b.ReturnedAt == null && (now < b.BorrowedAt || now >= b.ExpectedAt))
                                          && !v.TransportVehicleTrips.Any(t => t.Status == (short)EN_TransportVehicleTrip_Status.Active
                                              && t.Trip.BusinessUnit.SupplierId == request.SupplierId
                                              && t.Trip.Status != -1 && t.Trip.Status != (short)EN_Trip_Status.Cancelled
                                              && ((t.StartedAt.HasValue && !t.EndedAt.HasValue)
                                                  || (t.Trip.Status != (short)EN_Trip_Status.Completed
                                                      && t.Trip.FromDate <= now && t.Trip.ToDate > now)))
                                  };
                data.VehiclePerfObjs = await vehicleRows.OrderBy(x => x.VehicleId).ToListAsync();
                data.ActiveVehicles = data.VehiclePerfObjs.LongCount(x => x.Status == 1);

                // 2. Giữ tài xế chưa có chuyến; trả đủ quan hệ đơn vị/xe mặc định, không chọn đại diện cho FE.
                var drivers = _context.Accounts.AsNoTracking().Where(x => x.SupplierId == request.SupplierId
                    && x.AccountType == EN_Account_Type.CUS && x.IsDriver && (x.Status == 0 || x.Status == 1));
                var driverRows = from d in drivers
                                 join totals in driverTotals on d.Id equals totals.Id into grouped
                                 from totals in grouped.DefaultIfEmpty()
                                 select new MRes_Report_DriverPerfRow
                                 {
                                     DriverId = d.Id,
                                     FirstName = d.FirstName,
                                     LastName = d.LastName,
                                     Phone = d.Phone,
                                     Status = d.Status,
                                     TotalTrips = totals.TotalTrips ?? 0,
                                     CompletedTrips = totals.CompletedTrips ?? 0,
                                     PlannedKm = totals.PlannedKm ?? 0
                                 };
                data.DriverPerfObjs = await driverRows.OrderBy(x => x.DriverId).ToListAsync();
                data.ActiveDrivers = data.DriverPerfObjs.LongCount(x => x.Status == 1);
                if (data.DriverPerfObjs.Count > 0)
                {
                    var driverIds = drivers.Select(x => x.Id);
                    var driverUnits = await _context.AccountBusinessUnits.AsNoTracking()
                        .Where(x => driverIds.Contains(x.AccountId) && supplierUnitIds.Contains(x.BusinessUnitId)
                            && x.BusinessUnit.Status != -1)
                        .Select(x => new { x.AccountId, x.BusinessUnitId, x.BusinessUnit.Name })
                        .Distinct().OrderBy(x => x.BusinessUnitId).ToListAsync();
                    var defaultVehicles = await vehicles.Where(x => x.DriverId.HasValue && driverIds.Contains(x.DriverId.Value))
                        .OrderBy(x => x.Id).Select(x => new
                        {
                            DriverId = x.DriverId.Value,
                            Vehicle = new Res_CustomIdName { Id = x.Id, Code = x.Code, Name = x.LicensePlate }
                        }).ToListAsync();
                    if (driverUnits.Count > 0 || defaultVehicles.Count > 0)
                    {
                        var unitsByDriver = driverUnits.ToLookup(x => x.AccountId,
                            x => new Res_CustomIdName { Id = x.BusinessUnitId, Name = x.Name });
                        var vehiclesByDriver = defaultVehicles.ToLookup(x => x.DriverId, x => x.Vehicle);
                        foreach (var driver in data.DriverPerfObjs)
                        {
                            driver.BusinessUnitObjs = unitsByDriver[driver.DriverId].ToList();
                            driver.DefaultVehicleObjs = vehiclesByDriver[driver.DriverId].ToList();
                        }
                    }
                }

                // 3. Phiếu mượn mở không giới hạn ngày; bổ sung ngày mượn hoặc ngày trả nằm trong kỳ.
                data.BorrowingRowObjs = await _context.VehicleBorrowings.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.LenderId) && supplierUnitIds.Contains(x.BorrowerId)
                        && x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1
                        && (((x.Status == (short)EN_VehicleBorrowing_Status.PendingApproval
                                || x.Status == (short)EN_VehicleBorrowing_Status.Approved) && x.ReturnedAt == null)
                            || (x.BorrowedAt >= fromDate && (!untilDate.HasValue || x.BorrowedAt < untilDate.Value))
                            || (x.ReturnedAt >= fromDate && (!untilDate.HasValue || x.ReturnedAt < untilDate.Value))))
                    .OrderByDescending(x => x.BorrowedAt).ThenByDescending(x => x.Id)
                    .Select(x => new MRes_Report_BorrowingRow
                    {
                        Id = x.Id,
                        VehiclePlate = x.TransportVehicle.LicensePlate,
                        BorrowerName = x.Borrower.Name,
                        LenderName = x.Lender.Name,
                        BorrowedAt = x.BorrowedAt,
                        ExpectedAt = x.ExpectedAt,
                        ReturnedAt = x.ReturnedAt,
                        Status = x.Status,
                        IsOverdue = x.Status == (short)EN_VehicleBorrowing_Status.Approved
                            && x.ReturnedAt == null && x.ExpectedAt < now,
                        Reason = x.Reason
                    }).ToListAsync();
                data.ActiveBorrowingCount = data.BorrowingRowObjs.LongCount(x =>
                    x.Status == (short)EN_VehicleBorrowing_Status.Approved && x.ReturnedAt == null);

                // 4. Ngày lập hiển thị giữ CreatedAt; thẻ hoàn tất dùng UpdatedAt theo quyết định User.
                var handovers = await _context.VehicleHandovers.AsNoTracking()
                    .Where(x => supplierUnitIds.Contains(x.HandoverUnitId) && supplierUnitIds.Contains(x.ReceivedUnitId)
                        && x.TransportVehicle.BusinessUnit.SupplierId == request.SupplierId && x.Status != -1
                        && (x.Status == (short)EN_VehicleHandover_Status.Pending
                            || (x.CreatedAt >= fromDate && (!untilDate.HasValue || x.CreatedAt < untilDate.Value))
                            || (x.Status == (short)EN_VehicleHandover_Status.Completed
                                && x.UpdatedAt >= fromDate && (!untilDate.HasValue || x.UpdatedAt < untilDate.Value))))
                    .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                    .Select(x => new
                    {
                        x.UpdatedAt,
                        Row = new MRes_Report_HandoverRow
                        {
                            Id = x.Id,
                            VehiclePlate = x.TransportVehicle.LicensePlate,
                            HandoverUnitName = x.HandoverUnit.Name,
                            ReceivedUnitName = x.ReceivedUnit.Name,
                            HandoverDriverObj = x.HandoverDriver.SupplierId == request.SupplierId
                                ? new MRes_Report_Driver { Id = x.HandoverDriverId, FirstName = x.HandoverDriver.FirstName, LastName = x.HandoverDriver.LastName } : null,
                            ReceivedDriverObj = x.ReceivedDriver.SupplierId == request.SupplierId
                                ? new MRes_Report_Driver { Id = x.ReceivedDriverId, FirstName = x.ReceivedDriver.FirstName, LastName = x.ReceivedDriver.LastName } : null,
                            CreatedAt = x.CreatedAt,
                            Status = x.Status,
                            Reason = x.Reason
                        }
                    }).ToListAsync();
                data.HandoverRowObjs = handovers.Select(x => x.Row).ToList();
                data.CompletedHandoverInPeriodCount = handovers.LongCount(x =>
                    x.Row.Status == (short)EN_VehicleHandover_Status.Completed
                    && x.UpdatedAt >= fromDate && (!untilDate.HasValue || x.UpdatedAt < untilDate.Value));

                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }

        /// <summary>Tổng hợp việc đang tồn và chuyến/chi phí trong kỳ tại DB, không phân trang.</summary>
        public async Task<ResponseData<MRes_Report_Overview>> GetOverview(MReq_Report_Overview request)
        {
            var res = new ResponseData<MRes_Report_Overview>();
            try
            {
                if (request == null || !request.FromDate.HasValue || !request.ToDate.HasValue
                    || request.FromDate > request.ToDate)
                {
                    res.error.code = 400;
                    res.error.message = "Vui lòng chọn đủ khoảng ngày; ngày bắt đầu không được sau ngày kết thúc.";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                    return accessError;

                var data = new MRes_Report_Overview
                {
                    FromDate = request.FromDate.Value,
                    ToDate = request.ToDate.Value,
                    GroupByMonth = request.GroupByMonth
                };
                var businessUnitIds = string.IsNullOrWhiteSpace(request.BusinessUnitIds) ? null
                    : JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? [];
                if (businessUnitIds != null && businessUnitIds.Count == 0)
                {
                    res.data = data;
                    res.result = 1;
                    return res;
                }

                // 1. Đơn vị chọn lọc từng vai trò; không lấy chủ xe hiện tại thay đơn vị chi phí lịch sử.
                var supplierUnits = Scoped().AsNoTracking().Where(x => x.SupplierId == request.SupplierId);
                var selectedUnits = businessUnitIds == null ? supplierUnits
                    : supplierUnits.Where(x => businessUnitIds.Contains(x.Id));
                var supplierUnitIds = supplierUnits.Select(x => x.Id);
                var selectedUnitIds = selectedUnits.Select(x => x.Id);
                var expenses = _context.TransportVehicleTripExpenses.AsNoTracking()
                    .Where(x => x.Status != -1
                        && supplierUnitIds.Contains(x.TransportVehicleTrip.Trip.BusinessUnitId)
                        && (!x.TransportVehicleTrip.BusinessUnitId.HasValue
                            || supplierUnitIds.Contains(x.TransportVehicleTrip.BusinessUnitId.Value)));
                if (businessUnitIds != null)
                    expenses = expenses.Where(x => x.TransportVehicleTrip.BusinessUnitId.HasValue
                        && selectedUnitIds.Contains(x.TransportVehicleTrip.BusinessUnitId.Value));

                // 2. Việc chưa xử lý hiện tại: không giới hạn ngày để không bỏ sót việc tồn từ kỳ cũ.
                data.PendingObj.PendingRequestCount = await _context.TransportRequests.AsNoTracking()
                    .LongCountAsync(x => selectedUnitIds.Contains(x.BusinessUnitId)
                        && x.BusinessUnit.Status != -1
                        && x.Status == (short)EN_TransportRequest_Status.PendingDispatch);
                data.PendingObj.OpenIncidentCount = await _context.TransportIncidentReports.AsNoTracking()
                    .LongCountAsync(x => selectedUnitIds.Contains(x.TransportVehicleTrip.Trip.BusinessUnitId)
                        && x.TransportVehicleTrip.Trip.BusinessUnit.Status != -1
                        && x.TransportVehicleTrip.Trip.Status != -1
                        && x.Status == (short)EN_TransportIncidentReport_Status.Created);
                var pendingExpenses = await expenses
                    .Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval)
                    .GroupBy(x => 1)
                    .Select(g => new { Count = g.LongCount(), Amount = g.Sum(x => (long)x.TotalAmount) })
                    .FirstOrDefaultAsync();
                if (pendingExpenses != null)
                {
                    data.PendingObj.PendingExpenseCount = pendingExpenses.Count;
                    data.PendingObj.PendingExpenseAmount = pendingExpenses.Amount;
                }

                // 3. Mỗi Trip được đếm đúng một lần, không join các tập xe/Request/chứng từ.
                var fromDate = data.FromDate.ToDateTime(TimeOnly.MinValue);
                DateTime? untilDate = data.ToDate == DateOnly.MaxValue ? null
                    : data.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
                var trips = _context.Trips.AsNoTracking()
                    .Where(x => selectedUnitIds.Contains(x.BusinessUnitId) && x.Status != -1
                        && (x.BusinessUnit.Status != -1 || x.Status == (short)EN_Trip_Status.Completed
                            || x.Status == (short)EN_Trip_Status.Cancelled)
                        && x.FromDate >= fromDate);
                if (untilDate.HasValue)
                    trips = trips.Where(x => x.FromDate < untilDate.Value);
                var tripGroups = await trips
                    .GroupBy(x => new { x.FromDate.Year, x.FromDate.Month,
                        Day = request.GroupByMonth ? 1 : x.FromDate.Day, x.Status })
                    .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Day, g.Key.Status, Count = g.LongCount() })
                    .ToListAsync();
                if (tripGroups.Count > 0)
                {
                    data.TripObj = new MRes_Report_Trip
                    {
                        TotalCount = tripGroups.Sum(x => x.Count),
                        CreatedCount = tripGroups.Where(x => x.Status == (short)EN_Trip_Status.Created).Sum(x => x.Count),
                        InTransitCount = tripGroups.Where(x => x.Status == (short)EN_Trip_Status.InTransit).Sum(x => x.Count),
                        CompletedCount = tripGroups.Where(x => x.Status == (short)EN_Trip_Status.Completed).Sum(x => x.Count),
                        CancelledCount = tripGroups.Where(x => x.Status == (short)EN_Trip_Status.Cancelled).Sum(x => x.Count),
                        IncidentCount = tripGroups.Where(x => x.Status == (short)EN_Trip_Status.Incident).Sum(x => x.Count)
                    };
                    data.TripByDateObjs = tripGroups.GroupBy(x => new DateOnly(x.Year, x.Month, x.Day))
                        .OrderBy(g => g.Key)
                        .Select(g => new MRes_Report_TripByDate { Date = g.Key, TotalCount = g.Sum(x => x.Count) })
                        .ToList();
                }

                // 4. Tổng tiền lấy từ phiếu, ép BIGINT trước SUM; biểu đồ chỉ lấy phiếu đã duyệt.
                var periodExpenses = expenses.Where(x => x.ExpenseDate >= fromDate
                    && (x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval
                        || x.Status == (short)EN_TransportVehicleTripExpense_Status.Approved));
                if (untilDate.HasValue)
                    periodExpenses = periodExpenses.Where(x => x.ExpenseDate < untilDate.Value);
                var expenseGroups = await periodExpenses
                    .GroupBy(x => new { x.ExpenseDate.Year, x.ExpenseDate.Month,
                        Day = request.GroupByMonth ? 1 : x.ExpenseDate.Day, x.Status })
                    .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Day, g.Key.Status,
                        Amount = g.Sum(x => (long)x.TotalAmount) })
                    .ToListAsync();
                if (expenseGroups.Count > 0)
                {
                    data.ExpenseObj.ApprovedAmount = expenseGroups
                        .Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Approved).Sum(x => x.Amount);
                    data.ExpenseObj.PendingAmount = expenseGroups
                        .Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.PendingApproval).Sum(x => x.Amount);
                    data.ExpenseByDateObjs = expenseGroups
                        .Where(x => x.Status == (short)EN_TransportVehicleTripExpense_Status.Approved)
                        .GroupBy(x => new DateOnly(x.Year, x.Month, x.Day)).OrderBy(g => g.Key)
                        .Select(g => new MRes_Report_ExpenseByDate { Date = g.Key, ApprovedAmount = g.Sum(x => x.Amount) })
                        .ToList();
                }

                res.data = data;
                res.result = 1;
            }
            catch (Exception ex)
            {
                res.data = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }
            return res;
        }
    }
}
