using Application.Models.Request;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class BannerController : ControllerBase
{
    private readonly IS_Banner _s_Banner;

    public BannerController(IS_Banner bannerService)
    {
        _s_Banner = bannerService;
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.BannerManagement.Create)]
    public async Task<IActionResult> Create([FromQuery] MReq_Banner request)
    {
        var res = await _s_Banner.Create(request);
        return Ok(res);
    }

    [HttpPut]
    [HasPermission(Permissions.Marketing.BannerManagement.Edit)]
    public async Task<IActionResult> Update([FromQuery] MReq_Banner request)
    {
        var res = await _s_Banner.Update(request);
        return Ok(res);
    }

    [HttpDelete]
    [HasPermission(Permissions.Marketing.BannerManagement.Delete)]
    public async Task<IActionResult> Delete([FromQuery] int id)
    {
        var res = await _s_Banner.Delete(id);
        return Ok(res);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.BannerManagement.View)]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var res = await _s_Banner.GetById(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_Banner_FullParam request)
    {
        var res = await _s_Banner.GetListByFullParam(request);
        return Ok(res);
    }
}
