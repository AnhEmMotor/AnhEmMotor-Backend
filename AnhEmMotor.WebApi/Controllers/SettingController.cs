using Application.Common.Attributes;
using Application.Common.Models;
using Application.Features.Settings.Commands.SetSettings;
using Application.Features.Settings.Queries.GetAllSettings;
using Application.Features.Settings.Queries.GetStoreSettings;
using Asp.Versioning;
using Domain.Constants.Permission;
using Domain.Constants.RouteNames;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class SettingController(IMediator mediator) : ApiController
{
    [HttpPut]
    [HasPermission(Permissions.Admin.SettingManagement.Edit)]
    [ProducesResponseType(typeof(Dictionary<string, string?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetSettingsAsync(
        [FromBody][ValidSettingKeys] Dictionary<string, string?> request,
        CancellationToken cancellationToken)
    {
        var command = new SetSettingsCommand() { Settings = request };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleCreated(result, Settings.GetAllSettings);
    }

    [HttpGet(Name = Settings.GetAllSettings)]
    [HasPermission(Permissions.Admin.SettingManagement.View)]
    [ProducesResponseType(typeof(Dictionary<string, long?>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllSettingsAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllSettingsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(Dictionary<string, string?>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStoreSettingsAsync(CancellationToken cancellationToken)
    {
        var query = new GetStoreSettingsQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
