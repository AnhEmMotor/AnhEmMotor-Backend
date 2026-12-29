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
    public interface IS_Address
    {
        Task<ResponseData<MRes_Address>> Create(MReq_Address request);
        Task<ResponseData<MRes_Address>> Update(MReq_Address request);
        Task<ResponseData<MRes_Address>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_Address>> GetById(int id);
        Task<ResponseData<List<MRes_Address>>> GetListBySequenceId(List<int?> sequenceId);
        Task<ResponseData<List<MRes_Address>>> GetListByStatus(short status);
    }

    public class S_Address : IS_Address
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_Address(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        private IQueryable<Address> Scoped() => _context.Addresses.Where(x => _context.Accounts.Any(a => a.AddressId == x.Id && a.SupplierId == _currentUser.SupplierId) || _context.Suppliers.Any(s => s.AddressId == x.Id && s.Id == _currentUser.SupplierId));

        public async Task<ResponseData<MRes_Address>> Create(MReq_Address request)
        {
            var res = new ResponseData<MRes_Address>();
            try
            {
                res = await Save(request, false);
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

        public async Task<ResponseData<MRes_Address>> Update(MReq_Address request)
        {
            var res = new ResponseData<MRes_Address>();
            try
            {
                res = await Save(request, true);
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

        public async Task<ResponseData<MRes_Address>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_Address>();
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
                    .FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy địa chỉ";
                    return res;
                }

                row.Status = status;
                await _context.SaveChangesAsync();
                res.data = _mapper.Map<MRes_Address>(row);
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

        public async Task<ResponseData<int>> Delete(int id)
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
                    res.error.message = "Không tìm thấy địa chỉ";
                    return res;
                }

                if ((await _context.Accounts.AsNoTracking()
                    .AnyAsync(x => x.AddressId == id)) || (await _context.Suppliers.AsNoTracking()
                    .AnyAsync(x => x.AddressId == id)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Địa chỉ đang được sử dụng";
                    return res;
                }

                _context.Addresses.Remove(row);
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

        public async Task<ResponseData<MRes_Address>> GetById(int id)
        {
            var res = new ResponseData<MRes_Address>();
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
                var row = await Scoped()
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_Address>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy địa chỉ";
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

        public async Task<ResponseData<List<MRes_Address>>> GetListBySequenceId(List<int?> sequenceId)
        {
            var res = new ResponseData<List<MRes_Address>>();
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
                if (((sequenceId == null) || (sequenceId.Count <= 0)) || (sequenceId.Count > 1000))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách ID không hợp lệ";
                    return res;
                }

                res.data = await Scoped()
                    .AsNoTracking()
                    .Where(x => sequenceId.Contains(x.Id) && x.Status != -1)
                    .OrderBy(x => x.Id)
                    .ProjectTo<MRes_Address>(_mapper.ConfigurationProvider)
                    .ToListAsync();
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

        public async Task<ResponseData<List<MRes_Address>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_Address>>();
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
                res.data = await Scoped()
                    .AsNoTracking()
                    .Where(x => x.Status == status && x.Status != -1)
                    .OrderBy(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_Address>(_mapper.ConfigurationProvider)
                    .ToListAsync();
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

        private async Task<ResponseData<MRes_Address>> Save(MReq_Address request, bool update)
        {
            var res = new ResponseData<MRes_Address>();
            try
            {
                if (request == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu không hợp lệ";
                    return res;
                }

                if ((request.Latitude.HasValue) && (!(request.Latitude is >= -90 and <= 90)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Vĩ độ không hợp lệ";
                    return res;
                }

                if ((request.Longitude.HasValue) && (!(request.Longitude is >= -180 and <= 180)))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Kinh độ không hợp lệ";
                    return res;
                }

                if ((update) && (request.Id <= 0))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "ID cập nhật không hợp lệ";
                    return res;
                }

                var accessError = await CheckAccess(_context, _currentUser, requireAdmin: true);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }
                using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                try
                {
                    Address row;
                    if (update)
                    {
                        row = await Scoped()
                            .FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
                        if (row == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy địa chỉ";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }
                    }
                    else
                    {
                        row = new()
                        {
                            Id = await _context.Addresses.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1
                        };
                        _context.Addresses.Add(row);
                    }

                    row.AddressText = request.AddressText?.Trim();
                    row.CountryId = request.CountryId;
                    row.ProvinceId = request.ProvinceId;
                    row.DistrictId = request.DistrictId;
                    row.WardId = request.WardId;
                    row.TownId = request.TownId;
                    row.Latitude = request.Latitude;
                    row.Longitude = request.Longitude;
                    row.Status = request.Status;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = _mapper.Map<MRes_Address>(row);
                    res.data2nd = null;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = "Thành công";
                }
                catch
                {
                    if (_context.Database.CurrentTransaction != null)
                    {
                        await transaction.RollbackAsync();
                    }

                    throw;
                }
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
