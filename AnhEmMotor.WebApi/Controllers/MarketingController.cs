using Application.Features.Marketing.Queries.GetVisitorTracking;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[Authorize]
public class MarketingController(ISender sender) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> GetVisitorTracking([FromQuery] int take = 100, CancellationToken cancellationToken = default)
    {
        var query = new GetVisitorTrackingQuery(take);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductViewHistory([FromQuery] Application.Features.Marketing.Queries.GetProductViewHistory.GetProductViewHistoryQuery query, CancellationToken cancellationToken)
    {
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
