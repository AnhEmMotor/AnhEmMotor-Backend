using Application.Models.Request;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class BrandController : ControllerBase
{
    private readonly IS_Brand _s_Brand;

    public BrandController(IS_Brand brandService)
    {
        _s_Brand = brandService;
    }

    [HttpPost]
    [HasPermission(Permissions.Warehouse.ProductManagement.Create)]
    public async Task<IActionResult> Create([FromQuery] MReq_Brand request)
    {
        var res = await _s_Brand.Create(request);
        return Ok(res);
    }

    [HttpPut]
    [HasPermission(Permissions.Warehouse.ProductManagement.Edit)]
    public async Task<IActionResult> Update([FromQuery] MReq_Brand request)
    {
        var res = await _s_Brand.Update(request);
        return Ok(res);
    }

    [HttpDelete]
    [HasPermission(Permissions.Warehouse.ProductManagement.Delete)]
    public async Task<IActionResult> Delete([FromQuery] int id)
    {
        var res = await _s_Brand.Delete(id);
        return Ok(res);
    }

    [HttpGet]
    [HasPermission(Permissions.Warehouse.ProductManagement.View)]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var res = await _s_Brand.GetById(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_Brand_FullParam request)
    {
        var res = await _s_Brand.GetListByFullParam(request);
        return Ok(res);
    }
}
