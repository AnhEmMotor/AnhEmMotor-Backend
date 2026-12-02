using Application.ApiContracts.DepositSetting.Requests;
using Application.Common.Attributes;
using Application.Common.Models;
using Application.Features.DepositSettings.Commands;
using Application.Features.DepositSettings.Queries;
using Application.Features.Settings.Commands.SetSettings;
using Application.Features.Settings.Queries.GetAllSettings;
using Application.Features.Settings.Queries.GetStoreSettings;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class SettingController(IMediator mediator) : ApiController
{
    [HttpPut]
    [HasPermission(Permissions.Admin.SettingManagement.Edit)]
    public async Task<IActionResult> SetSettings([FromBody][ValidSettingKeys] Dictionary<string, string?> request, CancellationToken cancellationToken)
    {
        var command = new SetSettingsCommand() { Settings = request };
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result, Settings.GetAllSettings);
    }

    [HttpGet(Name = Settings.GetAllSettings)]
    [HasPermission(Permissions.Admin.SettingManagement.View)]
    public async Task<IActionResult> GetAllSettings(CancellationToken cancellationToken)
    {
        var query = new GetAllSettingsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetStoreSettings(CancellationToken cancellationToken)
    {
        var query = new GetStoreSettingsQuery();
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/DepositSetting/GetSettings")]
    public async Task<IActionResult> GetDepositSettings()
    {
        var result = await mediator.Send(new GetDepositSettingsQuery());
        return Ok(result);
    }

    [HttpGet("/DepositSetting/GetHistory")]
    public async Task<IActionResult> GetDepositHistory()
    {
        var result = await mediator.Send(new GetDepositSettingsHistoryQuery());
        return Ok(result);
    }

    [HttpPut("/DepositSetting/UpdateSettings")]
    public async Task<IActionResult> UpdateDepositSettings([FromBody] UpdateDepositSettingRequest request)
    {
        await mediator.Send(new UpdateDepositSettingCommand(request));
        return Ok();
    }
}
