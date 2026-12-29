using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_LogExportData
    {
        Task<ResponseData<MRes_LogExportData>> Create(MReq_LogExportData request);
        Task<ResponseData<int>> Delete(long id);
        Task<ResponseData<MRes_LogExportData>> GetById(long id);
        Task<ResponseData<List<MRes_LogExportData>>> GetListByPaging(MReq_LogExportDataPaging request);
        Task<ResponseData<List<MRes_LogExportData>>> GetListByTypeCreatedByFDateTDate(int? type, int? createdBy, DateTime? fDate, DateTime? tDate);
    }

    public class S_LogExportData : IS_LogExportData
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_LogExportData(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<LogExportDatum> Scoped() => _context.LogExportData.Where(x => _context.Accounts.Any(a => a.Id == x.CreatedBy && (a.SupplierId == _currentUser.SupplierId || a.Id == _currentUser.AccountId)));

        public async Task<ResponseData<MRes_LogExportData>> Create(MReq_LogExportData request)
        {
            var res = new ResponseData<MRes_LogExportData>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if ((request == null) || (request.Type < 0))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                var row = new LogExportDatum
                {
                    Type = request.Type,
                    Remark = request.Remark?.Trim(),
                    CreatedAt = DateTime.Now,
                    CreatedBy = _currentUser.AccountId
                };
                _context.LogExportData.Add(row);
                await _context.SaveChangesAsync();

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in Scoped().AsNoTracking().Where(x => x.Id == row.Id)
                                join account in accounts on log.CreatedBy equals account.Id
                                select new MRes_LogExportData
                                {
                                    Id = log.Id,
                                    Type = log.Type,
                                    Remark = log.Remark,
                                    CreatedAt = log.CreatedAt,
                                    CreatedBy = log.CreatedBy,
                                    CreatedObj = account
                                };

                var responseData = await queryJoin.FirstOrDefaultAsync();
                if (responseData == null)
                    return new(0, 400, "Không tìm thấy nhật ký");

                res.data = responseData;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<int>> Delete(long id)
        {
            var res = new ResponseData<int>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var row = await Scoped()
                    .FirstOrDefaultAsync(x => x.Id == id);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy nhật ký";
                    return res;
                }

                _context.LogExportData.Remove(row);
                res.data = await _context.SaveChangesAsync();
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<MRes_LogExportData>> GetById(long id)
        {
            var res = new ResponseData<MRes_LogExportData>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in Scoped().AsNoTracking().Where(x => x.Id == id)
                                join account in accounts on log.CreatedBy equals account.Id
                                select new MRes_LogExportData
                                {
                                    Id = log.Id,
                                    Type = log.Type,
                                    Remark = log.Remark,
                                    CreatedAt = log.CreatedAt,
                                    CreatedBy = log.CreatedBy,
                                    CreatedObj = account
                                };

                var row = await queryJoin.FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy nhật ký";
                    return res;
                }

                res.data = row;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_LogExportData>>> GetListByPaging(MReq_LogExportDataPaging request)
        {
            var res = new ResponseData<List<MRes_LogExportData>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                if (request.FDate > request.TDate)
                    return new(0, 400, "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc");

                var query = Scoped()
                    .AsNoTracking();
                if (request.Type.HasValue)
                {
                    query = query.Where(x => x.Type == request.Type);
                }

                if (request.CreatedBy > 0)
                {
                    query = query.Where(x => x.CreatedBy == request.CreatedBy);
                }

                if (request.FDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= request.FDate);
                }

                if (request.TDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt <= request.TDate);
                }
                var total = await query.CountAsync();
                var size = Math.Clamp(request.Record > 0 ? request.Record : 20, 1, 1000);
                var offset = checked((Math.Max(request.Page, 1) - 1) * size);

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in query
                                join account in accounts on log.CreatedBy equals account.Id
                                select new MRes_LogExportData
                                {
                                    Id = log.Id,
                                    Type = log.Type,
                                    Remark = log.Remark,
                                    CreatedAt = log.CreatedAt,
                                    CreatedBy = log.CreatedBy,
                                    CreatedObj = account
                                };

                var ordered = request.Desc ? queryJoin.OrderByDescending(x => x.Id) : queryJoin.OrderBy(x => x.Id);
                var data = await ordered.Skip(offset).Take(size).ToListAsync();

                res.data = data;
                res.data2nd = total;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

        public async Task<ResponseData<List<MRes_LogExportData>>> GetListByTypeCreatedByFDateTDate(int? type, int? createdBy, DateTime? fDate, DateTime? tDate)
        {
            var res = new ResponseData<List<MRes_LogExportData>>();
            try
            {
                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                if (fDate > tDate)
                    return new(0, 400, "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc");

                var query = Scoped()
                    .AsNoTracking();
                if (type.HasValue)
                {
                    query = query.Where(x => x.Type == type);
                }

                if (createdBy > 0)
                {
                    query = query.Where(x => x.CreatedBy == createdBy);
                }

                if (fDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt >= fDate);
                }

                if (tDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAt <= tDate);
                }

                var accounts = _context.Accounts.AsNoTracking()
                    .ProjectTo<MRes_Account>(_mapper.ConfigurationProvider, null, x => x.AddressId);

                var queryJoin = from log in query
                                join account in accounts on log.CreatedBy equals account.Id
                                select new MRes_LogExportData
                                {
                                    Id = log.Id,
                                    Type = log.Type,
                                    Remark = log.Remark,
                                    CreatedAt = log.CreatedAt,
                                    CreatedBy = log.CreatedBy,
                                    CreatedObj = account
                                };

                var data = await queryJoin.OrderByDescending(x => x.Id).Take(1000).ToListAsync();

                res.data = data;
                res.data2nd = null;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "Thành công";
            }
            catch (Exception ex)
            {
                res.data = default;
                res.data2nd = null;
                res.result = -1;
                res.error.code = 500;
                res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            }

            return res;
        }

    }
}
