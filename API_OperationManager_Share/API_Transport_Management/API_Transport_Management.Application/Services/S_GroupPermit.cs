using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Enums;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities.Constants;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
using static API_Transport_Management.Application.Services.PermissionData;

namespace API_Transport_Management.Application.Services
{
    public interface IS_GroupPermit
    {
        Task<ResponseData<MRes_GroupPermit>> Create(MReq_GroupPermit request);
        Task<ResponseData<MRes_GroupPermit>> Update(MReq_GroupPermit request);
        Task<ResponseData<MRes_GroupPermit>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<List<MRes_GroupPermit>>> UpdateStatusList(string jsonLstId, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_GroupPermit>> GetById(int id);
        Task<ResponseData<List<MRes_GroupPermit>>> GetListByStatus(short status, int? supplierId = null);
        Task<ResponseData<List<MRes_GroupPermit>>> GetListByPaging(MReq_GroupPermitPaging request);
        Task<ResponseData<List<MRes_GroupPermit>>> GetListBySequenceStatusSupplierId(string sequenceStatus, int supplierId, byte? type);
    }

    public class S_GroupPermit : IS_GroupPermit
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _user;

        public S_GroupPermit(MainDbContext context, ICurrentUser user, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _user = user;
        }

        private IQueryable<GroupPermit> Scope() => _context.GroupPermits
            .Where(x => x.SupplierId > 0 && (_user.AccountType == EN_Account_Type.ADM || x.SupplierId == _user.SupplierId) && x.Status != -1);

        public async Task<ResponseData<MRes_GroupPermit>> Create(MReq_GroupPermit request)
        {
            var res = new ResponseData<MRes_GroupPermit>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, request?.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!Valid(request) || request.SupplierId <= 0 || !ValidStatus(request.Status) || request.Status == -1 || request.Type > 1 || request.IsDefault is < 0 or > 2)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                request.Code = request.Code?.Trim().ToUpperInvariant();
                request.Name = request.Name.Trim();
                if (request.Name.Length == 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (!string.IsNullOrEmpty(request.Code) && await _context.GroupPermits.AsNoTracking()
                        .AnyAsync(x => x.SupplierId == request.SupplierId && x.Code == request.Code && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã nhóm quyền đã tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var idMax = await _context.GroupPermits.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var data = new GroupPermit
                    {
                        Id = checked(idMax + 1),
                        SupplierId = request.SupplierId,
                        Code = request.Code,
                        Type = request.Type,
                        Name = request.Name,
                        Email = request.Email?.Trim(),
                        Description = request.Description?.Trim(),
                        Status = request.Status,
                        IsDefault = request.IsDefault,
                        CreatedAt = DateTime.Now,
                        CreatedBy = _user.AccountId
                    };
                    _context.GroupPermits.Add(data);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    var result = await GetById(data.Id);
                    if (result.result != 1)
                    {
                        res = result;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    result.error.code = 201;
                    result.error.message = MessageErrorConstants.CREATE_SUCCESS;
                    res = result;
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

        public async Task<ResponseData<MRes_GroupPermit>> Update(MReq_GroupPermit request)
        {
            var res = new ResponseData<MRes_GroupPermit>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, request?.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!Valid(request) || request.SupplierId <= 0 || request.Id <= 0 || !ValidStatus(request.Status) || request.Type > 1 || request.IsDefault is < 0 or > 2)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                request.Code = request.Code?.Trim().ToUpperInvariant();
                request.Name = request.Name.Trim();
                if (request.Name.Length == 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var data = await Scope().FirstOrDefaultAsync(x => x.Id == request.Id && x.SupplierId == request.SupplierId);
                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (!string.IsNullOrEmpty(request.Code) && await _context.GroupPermits.AsNoTracking()
                        .AnyAsync(x => x.Id != request.Id && x.SupplierId == request.SupplierId && x.Code == request.Code && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã nhóm quyền đã tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    data.Code = request.Code;
                    data.Type = request.Type;
                    data.Name = request.Name;
                    data.Email = request.Email?.Trim();
                    data.Description = request.Description?.Trim();
                    data.Status = request.Status;
                    data.IsDefault = request.IsDefault;
                    data.UpdatedAt = DateTime.Now;
                    data.UpdatedBy = _user.AccountId;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    var result = await _context.GroupPermits.AsNoTracking()
                        .Where(x => x.Id == data.Id)
                        .ProjectTo<MRes_GroupPermit>(_mapper.ConfigurationProvider, null, x => x.CreatedAt, x => x.CreatedBy, x => x.UpdatedAt, x => x.UpdatedBy)
                        .FirstOrDefaultAsync();
                    if (result == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    res.data = result;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.UPDATE_SUCCESS;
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

        public async Task<ResponseData<MRes_GroupPermit>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_GroupPermit>();
            try
            {
                var result = await UpdateStatusList(JsonConvert.SerializeObject(new[] { id }), status, updatedBy);
                if (result.result != 1)
                {
                    res.result = result.result;
                    res.error.code = result.error.code;
                    res.error.message = result.error.message;
                    return res;
                }

                var data = result.data?.FirstOrDefault();
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.data = data;
                res.result = 1;
                res.error.code = 200;
                res.error.message = result.error.message;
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

        public async Task<ResponseData<List<MRes_GroupPermit>>> UpdateStatusList(string jsonLstId, short status, int updatedBy)
        {
            var res = new ResponseData<List<MRes_GroupPermit>>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!ValidStatus(status) || !TryIds(jsonLstId, out var ids))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var data = await Scope().Where(x => ids.Contains(x.Id))
                    .ToListAsync();
                if (data.Count != ids.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                var now = DateTime.Now;
                foreach (var item in data)
                {
                    item.Status = status;
                    item.UpdatedBy = _user.AccountId;
                    item.UpdatedAt = now;
                }

                await _context.SaveChangesAsync();
                var result = await _context.GroupPermits.AsNoTracking()
                    .Where(x => ids.Contains(x.Id))
                    .OrderBy(x => x.Id)
                    .ProjectTo<MRes_GroupPermit>(_mapper.ConfigurationProvider, null, x => x.CreatedAt, x => x.CreatedBy, x => x.UpdatedAt, x => x.UpdatedBy)
                    .ToListAsync();
                res.data = result;
                res.result = 1;
                res.error.code = 200;
                res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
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
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (id <= 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var data = await _context.GroupPermits.FirstOrDefaultAsync(x => x.Id == id && x.SupplierId > 0 && (_user.AccountType == EN_Account_Type.ADM || x.SupplierId == _user.SupplierId));
                    if (data == null)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (await _context.GroupPermitAccounts.AsNoTracking()
                        .AnyAsync(x => x.GroupPermitId == id) || await _context.GroupPermitActions.AsNoTracking()
                        .AnyAsync(x => x.GroupPermitId == id))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Nhóm quyền đang được sử dụng, không thể xóa cứng.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    _context.GroupPermits.Remove(data);
                    var save = await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = save;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = MessageErrorConstants.DELETE_SUCCESS;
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

        public async Task<ResponseData<MRes_GroupPermit>> GetById(int id)
        {
            var res = new ResponseData<MRes_GroupPermit>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (id <= 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var data = await Scope().AsNoTracking().Where(x => x.Id == id)
                    .ProjectTo<MRes_GroupPermit>(_mapper.ConfigurationProvider, null, x => x.CreatedAt, x => x.CreatedBy, x => x.UpdatedAt, x => x.UpdatedBy)
                    .FirstOrDefaultAsync();
                if (data == null)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DO_NOT_FIND_DATA;
                    return res;
                }

                res.data = data;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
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

        public async Task<ResponseData<List<MRes_GroupPermit>>> GetListByStatus(short status, int? supplierId = null)
        {
            var res = new ResponseData<List<MRes_GroupPermit>>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (!ValidStatus(status))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                res.data = await Scope().AsNoTracking().Where(x => x.SupplierId == (supplierId ?? _user.SupplierId) && x.Status == status)
                    .OrderBy(x => x.Name)
                    .ThenBy(x => x.Id)
                    .ProjectTo<MRes_GroupPermit>(_mapper.ConfigurationProvider, null, x => x.CreatedAt, x => x.CreatedBy, x => x.UpdatedAt, x => x.UpdatedBy)
                    .ToListAsync();
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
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

        public async Task<ResponseData<List<MRes_GroupPermit>>> GetListByPaging(MReq_GroupPermitPaging request)
        {
            var res = new ResponseData<List<MRes_GroupPermit>>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, request?.SupplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (request == null || !TryStatuses(request.SequenceStatus, out var statuses) || request.Type > 1)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var query = Scope().AsNoTracking().Where(x => x.SupplierId == (request.SupplierId ?? _user.SupplierId) && statuses.Contains(x.Status));
                if (request.Type.HasValue)
                {
                    query = query.Where(x => x.Type == request.Type);
                }

                var text = request.SearchText?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    query = query.Where(x => x.Name.StartsWith(text) || x.Code.StartsWith(text));
                }

                var count = await query.CountAsync();
                var page = request.Page > 0 ? request.Page : 1;
                var record = request.Record > 0 ? Math.Min(request.Record, 1000) : 20;
                var offset = ((long)page - 1) * record;
                if (offset > int.MaxValue)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Trang vượt quá giới hạn.";
                    return res;
                }

                res.data = await query.OrderBy(x => x.Name)
                    .ThenBy(x => x.Id)
                    .Skip((int)offset)
                    .Take(record)
                    .ProjectTo<MRes_GroupPermit>(_mapper.ConfigurationProvider, null, x => x.CreatedAt, x => x.CreatedBy, x => x.UpdatedAt, x => x.UpdatedBy)
                    .ToListAsync();
                res.data2nd = count;
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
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

        public async Task<ResponseData<List<MRes_GroupPermit>>> GetListBySequenceStatusSupplierId(string sequenceStatus, int supplierId, byte? type)
        {
            var res = new ResponseData<List<MRes_GroupPermit>>();
            try
            {
                var accessError = await SharedSystemSupport.CheckAccess(_context, _user, supplierId);
                if (accessError != null)
                {
                    res.result = 0;
                    res.error.code = accessError.StatusCode;
                    res.error.message = accessError.Message;
                    return res;
                }

                if (type > 1 || !TryStatuses(sequenceStatus, out var statuses))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var query = Scope().AsNoTracking().Where(x => x.SupplierId == supplierId && statuses.Contains(x.Status));
                if (type.HasValue)
                {
                    query = query.Where(x => x.Type == type);
                }

                res.data = await query.OrderBy(x => x.Name)
                    .ThenBy(x => x.Id)
                    .ProjectTo<MRes_GroupPermit>(_mapper.ConfigurationProvider, null, x => x.CreatedAt, x => x.CreatedBy, x => x.UpdatedAt, x => x.UpdatedBy)
                    .ToListAsync();
                res.result = 1;
                res.error.code = 200;
                res.error.message = "";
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
