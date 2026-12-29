using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using API_Transport_Management.Models.Response;
using API_Transport_Management.WebApi.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers;

/// <summary>Quản lý cấu hình doanh nghiệp đang đăng nhập; phản hồi không chứa mật khẩu.</summary>
[ApiController]
[Route("[controller]/[action]")]
[Authorize]
public class SupplierConfigController : ControllerBase
{
    private readonly IS_SupplierConfig _s_SupplierConfig;

    public SupplierConfigController(IS_SupplierConfig supplierConfig)
    {
        _s_SupplierConfig = supplierConfig;
    }

    [HttpPost]
    public async Task<IActionResult> Create(MReq_SupplierConfig request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_SupplierConfig>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_SupplierConfig.Create(request);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update(MReq_SupplierConfig request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_SupplierConfig>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_SupplierConfig.Update(request);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate(MReq_SupplierConfig request)
    {
        if (!ModelState.IsValid)
            return Ok(new ResponseData<MRes_SupplierConfig>(0, 400, DataAnnotationExtensionMethod.GetErrorMessage(ModelState)));
        var res = await _s_SupplierConfig.CreateOrUpdate(request);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateStatus(int id, short status, int updatedBy)
    {
        var res = await _s_SupplierConfig.UpdateStatus(id, status, updatedBy);
        return Ok(res);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id, int updatedBy)
    {
        var res = await _s_SupplierConfig.UpdateStatus(id, -1, updatedBy);
        return Ok(res);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteHard(int id)
    {
        var res = await _s_SupplierConfig.Delete(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await _s_SupplierConfig.GetById(id);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetBySupplierId(int supplierId)
    {
        var res = await _s_SupplierConfig.GetBySupplierId(supplierId);
        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetListByStatus(short status)
    {
        var res = await _s_SupplierConfig.GetListByStatus(status);
        return Ok(res);
    }
}
