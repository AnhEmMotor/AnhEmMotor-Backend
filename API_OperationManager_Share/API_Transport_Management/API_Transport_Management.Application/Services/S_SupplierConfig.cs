using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using static API_Transport_Management.Application.Services.SharedSystemSupport;

namespace API_Transport_Management.Application.Services
{
    public interface IS_SupplierConfig
    {
        Task<ResponseData<MRes_SupplierConfig>> Create(MReq_SupplierConfig request);
        Task<ResponseData<MRes_SupplierConfig>> Update(MReq_SupplierConfig request);
        Task<ResponseData<MRes_SupplierConfig>> CreateOrUpdate(MReq_SupplierConfig request);
        Task<ResponseData<MRes_SupplierConfig>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_SupplierConfig>> GetById(int id);
        Task<ResponseData<MRes_SupplierConfig>> GetBySupplierId(int supplierId);
        Task<ResponseData<List<MRes_SupplierConfig>>> GetListByStatus(short status);
    }

    public class S_SupplierConfig : IS_SupplierConfig
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _currentUser;

        public S_SupplierConfig(MainDbContext context, ICurrentUser actor, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _currentUser = actor;
        }

        public async Task<ResponseData<MRes_SupplierConfig>> Create(MReq_SupplierConfig request)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
            try
            {
                res = await Save(request, false, false);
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

        public async Task<ResponseData<MRes_SupplierConfig>> Update(MReq_SupplierConfig request)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
            try
            {
                res = await Save(request, true, false);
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

        public async Task<ResponseData<MRes_SupplierConfig>> CreateOrUpdate(MReq_SupplierConfig request)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
            try
            {
                res = await Save(request, request?.Id > 0, true);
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

        public async Task<ResponseData<MRes_SupplierConfig>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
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
                var row = await _context.SupplierConfigs.FirstOrDefaultAsync(x => x.Id == id && x.SupplierId == _currentUser.SupplierId && x.Status != -1);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy cấu hình";
                    return res;
                }

                row.Status = status;
                row.UpdatedAt = DateTime.Now;
                row.UpdatedBy = _currentUser.AccountId;
                await _context.SaveChangesAsync();
                res.data = _mapper.Map<MRes_SupplierConfig>(row);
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
                var row = await _context.SupplierConfigs.FirstOrDefaultAsync(x => x.Id == id && x.SupplierId == _currentUser.SupplierId);
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy cấu hình";
                    return res;
                }

                _context.SupplierConfigs.Remove(row);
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

        public async Task<ResponseData<MRes_SupplierConfig>> GetById(int id)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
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
                var row = await _context.SupplierConfigs.AsNoTracking()
                    .Where(x => x.Id == id && x.SupplierId == _currentUser.SupplierId && x.Status != -1)
                    .ProjectTo<MRes_SupplierConfig>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy cấu hình";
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

        public async Task<ResponseData<MRes_SupplierConfig>> GetBySupplierId(int supplierId)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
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
                if (supplierId != _currentUser.SupplierId)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Doanh nghiệp không hợp lệ";
                    return res;
                }

                var row = await _context.SupplierConfigs.AsNoTracking()
                    .Where(x => x.SupplierId == supplierId && x.Status != -1)
                    .ProjectTo<MRes_SupplierConfig>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                if (row == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Không tìm thấy cấu hình";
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

        public async Task<ResponseData<List<MRes_SupplierConfig>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_SupplierConfig>>();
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
                res.data = await _context.SupplierConfigs.AsNoTracking()
                    .Where(x => x.SupplierId == _currentUser.SupplierId && x.Status == status && x.Status != -1)
                    .OrderBy(x => x.Id)
                    .Take(1000)
                    .ProjectTo<MRes_SupplierConfig>(_mapper.ConfigurationProvider)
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

        private async Task<ResponseData<MRes_SupplierConfig>> Save(MReq_SupplierConfig request, bool update, bool upsert)
        {
            var res = new ResponseData<MRes_SupplierConfig>();
            try
            {
                if ((request == null) || (request.SupplierId != _currentUser.SupplierId))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Doanh nghiệp không hợp lệ";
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
                    if (!(await _context.Suppliers.AsNoTracking()
                        .AnyAsync(x => x.Id == _currentUser.SupplierId && x.Status != -1)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy doanh nghiệp";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if ((request.MailPort.HasValue) && (!(request.MailPort is> 0 and <= 65535)))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Cổng SMTP không hợp lệ";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var data = await _context.SupplierConfigs.FirstOrDefaultAsync(x => x.SupplierId == _currentUser.SupplierId && x.Status != -1 && (upsert || x.Id == request.Id));
                    if (update)
                    {
                        if (data == null)
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Không tìm thấy cấu hình";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }
                    }
                    else if (!upsert)
                    {
                        if (await _context.SupplierConfigs.AsNoTracking()
                            .AnyAsync(x => x.SupplierId == _currentUser.SupplierId && x.Status != -1))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Doanh nghiệp đã có cấu hình";
                            if (_context.Database.CurrentTransaction != null)
                            {
                                await transaction.RollbackAsync();
                            }

                            return res;
                        }
                    }

                    if (data == null)
                    {
                        data = new()
                        {
                            Id = await _context.SupplierConfigs.AsNoTracking()
                                .OrderByDescending(x => x.Id)
                                .Select(x => x.Id)
                                .FirstOrDefaultAsync() + 1,
                            SupplierId = _currentUser.SupplierId,
                            CreatedAt = DateTime.Now,
                            CreatedBy = _currentUser.AccountId
                        };
                        _context.SupplierConfigs.Add(data);
                    }

                    data.MailDisplayName = request.MailDisplayName?.Trim();
                    data.MailFrom = request.MailFrom?.Trim();
                    data.MailHost = request.MailHost?.Trim();
                    data.MailPort = request.MailPort;
                    data.MailTo = request.MailTo?.Trim();
                    if (!string.IsNullOrWhiteSpace(request.MailPassword))
                    {
                        data.MailPassword = Encryptor.Encrypt(request.MailPassword);
                    }

                    data.Status = request.Status;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _currentUser.AccountId;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = _mapper.Map<MRes_SupplierConfig>(data);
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
