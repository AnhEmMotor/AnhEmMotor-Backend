using API_Transport_Management.Application.Ultilities;
using API_Transport_Management.Data.EF;
using API_Transport_Management.Data.Entities;
using API_Transport_Management.Models.Common;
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
    public interface IS_Action
    {
        Task<ResponseData<MRes_Action>> Create(MReq_Action request);
        Task<ResponseData<MRes_Action>> Update(MReq_Action request);
        Task<ResponseData<MRes_Action>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_Action>> GetById(int id);
        Task<ResponseData<List<MRes_Action>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_Action>>> GetListBySequenceStatus(string sequenceStatus);
        Task<ResponseData<object>> CreateList(string json, int createdBy);
    }

    public class S_Action : IS_Action
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _user;

        public S_Action(MainDbContext context, ICurrentUser user, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _user = user;
        }

        public async Task<ResponseData<MRes_Action>> Create(MReq_Action request)
        {
            var res = new ResponseData<MRes_Action>();
            try
            {
                if (!await CanManage(_context, _user))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = "Bạn không có quyền quản trị hoặc phiên đăng nhập đã thay đổi.";
                    return res;
                }

                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
                    return res;
                }

                if (!Valid(request) || !ValidStatus(request.Status ?? 1) || request.Status == -1)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                request.Keycode = request.Keycode.Trim();
                request.Name = request.Name.Trim();
                if (request.Keycode.Length == 0 || request.Name.Length == 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (!await _context.Controllers.AsNoTracking()
                        .AnyAsync(x => x.Id == request.ControllerId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy danh mục cha hợp lệ.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (await _context.Actions.AsNoTracking()
                        .AnyAsync(x => x.Status != -1 && x.Keycode == request.Keycode && x.ControllerId == request.ControllerId))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã chức năng đã tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var idMax = await _context.Actions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var data = new Data.Entities.Action
                    {
                        Id = checked(idMax + 1),
                        ControllerId = request.ControllerId,
                        Keycode = request.Keycode,
                        Name = request.Name,
                        Description = request.Description?.Trim(),
                        Status = request.Status ?? 1,
                        Sort = request.Sort
                    };
                    _context.Actions.Add(data);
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

        public async Task<ResponseData<MRes_Action>> Update(MReq_Action request)
        {
            var res = new ResponseData<MRes_Action>();
            try
            {
                if (!await CanManage(_context, _user))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = "Bạn không có quyền quản trị hoặc phiên đăng nhập đã thay đổi.";
                    return res;
                }

                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
                    return res;
                }

                if (!Valid(request) || request.Id <= 0 || !ValidStatus(request.Status ?? 1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                request.Keycode = request.Keycode.Trim();
                request.Name = request.Name.Trim();
                if (request.Keycode.Length == 0 || request.Name.Length == 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (!await _context.Controllers.AsNoTracking()
                        .AnyAsync(x => x.Id == request.ControllerId && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy danh mục cha hợp lệ.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    if (await _context.Actions.AsNoTracking()
                        .AnyAsync(x => x.Id != request.Id && x.Status != -1 && x.Keycode == request.Keycode && x.ControllerId == request.ControllerId))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã chức năng đã tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var data = await _context.Actions.FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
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

                    data.ControllerId = request.ControllerId;
                    data.Keycode = request.Keycode;
                    data.Name = request.Name;
                    data.Description = request.Description?.Trim();
                    data.Sort = request.Sort;
                    var status = (int? )(request.Status ?? 1);
                    data.Status = status;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    var projected = await _context.Actions.AsNoTracking()
                        .Where(x => x.Id == data.Id)
                        .ProjectTo<MRes_Action>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (projected == null)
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

                    res.data = projected;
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

        public async Task<ResponseData<MRes_Action>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_Action>();
            try
            {
                if (!await CanManage(_context, _user))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = "Bạn không có quyền quản trị hoặc phiên đăng nhập đã thay đổi.";
                    return res;
                }

                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
                    return res;
                }

                if (id <= 0 || !ValidStatus(status))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var data = await _context.Actions.FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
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

                    data.Status = status;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    var projected = await _context.Actions.AsNoTracking()
                        .Where(x => x.Id == id)
                        .ProjectTo<MRes_Action>(_mapper.ConfigurationProvider)
                        .FirstOrDefaultAsync();
                    if (projected == null)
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

                    res.data = projected;
                    res.result = 1;
                    res.error.code = 200;
                    res.error.message = status == -1 ? MessageErrorConstants.DELETE_SUCCESS : MessageErrorConstants.UPDATE_SUCCESS;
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

        public async Task<ResponseData<int>> Delete(int id)
        {
            var res = new ResponseData<int>();
            try
            {
                if (!await CanManage(_context, _user))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = "Bạn không có quyền quản trị hoặc phiên đăng nhập đã thay đổi.";
                    return res;
                }

                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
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
                    var data = await _context.Actions.FirstOrDefaultAsync(x => x.Id == id);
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

                    if (await _context.AccountActions.AsNoTracking()
                        .AnyAsync(x => x.ActionId == id) || await _context.GroupPermitActions.AsNoTracking()
                        .AnyAsync(x => x.ActionId == id))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Dữ liệu đang được sử dụng, không thể xóa cứng.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    _context.Actions.Remove(data);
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

        public async Task<ResponseData<MRes_Action>> GetById(int id)
        {
            var res = new ResponseData<MRes_Action>();
            try
            {
                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
                    return res;
                }

                if (id <= 0)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var data = await _context.Actions.AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_Action>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<List<MRes_Action>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_Action>>();
            try
            {
                if (!ValidStatus(status))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                res = await GetListBySequenceStatus(status.ToString());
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

        public async Task<ResponseData<List<MRes_Action>>> GetListBySequenceStatus(string sequenceStatus)
        {
            var res = new ResponseData<List<MRes_Action>>();
            try
            {
                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
                    return res;
                }

                if (!TryStatuses(sequenceStatus, out var statuses))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var data = await _context.Actions.AsNoTracking()
                    .Where(x => x.Status != -1 && x.Status.HasValue && statuses.Contains(x.Status.Value))
                    .OrderBy(x => x.Sort)
                    .ThenBy(x => x.Id)
                    .ProjectTo<MRes_Action>(_mapper.ConfigurationProvider)
                    .ToListAsync();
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

        public async Task<ResponseData<object>> CreateList(string json, int createdBy)
        {
            var res = new ResponseData<object>();
            try
            {
                if (!await CanManage(_context, _user))
                {
                    res.result = 0;
                    res.error.code = 403;
                    res.error.message = "Bạn không có quyền quản trị hoặc phiên đăng nhập đã thay đổi.";
                    return res;
                }

                if (!SignedIn(_user))
                {
                    res.result = 0;
                    res.error.code = 401;
                    res.error.message = "Vui lòng đăng nhập.";
                    return res;
                }

                List<MReq_Action> items;
                try
                {
                    items = JsonConvert.DeserializeObject<List<MReq_Action>>(json ?? "") ?? [];
                }
                catch (JsonException)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu JSON không đúng định dạng.";
                    return res;
                }

                if (items.Count == 0 || items.Any(x => !Valid(x) || x.ControllerId <= 0 || !ValidStatus(x.Status ?? 1) || x.Status == -1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                foreach (var item in items)
                {
                    item.Keycode = item.Keycode.Trim();
                    item.Name = item.Name.Trim();
                }

                if (items.Any(x => x.Keycode.Length == 0 || x.Name.Length == 0) || items.GroupBy(x => (x.ControllerId, x.Keycode.ToUpperInvariant())).Any(g => g.Count() > 1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách thao tác rỗng hoặc trùng mã.";
                    return res;
                }

                var controllerIds = items.Select(x => x.ControllerId)
                    .Distinct().ToList();
                var codes = items.Select(x => x.Keycode)
                    .Distinct().ToList();
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var count = await _context.Controllers.AsNoTracking()
                        .CountAsync(x => controllerIds.Contains(x.Id) && x.Status != -1);
                    if (count != controllerIds.Count)
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Không tìm thấy danh mục cha hợp lệ.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var existing = await _context.Actions.AsNoTracking()
                        .Where(x => controllerIds.Contains(x.ControllerId) && codes.Contains(x.Keycode) && x.Status != -1)
                        .Select(x => new { x.ControllerId, x.Keycode })
                        .ToListAsync();
                    var duplicateKeys = existing.Select(x => (x.ControllerId, x.Keycode.ToUpperInvariant()))
                        .ToHashSet();
                    if (items.Any(x => duplicateKeys.Contains((x.ControllerId, x.Keycode.ToUpperInvariant()))))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã thao tác đã tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var id = await _context.Actions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var actions = items.Select(x => new Data.Entities.Action { Id = checked(++id), ControllerId = x.ControllerId, Keycode = x.Keycode, Name = x.Name, Description = x.Description?.Trim(), Status = 1, Sort = x.Sort }).ToList();
                    _context.Actions.AddRange(actions);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = null;
                    res.result = 1;
                    res.error.code = 201;
                    res.error.message = MessageErrorConstants.CREATE_SUCCESS;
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
