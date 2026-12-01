using Application.Features.Sales.Returns.Queries.GetReturnRequestDetail;
using Application.Features.Sales.Returns.Queries.GetReturnRequests;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;

namespace WebAPI.Controllers.V1.Sales;

[ApiController]
[Route("[controller]/[action]")]
public class ReturnsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReturnsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetReturnRequests(
        [FromQuery] SieveModel sieveModel,
        CancellationToken cancellationToken)
    {
        var query = new GetReturnRequestsQuery { SieveModel = sieveModel };
        var result = await _mediator.Send(query, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return BadRequest(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> GetReturnRequestDetail(int id, CancellationToken cancellationToken)
    {
        var query = new GetReturnRequestDetailQuery { Id = id };
        var result = await _mediator.Send(query, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> CreateReturnRequest(
        [FromBody] Application.Features.Sales.Returns.Commands.CreateReturnRequest.CreateReturnRequestCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return BadRequest(result.Error);
    }

    [HttpPut]
    public async Task<IActionResult> ProcessReturnRequest(
        int id,
        [FromBody] Application.Features.Sales.Returns.Commands.ProcessReturnRequest.ProcessReturnRequestCommand command,
        CancellationToken cancellationToken)
    {
        command.ReturnRequestId = id;

        var result = await _mediator.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return BadRequest(result.Error);
    }
}
