using API_Transport_Management.Application.Services;
using API_Transport_Management.Models.Common;
using API_Transport_Management.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace API_Transport_Management.WebApi.Controllers;

/// <summary>Inbound app connections authenticated by the shared webhook token.</summary>
[ApiController]
[Route("[controller]/[action]")]
[AllowAnonymous]
[TypeFilter(typeof(LinkedAppWebhookAuthorizationFilter))]
public class WebHookController : ControllerBase
{
    private readonly IS_LinkedAppConnect _s_LinkedAppConnect;

    public WebHookController(IS_LinkedAppConnect linkedAppConnect)
    {
        _s_LinkedAppConnect = linkedAppConnect;
    }

    [HttpPost]
    public async Task<IActionResult> CreateLinkedAppConnect(MReq_LinkedAppConnect_WebHook request)
    {
        var res = await _s_LinkedAppConnect.CreateLinkedAppConnect(Request.Headers["TokenApp"], Request.Headers["TokenAccount"], request);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> AcceptConnect(MReq_LinkedAppConnect_WebHook request)
    {
        var res = await _s_LinkedAppConnect.AcceptConnect(Request.Headers["TokenApp"], Request.Headers["TokenAccount"], request);
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> RejectConnect()
    {
        var res = await _s_LinkedAppConnect.RejectConnect(Request.Headers["TokenApp"], Request.Headers["TokenAccount"]);
        return Ok(res);
    }
}

/// <summary>Validates the inbound bearer token without exposing configured credentials.</summary>
public class LinkedAppWebhookAuthorizationFilter(IConfiguration configuration) : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var expected = configuration["TokenValidate"];
        var authorization = context.HttpContext.Request.Headers.Authorization.ToString();
        var supplied = authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? authorization[7..].Trim() : "";
        if (string.IsNullOrWhiteSpace(expected) || supplied.Length == 0 ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(supplied)))
            context.Result = new OkObjectResult(new ResponseData<object>(0, 403, "Token ứng dụng không hợp lệ"));
    }
}
