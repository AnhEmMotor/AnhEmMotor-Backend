using Application.Common.Constants;
using Application.Interfaces.Services;
using Application.Models.Common;
using Application.Models.Request;
using Application.Models.Response;
using AutoMapper.QueryableExtensions;
using Domain.Entities;
using Infrastructure.DBContexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public interface IS_Banner
{
    public Task<ResponseData<MRes_Banner>> Create(MReq_Banner request);
    public Task<ResponseData<MRes_Banner>> Update(MReq_Banner request);
    public Task<ResponseData<bool>> Delete(int id);
    public Task<ResponseData<MRes_Banner>> GetById(int id);
    public Task<ResponseData<List<MRes_Banner>>> GetListByFullParam(MReq_Banner_FullParam request);
}

public class S_Banner : IS_Banner
{
    private readonly ApplicationDBContext _context;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly AutoMapper.IMapper _mapper;

    public S_Banner(
        ApplicationDBContext context,
        ICurrentUserContext currentUserContext,
        AutoMapper.IMapper mapper)
    {
        _context = context;
        _currentUserContext = currentUserContext;
        _mapper = mapper;
    }

    public async Task<ResponseData<MRes_Banner>> Create(MReq_Banner request)
    {
        var res = new ResponseData<MRes_Banner>();
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.DesktopImageUrl))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var banner = new Banner
            {
                Title = request.Title.Trim(),
                DesktopImageUrl = request.DesktopImageUrl.Trim(),
                MobileImageUrl = request.MobileImageUrl?.Trim(),
                Description = request.Description?.Trim(),
                CtaLink = request.CtaLink?.Trim(),
                CtaLabel = request.CtaLabel?.Trim(),
                Placement = request.Placement?.Trim()
            };

            _context.Banners.Add(banner);
            _context.BannerAuditLogs.Add(new BannerAuditLog
            {
                Banner = banner,
                Action = "Create",
                ChangedBy = _currentUserContext.GetUserId().ToString(),
                Details = $"Created banner '{banner.Title}'"
            });

            await _context.SaveChangesAsync();

            return await GetById(banner.Id);
        }
        catch (Exception ex)
        {
            res.result = -1;
            res.error.code = 500;
            res.error.message = $"Exception: {ex.Message}\r\n{ex.InnerException?.Message}";
            return res;
        }
    }

    public async Task<ResponseData<MRes_Banner>> Update(MReq_Banner request)
    {
        var res = new ResponseData<MRes_Banner>();
        try
        {
            if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.DesktopImageUrl))
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var banner = await _context.Banners.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (banner == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            banner.Title = request.Title.Trim();
            banner.DesktopImageUrl = request.DesktopImageUrl.Trim();
            banner.MobileImageUrl = request.MobileImageUrl?.Trim();
            banner.Description = request.Description?.Trim();
            banner.CtaLink = request.CtaLink?.Trim();
            banner.CtaLabel = request.CtaLabel?.Trim();
            banner.Placement = request.Placement?.Trim();

            _context.BannerAuditLogs.Add(new BannerAuditLog
            {
                Banner = banner,
                Action = "Update",
                ChangedBy = _currentUserContext.GetUserId().ToString(),
                Details = $"Updated banner '{banner.Title}'"
            });

            await _context.SaveChangesAsync();

            return await GetById(banner.Id);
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

            var banner = await _context.Banners.FirstOrDefaultAsync(x => x.Id == id);
            if (banner == null)
            {
                res.result = 0;
                res.error.code = 404;
                res.error.message = MessageErrorConstants.DATA_NOT_FOUND;
                return res;
            }

            _context.Banners.Remove(banner);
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

    public async Task<ResponseData<MRes_Banner>> GetById(int id)
    {
        var res = new ResponseData<MRes_Banner>();
        try
        {
            if (id <= 0)
            {
                res.result = 0;
                res.error.code = 400;
                res.error.message = MessageErrorConstants.REQUEST_DATA_INVALID;
                return res;
            }

            var data = await _context.Banners
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<MRes_Banner>(_mapper.ConfigurationProvider)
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

    public async Task<ResponseData<List<MRes_Banner>>> GetListByFullParam(MReq_Banner_FullParam request)
    {
        var res = new ResponseData<List<MRes_Banner>>();
        try
        {
            request ??= new MReq_Banner_FullParam();

            var query = _context.Banners.AsNoTracking().AsQueryable();

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Placement))
            {
                var placement = request.Placement.Trim();
                query = query.Where(x => x.Placement == placement);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var search = request.SearchText.Trim();
                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    (x.Description != null && x.Description.Contains(search)));
            }

            var data = await query
                .OrderByDescending(x => x.Id)
                .ProjectTo<MRes_Banner>(_mapper.ConfigurationProvider)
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
