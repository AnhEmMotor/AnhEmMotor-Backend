using Application.Models.Request;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[RequiresAnyPermissions(Permissions.Admin.DashboardManagement.View,Permissions.Accountant.DashboardManagement.View,Permissions.Factory.DashboardManagement.View)]
public class ConversionToolController : ControllerBase
{
    private readonly IS_ConversionTool _s_ConversionTool;

    public ConversionToolController(IS_ConversionTool conversionToolService)
    {
        _s_ConversionTool = conversionToolService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromQuery] MReq_ConversionTool request)
    {
        var res = await _s_ConversionTool.Create(request);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromQuery] MReq_ConversionTool request)
    {
        var res = await _s_ConversionTool.Update(request);
        return Ok(res);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] int id)
    {
        var res = await _s_ConversionTool.Delete(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var res = await _s_ConversionTool.GetById(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_ConversionTool_FullParam request)
    {
        var res = await _s_ConversionTool.GetListByFullParam(request);
        return Ok(res);
    }
}
