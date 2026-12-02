using Application.Common.Constants;
using Application.Models.Common;
using Application.Models.Request;
using Application.Models.Response;
using AutoMapper.QueryableExtensions;
using Infrastructure.DBContexts;
using Microsoft.EntityFrameworkCore;
using ProductEntity = Domain.Entities.Product;

namespace Infrastructure.Services;

public interface IS_Product
{
    public Task<ResponseData<MRes_Product>> Create(MReq_Product request);
    public Task<ResponseData<MRes_Product>> Update(MReq_Product request);
    public Task<ResponseData<bool>> Delete(int id);
    public Task<ResponseData<MRes_Product>> GetById(int id);
    public Task<ResponseData<List<MRes_Product>>> GetListByFullParam(MReq_Product_FullParam request);
}

public class S_Product : IS_Product
{
    private readonly ApplicationDBContext _context;
    private readonly AutoMapper.IMapper _mapper;

    public S_Product(ApplicationDBContext context, AutoMapper.IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ResponseData<MRes_Product>> Create(MReq_Product request)
    {
        var res = new ResponseData<MRes_Product>();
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
            var exists = await _context.Products
                .AsNoTracking()
                .AnyAsync(x => x.Name != null && x.Name.Trim().ToLower() == cleanName.ToLower());
            if (exists)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.DATA_EXISTED;
                return res;
            }

            var product = new ProductEntity
            {
                Name = cleanName,
                NameJson = request.NameJson?.Trim(),
                ShortDescription = request.ShortDescription?.Trim(),
                ShortDescriptionJson = request.ShortDescriptionJson?.Trim(),
                MetaTitle = request.MetaTitle?.Trim(),
                MetaTitleJson = request.MetaTitleJson?.Trim(),
                MetaDescription = request.MetaDescription?.Trim(),
                MetaDescriptionJson = request.MetaDescriptionJson?.Trim(),
                CategoryId = request.CategoryId,
                StatusId = request.StatusId?.Trim(),
                BrandId = request.BrandId,
                Origin = request.Origin?.Trim(),
                WarrantyPeriod = request.WarrantyPeriod?.Trim(),
                Unit = request.Unit?.Trim()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetById(product.Id);
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<MRes_Product>> Update(MReq_Product request)
    {
        var res = new ResponseData<MRes_Product>();
        try
        {
            if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (product == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            var cleanName = request.Name.Trim();
            if (!string.Equals(product.Name?.Trim(), cleanName, StringComparison.OrdinalIgnoreCase))
            {
                var duplicate = await _context.Products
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

            product.Name = cleanName;
            product.NameJson = request.NameJson?.Trim();
            product.ShortDescription = request.ShortDescription?.Trim();
            product.ShortDescriptionJson = request.ShortDescriptionJson?.Trim();
            product.MetaTitle = request.MetaTitle?.Trim();
            product.MetaTitleJson = request.MetaTitleJson?.Trim();
            product.MetaDescription = request.MetaDescription?.Trim();
            product.MetaDescriptionJson = request.MetaDescriptionJson?.Trim();
            product.CategoryId = request.CategoryId;
            product.StatusId = request.StatusId?.Trim();
            product.BrandId = request.BrandId;
            product.Origin = request.Origin?.Trim();
            product.WarrantyPeriod = request.WarrantyPeriod?.Trim();
            product.Unit = request.Unit?.Trim();

            await _context.SaveChangesAsync();

            return await GetById(product.Id);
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

            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            _context.Products.Remove(product);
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

    public async Task<ResponseData<MRes_Product>> GetById(int id)
    {
        var res = new ResponseData<MRes_Product>();
        try
        {
            if (id <= 0)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var data = await _context.Products
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<MRes_Product>(_mapper.ConfigurationProvider)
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

    public async Task<ResponseData<List<MRes_Product>>> GetListByFullParam(MReq_Product_FullParam request)
    {
        var res = new ResponseData<List<MRes_Product>>();
        try
        {
            request ??= new MReq_Product_FullParam();

            var query = _context.Products.AsNoTracking().AsQueryable();

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }

            if (request.CategoryId.HasValue && request.CategoryId.Value > 0)
            {
                query = query.Where(x => x.CategoryId == request.CategoryId.Value);
            }

            if (request.BrandId.HasValue && request.BrandId.Value > 0)
            {
                query = query.Where(x => x.BrandId == request.BrandId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.StatusId))
            {
                var statusId = request.StatusId.Trim();
                query = query.Where(x => x.StatusId == statusId);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var search = request.SearchText.Trim();
                query = query.Where(x =>
                    (x.Name != null && x.Name.Contains(search)) ||
                    (x.ShortDescription != null && x.ShortDescription.Contains(search)) ||
                    (x.Origin != null && x.Origin.Contains(search)));
            }

            var data = await query
                .OrderByDescending(x => x.Id)
                .ProjectTo<MRes_Product>(_mapper.ConfigurationProvider)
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
