using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Transport_Management.WebApi.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[Authorize]
public class IntegrationOutboxController : ControllerBase
{
    private readonly IS_IntegrationOutbox _s_IntegrationOutbox;

    public IntegrationOutboxController(IS_IntegrationOutbox service)
    {
        _s_IntegrationOutbox = service;
    }

    [HttpPost]
    public async Task<IActionResult> SendPending([FromQuery] MReq_IntegrationOutbox_SendPending request)
    {
        var res = await _s_IntegrationOutbox.SendPending(request, HttpContext.RequestAborted);

        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetById([FromQuery] long id, [FromQuery] int supplierId)
    {
        var res = await _s_IntegrationOutbox.GetById(id, supplierId);

        return Ok(res);
    }

    [HttpGet]
    public async Task<IActionResult> GetListByFullParam([FromQuery] MReq_IntegrationOutbox_FullParam request)
    {
        var res = await _s_IntegrationOutbox.GetListByFullParam(request);

        return Ok(res);
    }
}
