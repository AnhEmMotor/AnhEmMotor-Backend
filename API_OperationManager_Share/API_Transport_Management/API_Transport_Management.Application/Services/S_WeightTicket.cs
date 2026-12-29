using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_WeightTicket
    {
        Task<ResponseData<MRes_WeightTicket>> GetById(long id, int supplierId);

        Task<ResponseData<List<MRes_WeightTicket>>> GetListByFullParam(MReq_WeightTicket_FullParam request);
    }

    /// <summary>Đọc phiếu nguồn theo Supplier và phân công đã lưu; không vận hành cân hoặc tính công tài xế.</summary>
    public class S_WeightTicket : IS_WeightTicket
    {
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public S_WeightTicket(MainDbContext context, ICurrentUser currentUser, IMapper mapper)
        {
            _context = context;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        private IQueryable<WeightTicket> Scoped()
        {
            return _context.WeightTickets
                .AsNoTracking()
                .Where(x => x.TransportVehicleTrip.Trip.BusinessUnit.SupplierId == x.SupplierId
                    && (_currentUser.AccountType == EN_Account_Type.ADM
                        || x.SupplierId == _currentUser.SupplierId));
        }

        /// <summary>Đọc cả phiếu hủy/xóa nguồn theo ID để đối soát; chi tiết response chỉ lấy dòng chưa xóa.</summary>
        public async Task<ResponseData<MRes_WeightTicket>> GetById(long id, int supplierId)
        {
            var res = new ResponseData<MRes_WeightTicket>();

            try
            {
                var accessError = await CheckAccess(_context, _currentUser, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                res.data = await Scoped()
                    .Where(x => x.Id == id && x.SupplierId == supplierId)
                    .ProjectTo<MRes_WeightTicket>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();

                if (res.data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy phiếu cân trong Supplier.";
                    return res;
                }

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

        /// <summary>Lọc tại DB theo BU điều Trip, ngày cân và các ID; không cộng gộp loại phiếu hoặc phân trang.</summary>
        public async Task<ResponseData<List<MRes_WeightTicket>>> GetListByFullParam(MReq_WeightTicket_FullParam request)
        {
            var res = new ResponseData<List<MRes_WeightTicket>>();

            try
            {
                if (request == null
                    || (request.FromDate.HasValue
                        && request.ToDate.HasValue
                        && request.FromDate > request.ToDate))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Khoảng ngày lọc phiếu cân không hợp lệ.";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, request.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                var businessUnitIds = new List<int>();
                if (!string.IsNullOrWhiteSpace(request.BusinessUnitIds))
                {
                    businessUnitIds = JsonConvert.DeserializeObject<List<int>>(request.BusinessUnitIds) ?? new List<int>();
                }

                if (businessUnitIds.Count == 0)
                {
                    res.data = new List<MRes_WeightTicket>();
                    res.result = 1;
                    return res;
                }

                var query = Scoped()
                    .Where(x => x.SupplierId == request.SupplierId
                        && businessUnitIds.Contains(x.TransportVehicleTrip.Trip.BusinessUnitId)
                        && x.Status != -1);

                if (request.Id.HasValue && request.Id.Value > 0)
                {
                    query = query.Where(x => x.Id == request.Id.Value);
                }

                if (request.TripId.HasValue && request.TripId.Value > 0)
                {
                    query = query.Where(x => x.TransportVehicleTrip.TripId == request.TripId.Value);
                }

                if (request.TransportVehicleTripId.HasValue && request.TransportVehicleTripId.Value > 0)
                {
                    query = query.Where(x => x.TransportVehicleTripId == request.TransportVehicleTripId.Value);
                }

                if (request.TransportVehicleId.HasValue && request.TransportVehicleId.Value > 0)
                {
                    query = query.Where(x => x.TransportVehicleTrip.TransportVehicleId == request.TransportVehicleId.Value);
                }

                if (request.FromDate.HasValue)
                {
                    var fromDate = request.FromDate.Value.ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.WeighingDate >= fromDate);
                }

                if (request.ToDate.HasValue && request.ToDate != DateOnly.MaxValue)
                {
                    var toDateExclusive = request.ToDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                    query = query.Where(x => x.WeighingDate < toDateExclusive);
                }

                if (request.TicketType.HasValue)
                {
                    query = query.Where(x => x.TicketType == request.TicketType.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.SequenceStatus))
                {
                    var sequenceStatus = request.SequenceStatus.Trim();
                    if (!sequenceStatus.StartsWith('['))
                    {
                        sequenceStatus = $"[{sequenceStatus}]";
                    }

                    var statuses = JsonConvert.DeserializeObject<List<short>>(sequenceStatus) ?? new List<short>();
                    query = query.Where(x => statuses.Contains(x.Status));
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var searchWords = request.SearchText
                        .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                        .Distinct();

                    foreach (var word in searchWords)
                    {
                        query = query.Where(x => x.TicketCode.Contains(word)
                            || x.Note.Contains(word)
                            || x.TransportVehicleTrip.Trip.Code.Contains(word)
                            || x.TransportVehicleTrip.TransportVehicle.LicensePlate.Contains(word)
                            || x.TransportVehicleTrip.Driver.FirstName.Contains(word)
                            || x.TransportVehicleTrip.Driver.LastName.Contains(word));
                    }
                }

                res.data = await query
                    .OrderByDescending(x => x.WeighingDate)
                    .ThenByDescending(x => x.Id)
                    .ProjectTo<MRes_WeightTicket>(_mapper.ConfigurationProvider)
                    .ToListAsync();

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
