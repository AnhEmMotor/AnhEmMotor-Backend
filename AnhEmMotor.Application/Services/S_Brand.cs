using Application.Common.Constants;
using Application.Models.Common;
using Application.Models.Request;
using Application.Models.Response;
using AutoMapper.QueryableExtensions;
using Domain.Entities;
using Infrastructure.DBContexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public interface IS_Brand
{
    public Task<ResponseData<MRes_Brand>> Create(MReq_Brand request);
    public Task<ResponseData<MRes_Brand>> Update(MReq_Brand request);
    public Task<ResponseData<bool>> Delete(int id);
    public Task<ResponseData<MRes_Brand>> GetById(int id);
    public Task<ResponseData<List<MRes_Brand>>> GetListByFullParam(MReq_Brand_FullParam request);
}

public class S_Brand : IS_Brand
{
    private readonly ApplicationDBContext _context;
    private readonly AutoMapper.IMapper _mapper;

    public S_Brand(ApplicationDBContext context, AutoMapper.IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ResponseData<MRes_Brand>> Create(MReq_Brand request)
    {
        var res = new ResponseData<MRes_Brand>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var cleanName = request.Name.Trim();
            var exists = await _context.Brands
                .AsNoTracking()
                .AnyAsync(x => x.Name != null && x.Name.Trim().ToLower() == cleanName.ToLower());
            if (exists)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.DATA_EXISTED;
                return res;
            }

            var brand = new Brand
            {
                Name = cleanName,
                NameJson = request.NameJson?.Trim(),
                Origin = request.Origin?.Trim(),
                LogoUrl = request.LogoUrl?.Trim(),
                Description = request.Description?.Trim(),
                DescriptionJson = request.DescriptionJson?.Trim()
            };

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();

            return await GetById(brand.Id);
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<MRes_Brand>> Update(MReq_Brand request)
    {
        var res = new ResponseData<MRes_Brand>();
        try
        {
            if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var brand = await _context.Brands.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (brand == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            var cleanName = request.Name.Trim();
            if (!string.Equals(brand.Name?.Trim(), cleanName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicate = await _context.Brands
                    .AsNoTracking()
                    .AnyAsync(x => x.Id != request.Id && x.Name != null && x.Name.Trim().ToLower() == cleanName.ToLower());
                if (duplicate)
                {
                    res.result = 0;
                    res.error.code = 400;
                    res.error.message = MessageErrorConstants.DATA_EXISTED;
                    return res;
                }
            }

            brand.Name = cleanName;
            brand.NameJson = request.NameJson?.Trim();
            brand.Origin = request.Origin?.Trim();
            brand.LogoUrl = request.LogoUrl?.Trim();
            brand.Description = request.Description?.Trim();
            brand.DescriptionJson = request.DescriptionJson?.Trim();

            await _context.SaveChangesAsync();

            return await GetById(brand.Id);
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

            var brand = await _context.Brands.FirstOrDefaultAsync(x => x.Id == id);
            if (brand == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            _context.Brands.Remove(brand);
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

    public async Task<ResponseData<MRes_Brand>> GetById(int id)
    {
        var res = new ResponseData<MRes_Brand>();
        try
        {
            if (id <= 0)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var data = await _context.Brands
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<MRes_Brand>(_mapper.ConfigurationProvider)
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

    public async Task<ResponseData<List<MRes_Brand>>> GetListByFullParam(MReq_Brand_FullParam request)
    {
        var res = new ResponseData<List<MRes_Brand>>();
        try
        {
            request ??= new MReq_Brand_FullParam();

            var query = _context.Brands.AsNoTracking().AsQueryable();

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(x => x.Name != null && x.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Origin))
            {
                var origin = request.Origin.Trim();
                query = query.Where(x => x.Origin != null && x.Origin.Contains(origin));
            }

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var search = request.SearchText.Trim();
                query = query.Where(x =>
                    (x.Name != null && x.Name.Contains(search)) ||
                    (x.Origin != null && x.Origin.Contains(search)) ||
                    (x.Description != null && x.Description.Contains(search)));
            }

            var data = await query
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Id)
                .ProjectTo<MRes_Brand>(_mapper.ConfigurationProvider)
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
