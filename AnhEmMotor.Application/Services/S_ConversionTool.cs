using Application.Common.Constants;
using Application.Models.Common;
using Application.Models.Request;
using Application.Models.Response;
using AutoMapper.QueryableExtensions;
using Domain.Entities;
using Infrastructure.DBContexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public interface IS_ConversionTool
{
    public Task<ResponseData<MRes_ConversionTool>> Create(MReq_ConversionTool request);
    public Task<ResponseData<MRes_ConversionTool>> Update(MReq_ConversionTool request);
    public Task<ResponseData<bool>> Delete(int id);
    public Task<ResponseData<MRes_ConversionTool>> GetById(int id);
    public Task<ResponseData<List<MRes_ConversionTool>>> GetListByFullParam(MReq_ConversionTool_FullParam request);
}

public class S_ConversionTool : IS_ConversionTool
{
    private readonly ApplicationDBContext _context;
    private readonly AutoMapper.IMapper _mapper;

    public S_ConversionTool(ApplicationDBContext context, AutoMapper.IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ResponseData<MRes_ConversionTool>> Create(MReq_ConversionTool request)
    {
        var res = new ResponseData<MRes_ConversionTool>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var entity = new ConversionTool
            {
                Type = string.IsNullOrWhiteSpace(request.Type) ? "Popup" : request.Type.Trim(),
                Name = request.Name.Trim(),
                Content = request.Content,
                DelaySeconds = request.DelaySeconds,
                Pages = request.Pages,
                IsActive = request.IsActive,
                ImageUrl = request.ImageUrl?.Trim(),
                Url = request.Url?.Trim(),
                Status = request.Status?.Trim()
            };

            _context.ConversionTools.Add(entity);
            await _context.SaveChangesAsync();

            return await GetById(entity.Id);
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<MRes_ConversionTool>> Update(MReq_ConversionTool request)
    {
        var res = new ResponseData<MRes_ConversionTool>();
        try
        {
            if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var entity = await _context.ConversionTools.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (entity == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            entity.Type = string.IsNullOrWhiteSpace(request.Type) ? "Popup" : request.Type.Trim();
            entity.Name = request.Name.Trim();
            entity.Content = request.Content;
            entity.DelaySeconds = request.DelaySeconds;
            entity.Pages = request.Pages;
            entity.IsActive = request.IsActive;
            entity.ImageUrl = request.ImageUrl?.Trim();
            entity.Url = request.Url?.Trim();
            entity.Status = request.Status?.Trim();

            await _context.SaveChangesAsync();

            return await GetById(entity.Id);
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<bool>> Delete(int id)
    {
        var res = new ResponseData<bool>();
        try
        {
            if (id <= 0)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var entity = await _context.ConversionTools.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            _context.ConversionTools.Remove(entity);
            await _context.SaveChangesAsync();

            res.result = 1;
            res.error.code = 200;
            res.data = true;
            return res;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<MRes_ConversionTool>> GetById(int id)
    {
        var res = new ResponseData<MRes_ConversionTool>();
        try
        {
            if (id <= 0)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var data = await _context.ConversionTools
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<MRes_ConversionTool>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (data == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            res.result = 1;
            res.error.code = 200;
            res.data = data;
            return res;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<List<MRes_ConversionTool>>> GetListByFullParam(MReq_ConversionTool_FullParam request)
    {
        var res = new ResponseData<List<MRes_ConversionTool>>();
        try
        {
            request ??= new MReq_ConversionTool_FullParam();

            var query = _context.ConversionTools.AsNoTracking().AsQueryable();

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                var type = request.Type.Trim();
                query = query.Where(x => x.Type == type);
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == request.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                var status = request.Status.Trim();
                query = query.Where(x => x.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var search = request.SearchText.Trim();
                query = query.Where(x => x.Name.Contains(search));
            }

            var data = await query
                .OrderByDescending(x => x.Id)
                .ProjectTo<MRes_ConversionTool>(_mapper.ConfigurationProvider)
                .ToListAsync();

            res.result = 1;
            res.error.code = 200;
            res.data = data;
            return res;
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }
}
