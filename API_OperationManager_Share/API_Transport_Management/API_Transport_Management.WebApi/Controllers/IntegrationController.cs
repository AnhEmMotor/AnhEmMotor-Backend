using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[Authorize]
public class IntegrationController : ControllerBase
{
    private readonly IS_Integration _s_Integration;

    public IntegrationController(IS_Integration service)
    {
        _s_Integration = service;
    }

    /// <summary>Nhận toàn phiếu và mọi lần cân nguồn; Service kiểm ADM, mapping và thứ tự bản chụp.</summary>
    [HttpPost]
    public async Task<IActionResult> ReceiveWeightTickets([FromBody] MReq_Integration_Receive request)
    {
        var res = await _s_Integration.ReceiveWeightTickets(request, HttpContext.RequestAborted);
        return Ok(res);
    }

    /// <summary>Nhận lô loại mủ theo khóa nguồn, ghi đè tên/trạng thái và giữ liên kết phiếu cân.</summary>
    [HttpPost]
    public async Task<IActionResult> ReceiveTypeLatexes([FromBody] MReq_Integration_Receive request)
    {
        var res = await _s_Integration.ReceiveTypeLatexes(request, HttpContext.RequestAborted);
        return Ok(res);
    }

    /// <summary>Nhận lô đơn vị theo contract DV; Service chỉ cho ADM thao tác.</summary>
    [HttpPost]
    public async Task<IActionResult> ReceiveBusinessUnits([FromBody] MReq_Integration_Receive request)
    {
        var res = await _s_Integration.ReceiveBusinessUnits(request, HttpContext.RequestAborted);
        return Ok(res);
    }

    /// <summary>Nhận hồ sơ tạo/cập nhật Account CUS, không tự cấp quyền hoặc đơn vị.</summary>
    [HttpPost]
    public async Task<IActionResult> ReceiveAccounts([FromBody] MReq_Integration_Receive request)
    {
        var res = await _s_Integration.ReceiveAccounts(request, HttpContext.RequestAborted);
        return Ok(res);
    }

    /// <summary>Nhận lô xe, ánh xạ đơn vị/tài xế theo khóa ngoài và không tạo Outbox.</summary>
    [HttpPost]
    public async Task<IActionResult> ReceiveTransportVehicles([FromBody] MReq_Integration_Receive request)
    {
        var res = await _s_Integration.ReceiveTransportVehicles(request, HttpContext.RequestAborted);
        return Ok(res);
    }
}
