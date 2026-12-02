using Application.ApiContracts.Vehicle.Responses;
using Application.Common.Models;
using Application.Features.Vehicles.Commands.CreateVehicle;
using Application.Features.Vehicles.Commands.TransferOwnership;
using Application.Features.Vehicles.Commands.UpdateLicensePlate;
using Application.Features.Vehicles.Queries.GetVehiclePortfolio;
using Application.Features.Vehicles.Queries.GetVehicles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class VehicleController(IMediator mediator) : ApiController
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Ok(new VehicleResponse { Id = id });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVehiclesQuery { SieveModel = sieveModel }, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateVehicleCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return HandleCreated(result);
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> UpdateLicensePlate(int id, [FromBody] UpdateLicensePlateCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> TransferOwnership(int id, [FromBody] TransferOwnershipCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetPortfolio([FromQuery] string query, [FromQuery] string queryType, [FromQuery] int page = 1, [FromQuery] int pageSize = 5, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetVehiclePortfolioQuery(query ?? string.Empty, queryType ?? "auto", page, pageSize), cancellationToken);
        return HandleResult(result);
    }
}
