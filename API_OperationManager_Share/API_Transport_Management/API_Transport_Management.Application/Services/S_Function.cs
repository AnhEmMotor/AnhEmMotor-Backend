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
    public interface IS_Function
    {
        Task<ResponseData<MRes_Function>> Create(MReq_Function request);
        Task<ResponseData<MRes_Function>> Update(MReq_Function request);
        Task<ResponseData<MRes_Function>> UpdateStatus(int id, short status, int updatedBy);
        Task<ResponseData<int>> Delete(int id);
        Task<ResponseData<MRes_Function>> GetById(int id);
        Task<ResponseData<List<MRes_Function>>> GetListByStatus(short status);
        Task<ResponseData<List<MRes_Function>>> GetListBySequenceStatus(string sequenceStatus);
        Task<ResponseData<object>> CreateSecond(string json);
        Task<ResponseData<object>> UpdateStatusList(short status);
        Task<ResponseData<object>> UpdateSort(string json);
    }

    public class S_Function : IS_Function
    {
        private readonly IMapper _mapper;
        private readonly MainDbContext _context;
        private readonly ICurrentUser _user;

        public S_Function(MainDbContext context, ICurrentUser user, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
            _user = user;
        }

        public async Task<ResponseData<MRes_Function>> Create(MReq_Function request)
        {
            var res = new ResponseData<MRes_Function>();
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
                    if (await _context.Functions.AsNoTracking()
                        .AnyAsync(x => x.Status != -1 && x.Keycode == request.Keycode))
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

                    var idMax = await _context.Functions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var data = new Function
                    {
                        Id = checked(idMax + 1),
                        Keycode = request.Keycode,
                        Name = request.Name,
                        Description = request.Description?.Trim(),
                        Status = request.Status ?? 1,
                        Sort = request.Sort
                    };
                    _context.Functions.Add(data);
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

        public async Task<ResponseData<MRes_Function>> Update(MReq_Function request)
        {
            var res = new ResponseData<MRes_Function>();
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
                    if (await _context.Functions.AsNoTracking()
                        .AnyAsync(x => x.Id != request.Id && x.Status != -1 && x.Keycode == request.Keycode))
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

                    var data = await _context.Functions.FirstOrDefaultAsync(x => x.Id == request.Id && x.Status != -1);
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

                    data.Keycode = request.Keycode;
                    data.Name = request.Name;
                    data.Description = request.Description?.Trim();
                    data.Sort = request.Sort;
                    var status = (int? )(request.Status ?? 1);
                    data.Status = status;
                    if (status != 1)
                    {
                        var id = data.Id;
                        var childIds = _context.Controllers.Where(x => x.FunctionId == id)
                            .Select(x => x.Id);
                        await _context.Actions.Where(x => childIds.Contains(x.ControllerId) && x.Status != -1)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
                        await _context.Controllers.Where(x => x.FunctionId == id && x.Status != -1)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    var projected = await _context.Functions.AsNoTracking()
                        .Where(x => x.Id == data.Id)
                        .ProjectTo<MRes_Function>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<MRes_Function>> UpdateStatus(int id, short status, int updatedBy)
        {
            var res = new ResponseData<MRes_Function>();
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
                    var data = await _context.Functions.FirstOrDefaultAsync(x => x.Id == id && x.Status != -1);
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
                    if (status != 1)
                    {
                        var childIds = _context.Controllers.Where(x => x.FunctionId == id)
                            .Select(x => x.Id);
                        await _context.Actions.Where(x => childIds.Contains(x.ControllerId) && x.Status != -1)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
                        await _context.Controllers.Where(x => x.FunctionId == id && x.Status != -1)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    var projected = await _context.Functions.AsNoTracking()
                        .Where(x => x.Id == id)
                        .ProjectTo<MRes_Function>(_mapper.ConfigurationProvider)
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
                    var data = await _context.Functions.FirstOrDefaultAsync(x => x.Id == id);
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

                    if (await _context.Controllers.AsNoTracking()
                        .AnyAsync(x => x.FunctionId == id))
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

                    _context.Functions.Remove(data);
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

        public async Task<ResponseData<MRes_Function>> GetById(int id)
        {
            var res = new ResponseData<MRes_Function>();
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

                var data = await _context.Functions.AsNoTracking()
                    .Where(x => x.Id == id && x.Status != -1)
                    .ProjectTo<MRes_Function>(_mapper.ConfigurationProvider)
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

        public async Task<ResponseData<List<MRes_Function>>> GetListByStatus(short status)
        {
            var res = new ResponseData<List<MRes_Function>>();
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

        public async Task<ResponseData<List<MRes_Function>>> GetListBySequenceStatus(string sequenceStatus)
        {
            var res = new ResponseData<List<MRes_Function>>();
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

                var data = await _context.Functions.AsNoTracking()
                    .Where(x => x.Status != -1 && x.Status.HasValue && statuses.Contains(x.Status.Value))
                    .OrderBy(x => x.Sort)
                    .ThenBy(x => x.Id)
                    .ProjectTo<MRes_Function>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                foreach (var item in data)
                {
                    item.controllerObjs = item.controllerObjs.Where(x => x.Status.HasValue && statuses.Contains(x.Status.Value)).ToList();
                    foreach (var child in item.controllerObjs)
                    {
                        child.actionObjs = child.actionObjs.Where(x => x.Status.HasValue && statuses.Contains(x.Status.Value)).ToList();
                    }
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

        public async Task<ResponseData<object>> CreateSecond(string json)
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

                List<MRes_Function> items;
                try
                {
                    items = JsonConvert.DeserializeObject<List<MRes_Function>>(json ?? "") ?? [];
                }
                catch (JsonException)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu JSON không đúng định dạng.";
                    return res;
                }

                if (items.Count == 0 || items.Any(x => x == null))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                foreach (var item in items)
                {
                    item.Keycode = item.Keycode?.Trim();
                    item.Name = item.Name?.Trim();
                    item.controllerObjs ??= [];
                    if (string.IsNullOrWhiteSpace(item.Keycode) || item.Keycode.Length > 20 || string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 50 || item.Description?.Length > 150 || item.controllerObjs.Any(x => x == null))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                        return res;
                    }

                    foreach (var child in item.controllerObjs)
                    {
                        child.Keycode = child.Keycode?.Trim();
                        child.Name = child.Name?.Trim();
                        child.actionObjs ??= [];
                        if (string.IsNullOrWhiteSpace(child.Keycode) || child.Keycode.Length > 50 || string.IsNullOrWhiteSpace(child.Name) || child.Name.Length > 50 || child.Description?.Length > 150 || child.actionObjs.Any(x => x == null))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                            return res;
                        }

                        foreach (var action in child.actionObjs)
                        {
                            action.Keycode = action.Keycode?.Trim();
                            action.Name = action.Name?.Trim();
                            if (string.IsNullOrWhiteSpace(action.Keycode) || action.Keycode.Length > 20 || string.IsNullOrWhiteSpace(action.Name) || action.Name.Length > 50 || action.Description?.Length > 150)
                            {
                                res.result = 0;
                                res.error.code = 400;
                                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                                return res;
                            }
                        }

                        if (child.actionObjs.GroupBy(x => x.Keycode, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
                        {
                            res.result = 0;
                            res.error.code = 400;
                            res.error.message = "Danh sách thao tác bị trùng mã.";
                            return res;
                        }
                    }

                    if (item.controllerObjs.GroupBy(x => x.Keycode, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Danh sách chức năng bị trùng mã.";
                        return res;
                    }
                }

                if (items.GroupBy(x => x.Keycode, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách phân hệ bị trùng mã.";
                    return res;
                }

                var keys = items.Select(x => x.Keycode).ToList();
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    if (await _context.Functions.AsNoTracking()
                        .AnyAsync(x => keys.Contains(x.Keycode) && x.Status != -1))
                    {
                        res.result = 0;
                        res.error.code = 400;
                        res.error.message = "Mã phân hệ đã tồn tại.";
                        if (_context.Database.CurrentTransaction != null)
                        {
                            await transaction.RollbackAsync();
                        }

                        return res;
                    }

                    var functionId = await _context.Functions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var controllerId = await _context.Controllers.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var actionId = await _context.Actions.AsNoTracking()
                        .OrderByDescending(x => x.Id)
                        .Select(x => x.Id)
                        .FirstOrDefaultAsync();
                    var functions = new List<Function>();
                    var controllers = new List<Controller>();
                    var actions = new List<Data.Entities.Action>();
                    foreach (var item in items)
                    {
                        var function = new Function
                        {
                            Id = checked(++functionId),
                            Keycode = item.Keycode,
                            Name = item.Name,
                            Description = item.Description?.Trim(),
                            Status = 1,
                            Sort = functions.Count + 1
                        };
                        functions.Add(function);
                        foreach (var child in item.controllerObjs)
                        {
                            var controller = new Controller
                            {
                                Id = checked(++controllerId),
                                FunctionId = function.Id,
                                Keycode = child.Keycode,
                                Name = child.Name,
                                Description = child.Description?.Trim(),
                                Status = 1,
                                Sort = controllers.Count + 1
                            };
                            controllers.Add(controller);
                            foreach (var action in child.actionObjs)
                            {
                                actions.Add(new Data.Entities.Action { Id = checked(++actionId), ControllerId = controller.Id, Keycode = action.Keycode, Name = action.Name, Description = action.Description?.Trim(), Status = 1, Sort = actions.Count + 1 });
                            }
                        }
                    }

                    _context.Functions.AddRange(functions);
                    _context.Controllers.AddRange(controllers);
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

        public async Task<ResponseData<object>> UpdateStatusList(short status)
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

                if (!ValidStatus(status))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var count = await _context.Functions.Where(x => x.Status != -1)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (int? )status));
                    count += await _context.Controllers.Where(x => x.Status != -1)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (int? )status));
                    count += await _context.Actions.Where(x => x.Status != -1)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, (int? )status));
                    await transaction.CommitAsync();
                    res.data = count;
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

        public async Task<ResponseData<object>> UpdateSort(string json)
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

                List<MRes_Function> items;
                try
                {
                    items = JsonConvert.DeserializeObject<List<MRes_Function>>(json ?? "") ?? [];
                }
                catch (JsonException)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Dữ liệu JSON không đúng định dạng.";
                    return res;
                }

                if (items.Count == 0 || items.Any(x => x == null || x.Id <= 0 || x.controllerObjs?.Any(c => c == null || c.Id <= 0 || c.actionObjs?.Any(a => a == null || a.Id <= 0) == true) == true))
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                    return res;
                }

                var functionIds = items.Select(x => x.Id).ToList();
                var controllerItems = items.SelectMany(x => x.controllerObjs ?? []).ToList();
                var actionItems = controllerItems.SelectMany(x => x.actionObjs ?? []).ToList();
                var controllerIds = controllerItems.Select(x => x.Id).ToList();
                var actionIds = actionItems.Select(x => x.Id).ToList();
                if (functionIds.Distinct().Count() != functionIds.Count || controllerIds.Distinct().Count() != controllerIds.Count || actionIds.Distinct().Count() != actionIds.Count)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = "Danh sách sắp xếp bị trùng ID.";
                    return res;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                try
                {
                    var functions = await _context.Functions.Where(x => functionIds.Contains(x.Id) && x.Status != -1)
                        .ToDictionaryAsync(x => x.Id);
                    var controllers = await _context.Controllers.Where(x => controllerIds.Contains(x.Id) && x.Status != -1)
                        .ToDictionaryAsync(x => x.Id);
                    var actions = await _context.Actions.Where(x => actionIds.Contains(x.Id) && x.Status != -1)
                        .ToDictionaryAsync(x => x.Id);
                    if (functions.Count != functionIds.Count || controllers.Count != controllerIds.Count || actions.Count != actionIds.Count)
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

                    foreach (var item in items)
                    {
                        foreach (var child in item.controllerObjs ?? [])
                        {
                            if (controllers[child.Id].FunctionId != item.Id)
                            {
                                res.result = 0;
                                res.error.code = 400;
                                res.error.message = "Chức năng không thuộc phân hệ.";
                                if (_context.Database.CurrentTransaction != null)
                                {
                                    await transaction.RollbackAsync();
                                }

                                return res;
                            }

                            foreach (var action in child.actionObjs ?? [])
                            {
                                if (actions[action.Id].ControllerId != child.Id)
                                {
                                    res.result = 0;
                                    res.error.code = 400;
                                    res.error.message = "Thao tác không thuộc chức năng.";
                                    if (_context.Database.CurrentTransaction != null)
                                    {
                                        await transaction.RollbackAsync();
                                    }

                                    return res;
                                }
                            }
                        }
                    }

                    for (var i = 0; i < functionIds.Count; i++)
                    {
                        functions[functionIds[i]].Sort = i;
                    }

                    for (var i = 0; i < controllerIds.Count; i++)
                    {
                        controllers[controllerIds[i]].Sort = i;
                    }

                    for (var i = 0; i < actionIds.Count; i++)
                    {
                        actions[actionIds[i]].Sort = i;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    res.data = null;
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
    }

    internal static class PermissionData
    {
        internal static bool SignedIn(ICurrentUser user) => user.IsAuthenticated && user.AccountId > 0;
        internal static bool InSupplier(ICurrentUser user, int supplierId) => SignedIn(user) && supplierId > 0 && supplierId == user.SupplierId;
        internal static async Task<bool> CanManage(MainDbContext db, ICurrentUser user)
        {
            if (!InSupplier(user, user.SupplierId) || user.AccountType != EN_Account_Type.ADM)
                return false;

            return await SharedSystemSupport.CheckAccess(db, user, requireAdmin: true) == null;
        }

        internal static bool Valid(object model) => model != null && Validator.TryValidateObject(model, new ValidationContext(model), null, true);
        internal static bool ValidStatus(int? status) => status is -1 or 0 or 1;
        internal static bool TryIds(string json, out List<int> ids, bool allowEmpty = false)
        {
            ids = [];
            try
            {
                if (string.IsNullOrWhiteSpace(json))
                {
                    return allowEmpty;
                }

                ids = JsonConvert.DeserializeObject<List<int>>(json) ?? [];
                if (ids.Count > 1000 || ids.Any(x => x <= 0) || ids.Distinct().Count() != ids.Count)
                {
                    return false;
                }

                ids = ids.Distinct().ToList();
                return allowEmpty || ids.Count > 0;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        internal static bool TryStatuses(string value, out List<int> statuses)
        {
            statuses = [];
            if (string.IsNullOrWhiteSpace(value))
            {
                statuses = [0, 1];
                return true;
            }

            foreach (var part in value.Split(','))
            {
                if (!int.TryParse(part.Trim(), out var status) || !ValidStatus(status))
                {
                    return false;
                }

                statuses.Add(status);
            }

            statuses = statuses.Distinct().ToList();
            return statuses.Count > 0;
        }

    }
}
