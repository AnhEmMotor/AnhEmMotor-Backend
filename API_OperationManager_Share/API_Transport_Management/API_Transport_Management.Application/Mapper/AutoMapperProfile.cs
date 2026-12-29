using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums.BusinessEnum;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper;

namespace API_Transport_Management.Application.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<WeightTicketDetail, MRes_WeightTicketDetail>()
                .ForMember(x => x.TypeLatexObj, opt => opt.MapFrom(x => x.TypeLatex == null
                    ? null
                    : new Res_CustomIdName
                    {
                        Id = x.TypeLatex.Id,
                        Name = x.TypeLatex.Name
                    }))
                .ReverseMap();

            CreateMap<WeightTicket, MRes_WeightTicket>()
                .ForMember(x => x.ExternalUpdatedAt, opt => opt.MapFrom(x => x.ExternalUpdatedAt.HasValue
                    ? DateTime.SpecifyKind(x.ExternalUpdatedAt.Value, DateTimeKind.Utc)
                    : (DateTime?)null))
                .ForMember(x => x.TripObj, opt => opt.MapFrom(x => new MRes_TransportVehicle_Trip
                {
                    Id = x.TransportVehicleTrip.Trip.Id,
                    Code = x.TransportVehicleTrip.Trip.Code,
                    FromDate = x.TransportVehicleTrip.Trip.FromDate,
                    ToDate = x.TransportVehicleTrip.Trip.ToDate,
                    Status = x.TransportVehicleTrip.Trip.Status
                }))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicleTrip.Trip.BusinessUnitId,
                    Name = x.TransportVehicleTrip.Trip.BusinessUnit.Name
                }))
                .ForMember(x => x.TransportVehicleObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicleTrip.TransportVehicleId,
                    Code = x.TransportVehicleTrip.TransportVehicle.Code,
                    Name = x.TransportVehicleTrip.TransportVehicle.LicensePlate
                }))
                .ForMember(x => x.DriverObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicleTrip.DriverId,
                    Name = x.TransportVehicleTrip.Driver.LastName + " " + x.TransportVehicleTrip.Driver.FirstName
                }))
                .ForMember(x => x.DetailObjs, opt => opt.MapFrom(x => x.WeightTicketDetails
                    .Where(d => d.Status != -1)
                    .OrderBy(d => d.WeightPhase)
                    .ThenBy(d => d.Id)))
                .ReverseMap();

            CreateMap<Supplier, MRes_Supplier_SyncConfig>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.Id))
                .ForMember(x => x.HasPassword, opt => opt.MapFrom(x => x.SyncPassword != null && x.SyncPassword != ""))
                .ReverseMap();
            CreateMap<IntegrationOutbox, MRes_IntegrationOutbox>().ReverseMap();
            CreateMap<IntegrationOutbox, MRes_IntegrationOutbox_Detail>().ReverseMap();
            CreateMap<BusinessUnit, MRes_Integration_BusinessUnit>().ReverseMap();
            CreateMap<TransportVehicle, MRes_Integration_Vehicle>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.BusinessUnit))
                .ForMember(x => x.DriverObj, opt => opt.MapFrom(x => x.Driver == null ? null : new MRes_Integration_Driver
                {
                    Id = x.Driver.Id, Name = x.Driver.FirstName + " " + x.Driver.LastName,
                    ExternalId = x.Driver.ExternalId, ExternalType = x.Driver.ExternalType
                })).ReverseMap();
            CreateMap<Trip, MRes_Integration_Trip>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.BusinessUnit))
                .ForMember(x => x.RequestObjs, opt => opt.MapFrom(x => x.TransportRequestTrips
                    .Where(r => r.Status == (short)EN_TransportRequestTrip_Status.Active
                        && r.TransportRequest.Status != -1
                        && r.TransportRequest.BusinessUnit.SupplierId == x.BusinessUnit.SupplierId)
                    .OrderBy(r => r.Id)
                    .Select(r => new MRes_Integration_TripRequest
                    {
                        TransportRequestId = r.TransportRequestId,
                        BusinessUnitId = r.TransportRequest.BusinessUnitId,
                        WeightWater = r.TransportRequest.WeightWater,
                        WeightImpurity = r.TransportRequest.WeightImpurity
                    }).ToList()))
                .ForMember(x => x.VehicleObjs, opt => opt.MapFrom(x => x.TransportVehicleTrips.Where(v => v.Status == 1).OrderBy(v => v.Id)))
                .ForMember(x => x.LocationObjs, opt => opt.MapFrom(x => x.TransportTripLocations.OrderBy(l => l.Sort).ThenBy(l => l.Id)))
                .ReverseMap();
            CreateMap<TransportVehicleTrip, MRes_Integration_TripVehicle>()
                .ForMember(x => x.TransportVehicleExternalId, opt => opt.MapFrom(x => x.TransportVehicle.ExternalId))
                .ForMember(x => x.TransportVehicleExternalType, opt => opt.MapFrom(x => x.TransportVehicle.ExternalType))
                .ForMember(x => x.Code, opt => opt.MapFrom(x => x.TransportVehicle.Code))
                .ForMember(x => x.LicensePlate, opt => opt.MapFrom(x => x.TransportVehicle.LicensePlate))
                .ForMember(x => x.DriverObj, opt => opt.MapFrom(x => new MRes_Integration_Driver
                {
                    Id = x.Driver.Id, Name = x.Driver.FirstName + " " + x.Driver.LastName,
                    ExternalId = x.Driver.ExternalId, ExternalType = x.Driver.ExternalType
                })).ReverseMap();
            CreateMap<TransportTripLocation, MRes_Integration_TripLocation>()
                .ForMember(x => x.Name, opt => opt.MapFrom(x => x.TransportLocation.Name))
                .ForMember(x => x.Latitude, opt => opt.MapFrom(x => x.TransportLocation.Latitude))
                .ForMember(x => x.Longitude, opt => opt.MapFrom(x => x.TransportLocation.Longitude))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.TransportLocation.BusinessUnit))
                .ReverseMap();
            CreateMap<MReq_Supplier, Supplier>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.CreatedAt, opt => opt.Ignore())
                .ForMember(x => x.CreatedBy, opt => opt.Ignore())
                .ForMember(x => x.UpdatedAt, opt => opt.Ignore())
                .ForMember(x => x.UpdatedBy, opt => opt.Ignore())
                .ForMember(x => x.BusinessUnits, opt => opt.Ignore())
                .ForMember(x => x.SupplierConfigs, opt => opt.Ignore())
                .ForMember(x => x.TransportStandardRoutes, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<Supplier, MRes_Supplier>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt)).ReverseMap();
            CreateMap<Supplier, MRes_Supplier_Min>().ForMember(x => x.addressObj, opt => opt.Ignore()).ReverseMap();

            CreateMap<MReq_BusinessUnit, BusinessUnit>()
                .ForMember(x => x.SupplierId, opt => opt.Ignore())
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.NameSlug, opt => opt.Ignore())
                .ForMember(x => x.CreatedAt, opt => opt.Ignore())
                .ForMember(x => x.CreatedBy, opt => opt.Ignore())
                .ForMember(x => x.UpdatedAt, opt => opt.Ignore())
                .ForMember(x => x.UpdatedBy, opt => opt.Ignore())
                .ForMember(x => x.Supplier, opt => opt.Ignore())
                .ForMember(x => x.AccountBusinessUnits, opt => opt.Ignore())
                .ForMember(x => x.TransportLocations, opt => opt.Ignore())
                .ForMember(x => x.TransportRequests, opt => opt.Ignore())
                .ForMember(x => x.TransportVehicles, opt => opt.Ignore())
                .ForMember(x => x.Trips, opt => opt.Ignore())
                .ForMember(x => x.VehicleBorrowingBorrowers, opt => opt.Ignore())
                .ForMember(x => x.VehicleBorrowingLenders, opt => opt.Ignore())
                .ForMember(x => x.VehicleHandoverHandoverUnits, opt => opt.Ignore())
                .ForMember(x => x.VehicleHandoverReceivedUnits, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<BusinessUnit, MRes_BusinessUnit>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt))
                .ForMember(x => x.SupplierObj, opt => opt.MapFrom(x => x.Supplier))
                .ReverseMap();

            CreateMap<TransportLocation, MRes_TransportLocation>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.BusinessUnit))
                .ReverseMap()
                .ForPath(x => x.BusinessUnit.SupplierId, opt => opt.Ignore())
                .ForMember(x => x.BusinessUnit, opt => opt.Ignore())
                .ForMember(x => x.TransportRouteLocations, opt => opt.Ignore())
                .ForMember(x => x.TransportTripLocations, opt => opt.Ignore())
                .ForMember(x => x.TransportRequests, opt => opt.Ignore());
            CreateMap<VehicleBorrowing, MRes_VehicleBorrowing>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.Lender.SupplierId))
                .ForMember(x => x.TransportVehicleObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicle.Id,
                    Code = x.TransportVehicle.Code,
                    Name = x.TransportVehicle.LicensePlate
                }))
                .ForMember(x => x.BorrowerObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.Borrower.Id,
                    Name = x.Borrower.Name
                }))
                .ForMember(x => x.LenderObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.Lender.Id,
                    Name = x.Lender.Name
                }))
                .ReverseMap()
                .ForMember(x => x.TransportVehicle, opt => opt.Ignore())
                .ForMember(x => x.Borrower, opt => opt.Ignore())
                .ForMember(x => x.Lender, opt => opt.Ignore());
            CreateMap<VehicleHandover, MRes_VehicleHandover>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.HandoverUnit.SupplierId))
                .ForMember(x => x.TransportVehicleObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicle.Id,
                    Code = x.TransportVehicle.Code,
                    Name = x.TransportVehicle.LicensePlate
                }))
                .ForMember(x => x.HandoverUnitObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.HandoverUnit.Id,
                    Name = x.HandoverUnit.Name
                }))
                .ForMember(x => x.ReceivedUnitObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.ReceivedUnit.Id,
                    Name = x.ReceivedUnit.Name
                }))
                .ForMember(x => x.HandoverDriverObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.HandoverDriver.Id,
                    Name = x.HandoverDriver.LastName + " " + x.HandoverDriver.FirstName
                }))
                .ForMember(x => x.ReceivedDriverObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.ReceivedDriver.Id,
                    Name = x.ReceivedDriver.LastName + " " + x.ReceivedDriver.FirstName
                }))
                .ReverseMap()
                .ForMember(x => x.TransportVehicle, opt => opt.Ignore())
                .ForMember(x => x.HandoverUnit, opt => opt.Ignore())
                .ForMember(x => x.ReceivedUnit, opt => opt.Ignore())
                .ForMember(x => x.HandoverDriver, opt => opt.Ignore())
                .ForMember(x => x.ReceivedDriver, opt => opt.Ignore());
            CreateMap<TripExpenseDocument, MRes_TripExpenseDocument>().ReverseMap()
                .ForMember(x => x.TransportVehicleTripExpense, opt => opt.Ignore());
            CreateMap<TransportVehicleTripExpense, MRes_TransportVehicleTripExpense>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.TransportVehicleTrip.BusinessUnitId.HasValue ? new Res_CustomIdName
                {
                    Id = x.TransportVehicleTrip.BusinessUnitId.Value,
                    Name = x.TransportVehicleTrip.BusinessUnit.Name
                } : null))
                .ForMember(x => x.TripObj, opt => opt.MapFrom(x => new MRes_TransportVehicle_Trip
                {
                    Id = x.TransportVehicleTrip.Trip.Id,
                    Code = x.TransportVehicleTrip.Trip.Code,
                    FromDate = x.TransportVehicleTrip.Trip.FromDate,
                    ToDate = x.TransportVehicleTrip.Trip.ToDate,
                    Status = x.TransportVehicleTrip.Trip.Status
                }))
                .ForMember(x => x.TransportVehicleTripObj, opt => opt.MapFrom(x => x.TransportVehicleTrip))
                .ForMember(x => x.TransportVehicleObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicleTrip.TransportVehicle.Id,
                    Code = x.TransportVehicleTrip.TransportVehicle.Code,
                    Name = x.TransportVehicleTrip.TransportVehicle.LicensePlate
                }))
                .ForMember(x => x.DriverObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicleTrip.Driver.Id,
                    Name = x.TransportVehicleTrip.Driver.LastName + " " + x.TransportVehicleTrip.Driver.FirstName
                }))
                .ForMember(x => x.TripExpenseDocumentObjs, opt => opt.MapFrom(x => x.TripExpenseDocuments.OrderBy(d => d.Id)))
                .ReverseMap()
                .ForMember(x => x.TransportVehicleTrip, opt => opt.Ignore());
            CreateMap<TransportIncidentReport, MRes_TransportIncidentReport>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitId, opt => opt.MapFrom(x => x.TransportVehicleTrip.Trip.BusinessUnitId))
                .ForMember(x => x.TripId, opt => opt.MapFrom(x => x.TransportVehicleTrip.TripId))
                .ForMember(x => x.TripStatus, opt => opt.MapFrom(x => x.TransportVehicleTrip.Trip.Status))
                .ForMember(x => x.TransportVehicleId, opt => opt.MapFrom(x => x.TransportVehicleTrip.TransportVehicleId))
                .ForMember(x => x.DriverId, opt => opt.MapFrom(x => x.TransportVehicleTrip.DriverId))
                .ReverseMap()
                .ForMember(x => x.TransportVehicleTrip, opt => opt.Ignore());
            CreateMap<Trip, MRes_Trip>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.BusinessUnit.Id,
                    Name = x.BusinessUnit.Name
                }))
                .ForMember(x => x.TransportRequestTripObjs, opt => opt.MapFrom(x => x.TransportRequestTrips
                    .Where(r => r.Status == 1 && r.TransportRequest.BusinessUnit.SupplierId == r.Trip.BusinessUnit.SupplierId)
                    .OrderBy(r => r.Id)))
                .ForMember(x => x.TransportVehicleTripObjs, opt => opt.MapFrom(x => x.TransportVehicleTrips
                    .Where(v => v.Status == 1).OrderBy(v => v.Id)))
                .ForMember(x => x.TransportTripLocationObjs, opt => opt.MapFrom(x => x.TransportTripLocations.OrderBy(l => l.Sort)))
                .ReverseMap()
                .ForPath(x => x.BusinessUnit.SupplierId, opt => opt.Ignore())
                .ForMember(x => x.BusinessUnit, opt => opt.Ignore())
                .ForMember(x => x.TransportRequestTrips, opt => opt.Ignore())
                .ForMember(x => x.TransportVehicleTrips, opt => opt.Ignore())
                .ForMember(x => x.TransportTripLocations, opt => opt.Ignore());
            CreateMap<TransportRequestTrip, MRes_Trip_Request>()
                .ForMember(x => x.TransportRequestObj, opt => opt.MapFrom(x => x.TransportRequest))
                .ReverseMap()
                .ForMember(x => x.Trip, opt => opt.Ignore())
                .ForMember(x => x.TransportRequest, opt => opt.Ignore());
            CreateMap<TransportVehicleTrip, MRes_Trip_Vehicle>()
                .ForMember(x => x.WeightTicketObjs, opt => opt.Ignore())
                .ForMember(x => x.HasOpenIncident, opt => opt.MapFrom(x => x.TransportIncidentReports
                    .Any(i => i.Status == (short)EN_TransportIncidentReport_Status.Created)))
                .ForMember(x => x.Code, opt => opt.MapFrom(x => x.TransportVehicle.Code))
                .ForMember(x => x.LicensePlate, opt => opt.MapFrom(x => x.TransportVehicle.LicensePlate))
                .ForMember(x => x.DriverObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.Driver.Id,
                    Name = x.Driver.LastName + " " + x.Driver.FirstName
                }))
                .ReverseMap()
                .ForPath(x => x.TransportVehicle.Code, opt => opt.Ignore())
                .ForPath(x => x.TransportVehicle.LicensePlate, opt => opt.Ignore())
                .ForMember(x => x.WeightTickets, opt => opt.Ignore())
                .ForMember(x => x.TransportVehicle, opt => opt.Ignore())
                .ForMember(x => x.Driver, opt => opt.Ignore())
                .ForMember(x => x.Trip, opt => opt.Ignore());
            CreateMap<TransportTripLocation, MRes_Trip_Location>()
                .ForMember(x => x.Name, opt => opt.MapFrom(x => x.TransportLocation.Name))
                .ForMember(x => x.Type, opt => opt.MapFrom(x => x.TransportLocation.Type))
                .ForMember(x => x.Latitude, opt => opt.MapFrom(x => x.TransportLocation.Latitude))
                .ForMember(x => x.Longitude, opt => opt.MapFrom(x => x.TransportLocation.Longitude))
                .ReverseMap()
                .ForPath(x => x.TransportLocation.Name, opt => opt.Ignore())
                .ForPath(x => x.TransportLocation.Type, opt => opt.Ignore())
                .ForPath(x => x.TransportLocation.Latitude, opt => opt.Ignore())
                .ForPath(x => x.TransportLocation.Longitude, opt => opt.Ignore())
                .ForMember(x => x.TransportLocation, opt => opt.Ignore())
                .ForMember(x => x.Trip, opt => opt.Ignore())
                .ForMember(x => x.TransportVehicleTripLocations, opt => opt.Ignore());
            CreateMap<TransportVehicle, MRes_TransportVehicle>()
                .ForMember(x => x.InspectionRemainingDays, opt => opt.Ignore())
                .ForMember(x => x.InspectionIsDue, opt => opt.Ignore())
                .ForMember(x => x.InspectionIsNearDue, opt => opt.Ignore())
                .ForMember(x => x.VehicleBorrowingId, opt => opt.Ignore())
                .ForMember(x => x.BorrowedAt, opt => opt.Ignore())
                .ForMember(x => x.ExpectedAt, opt => opt.Ignore())
                .ForMember(x => x.IsAvailable, opt => opt.Ignore())
                .ForMember(x => x.TripObjs, opt => opt.Ignore())
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.BusinessUnit))
                .ForMember(x => x.DriverObj, opt => opt.MapFrom(x => x.Driver == null
                    || x.Driver.SupplierId != x.BusinessUnit.SupplierId ? null : new Res_CustomIdName
                {
                    Id = x.Driver.Id,
                    Code = x.Driver.UserName,
                    Name = x.Driver.LastName + " " + x.Driver.FirstName
                }))
                .ReverseMap()
                .ForPath(x => x.BusinessUnit.SupplierId, opt => opt.Ignore())
                .ForMember(x => x.BusinessUnit, opt => opt.Ignore())
                .ForMember(x => x.Driver, opt => opt.Ignore())
                .ForMember(x => x.TransportVehicleTrips, opt => opt.Ignore())
                .ForMember(x => x.VehicleBorrowings, opt => opt.Ignore())
                .ForMember(x => x.VehicleHandovers, opt => opt.Ignore());
            CreateMap<MaintenanceCategory, MRes_MaintenanceCategory>().ReverseMap()
                .ForMember(x => x.Supplier, opt => opt.Ignore())
                .ForMember(x => x.VehicleMaintenances, opt => opt.Ignore());
            CreateMap<VehicleMaintenance, MRes_VehicleMaintenance>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.TransportVehicle.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitId, opt => opt.MapFrom(x => x.TransportVehicle.BusinessUnitId))
                .ForMember(x => x.TransportVehicleObj, opt => opt.MapFrom(x => new Res_CustomIdName
                {
                    Id = x.TransportVehicle.Id,
                    Code = x.TransportVehicle.Code,
                    Name = x.TransportVehicle.LicensePlate
                }))
                .ForMember(x => x.MaintenanceCategoryObj, opt => opt.MapFrom(x => x.MaintenanceCategory))
                .ForMember(x => x.Odometer, opt => opt.MapFrom(x => x.TransportVehicle.Odometer))
                .ForMember(x => x.NextDueOdo, opt => opt.MapFrom(x => (long)x.LastMaintenanceOdo + x.IntervalKm))
                .ForMember(x => x.RemainingKm, opt => opt.MapFrom(x => x.TransportVehicle.Odometer.HasValue
                    ? (long?)((long)x.LastMaintenanceOdo + x.IntervalKm - x.TransportVehicle.Odometer.Value) : null))
                .ForMember(x => x.IsDue, opt => opt.MapFrom(x => x.TransportVehicle.Odometer.HasValue
                    ? (bool?)((long)x.TransportVehicle.Odometer.Value >= (long)x.LastMaintenanceOdo + x.IntervalKm) : null))
                .ForMember(x => x.IsNearDue, opt => opt.MapFrom(x => x.TransportVehicle.Odometer.HasValue
                    ? (bool?)((long)x.TransportVehicle.Odometer.Value < (long)x.LastMaintenanceOdo + x.IntervalKm
                        && (long)x.LastMaintenanceOdo + x.IntervalKm - x.TransportVehicle.Odometer.Value <= x.RemindBeforeKm) : null))
                .ReverseMap()
                .ForMember(x => x.TransportVehicle, opt => opt.Ignore())
                .ForMember(x => x.MaintenanceCategory, opt => opt.Ignore());
            CreateMap<TypeLatex, MRes_TypeLatex>().ReverseMap()
                .ForMember(x => x.Supplier, opt => opt.Ignore())
                .ForMember(x => x.WeightTicketDetails, opt => opt.Ignore());
            CreateMap<TransportRequest, MRes_TransportRequest>()
                .ForMember(x => x.SupplierId, opt => opt.MapFrom(x => x.BusinessUnit.SupplierId))
                .ForMember(x => x.BusinessUnitObj, opt => opt.MapFrom(x => x.BusinessUnit))
                .ForMember(x => x.TransportLocationObjs, opt => opt.MapFrom(x => x.TransportLocations
                    .Where(l => l.Status != -1
                        && l.BusinessUnit.SupplierId == x.BusinessUnit.SupplierId
                        && (l.BusinessUnit.Status != -1 || x.Status == (short)EN_TransportRequest_Status.Completed
                            || x.Status == (short)EN_TransportRequest_Status.Cancelled)).OrderBy(l => l.Id)))
                .ReverseMap()
                .ForPath(x => x.BusinessUnit.SupplierId, opt => opt.Ignore())
                .ForMember(x => x.BusinessUnit, opt => opt.Ignore())
                .ForMember(x => x.TransportLocations, opt => opt.Ignore())
                .ForMember(x => x.TransportRequestTrips, opt => opt.Ignore());
            CreateMap<TransportStandardRoute, MRes_TransportStandardRoute>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt))
                .ForMember(x => x.TransportRouteLocationObjs, opt => opt.MapFrom(x => x.TransportRouteLocations.OrderBy(p => p.Sort)))
                .ReverseMap()
                .ForMember(x => x.Supplier, opt => opt.Ignore())
                .ForMember(x => x.TransportRouteLocations, opt => opt.Ignore());
            CreateMap<TransportRouteLocation, MRes_TransportRouteLocation>()
                .ForMember(x => x.TransportLocationObj, opt => opt.MapFrom(x => x.TransportLocation))
                .ReverseMap()
                .ForMember(x => x.TransportStandardRoute, opt => opt.Ignore())
                .ForMember(x => x.TransportLocation, opt => opt.Ignore());

            CreateMap<AccessFail, MRes_AccessFail>()
                .ForMember(x => x.TimeActive, opt => opt.MapFrom(x => (int)x.TimeActive))
                .ForMember(x => x.SystemType, opt => opt.MapFrom(x => (int)x.SystemType))
                .ReverseMap();

            CreateMap<AccessLog, MRes_AccessLog>()
                .ReverseMap();

            CreateMap<Address, MRes_Address>()
                .ForMember(x => x.Status, opt => opt.MapFrom(x => (int?)x.Status))
                .ForMember(x => x.countryObj, opt => opt.Ignore())
                .ForMember(x => x.provinceObj, opt => opt.Ignore())
                .ForMember(x => x.districtObj, opt => opt.Ignore())
                .ForMember(x => x.wardObj, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<Connection, MRes_Connection>()
                .ReverseMap();

            CreateMap<Data.Entities.Action, MRes_Action>()
                .ReverseMap();

            CreateMap<Controller, MRes_Controller>()
                .ForMember(x => x.actionObjs, opt => opt.MapFrom(x => x.Actions.Where(a => a.Status != -1).OrderBy(a => a.Sort).ThenBy(a => a.Id)))
                .ReverseMap();

            CreateMap<Function, MRes_Function>()
                .ForMember(x => x.controllerObjs, opt => opt.MapFrom(x => x.Controllers.Where(c => c.Status != -1).OrderBy(c => c.Sort).ThenBy(c => c.Id)))
                .ReverseMap();

            CreateMap<GroupPermit, MRes_GroupPermit>()
                .ForMember(x => x.CreatedAt, opt => opt.ExplicitExpansion())
                .ForMember(x => x.CreatedBy, opt => opt.ExplicitExpansion())
                .ForMember(x => x.UpdatedAt, opt => opt.ExplicitExpansion())
                .ForMember(x => x.UpdatedBy, opt => opt.ExplicitExpansion())
                .ForMember(x => x.CreatedBy, opt => opt.MapFrom(x => x.CreatedBy ?? 0))
                .ReverseMap()
                .ForMember(x => x.SupplierId, opt => opt.Ignore());

            CreateMap<LinkedApp, MRes_LinkedApp>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt))
                .ForMember(x => x.Token, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<LinkedAppConnect, MRes_LinkedAppConnect>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt))
                .ForMember(x => x.LinkedAppObj, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<LogExportDatum, MRes_LogExportData>()
                .ForMember(x => x.Type, opt => opt.MapFrom(x => (int)x.Type))
                .ForMember(x => x.CreatedObj, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<LogSessionAccount, MRes_LogSessionAccount>()
                .ForMember(x => x.AccountObj, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<ManagedAccount, MRes_ManagedAccount>()
                .ForMember(x => x.Status, opt => opt.MapFrom(x => (int)x.Status))
                .ForMember(x => x.ManagerAccountObj, opt => opt.Ignore())
                .ForMember(x => x.AccountObj, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<Notification, MRes_Notification>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt))
                .ReverseMap();

            CreateMap<SupplierConfig, MRes_SupplierConfig>()
                .ForMember(x => x.CreatedAt, opt => opt.MapFrom(x => (DateTime?)x.CreatedAt))
                .ForMember(x => x.MailPassword, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<VertifyPhone, MRes_VertifyPhone>()
                .ForMember(x => x.ActiveCode, opt => opt.Ignore())
                .ForMember(x => x.PhoneNumber, opt => opt.Ignore())
                .ForMember(x => x.Status, opt => opt.MapFrom(x => x.Status ?? 0))
                .ForMember(x => x.CreatedBy, opt =>
                {
                    opt.MapFrom(x => x.CreatedBy ?? 0);
                    opt.PreCondition((source, context) => !context.TryGetItems(out var items) || !items.ContainsKey("SecuritySummary"));
                })
                .ForMember(x => x.UpdatedBy, opt => opt.PreCondition((source, context) => !context.TryGetItems(out var items) || !items.ContainsKey("SecuritySummary")))
                .ReverseMap();

            CreateMap<Image, MRes_Image>()
                .ForMember(x => x.UpdatedAt, opt => opt.Ignore())
                .ForMember(x => x.UpdatedBy, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<Image, MRes_AccountImage>().ReverseMap();
            CreateMap<AccountDetail, MRes_AccountDetail>()
                .ForMember(x => x.imageObj, opt => opt.MapFrom(x => x.Image))
                .ReverseMap();
            CreateMap<Account, MRes_Account>()
                .ForMember(x => x.ExternalId, opt =>
                {
                    opt.ExplicitExpansion();
                    opt.PreCondition((source, context) => !context.TryGetItems(out var items) || !items.ContainsKey("SecuritySummary"));
                })
                .ForMember(x => x.AddressId, opt =>
                {
                    opt.ExplicitExpansion();
                    opt.PreCondition((source, context) => !context.TryGetItems(out var items) || !items.ContainsKey("SecuritySummary"));
                })
                .ForMember(x => x.Avatar, opt =>
                {
                    opt.MapFrom(x => x.AccountDetail == null || x.AccountDetail.Image == null ? null : x.AccountDetail.Image.SmallUrl);
                    opt.ExplicitExpansion();
                    opt.PreCondition((source, context) => !context.TryGetItems(out var items) || !items.ContainsKey("SecuritySummary"));
                })
                .ForMember(x => x.AccountDetailObj, opt =>
                {
                    opt.MapFrom(x => x.AccountDetail);
                    opt.ExplicitExpansion();
                    opt.PreCondition((source, context) => !context.TryGetItems(out var items) || !items.ContainsKey("SecuritySummary"));
                })
                .ForMember(x => x.Supplier, opt => opt.Ignore())
                .ForMember(x => x.supplierObj, opt => opt.Ignore())
                .ForMember(x => x.GroupPermitObjs, opt => opt.Ignore())
                .ForMember(x => x.AccountBusinessUnitObjs, opt => opt.Ignore())
                .ForMember(x => x.AccessToken, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<MRes_Account, MRes_Account_FullParamAndResponse>()
                .ForMember(x => x.IsAvailable, opt => opt.Ignore())
                .ForMember(x => x.TripObjs, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<MRes_Account, MRes_AccountWithPermission>()
                .ForMember(x => x.businessUnitIds, opt => opt.Ignore())
                .ForMember(x => x.permissionCodes, opt => opt.Ignore())
                .ForMember(x => x.groupPermitCodes, opt => opt.Ignore())
                .ForMember(x => x.sessionObjs, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<MRes_AccountWithPermission, MRes_AccountWithPermissionBySession>()
                .ForMember(x => x.sessionObj, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<BusinessUnit, Res_CustomIdName>()
                .ForMember(x => x.Code, opt => { opt.MapFrom(x => x.NameSlug); opt.ExplicitExpansion(); })
                .ReverseMap();

        }
    }
}
