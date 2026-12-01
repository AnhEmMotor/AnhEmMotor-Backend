using Application.Common.Models;
using Application.Features.SalesReports.Queries.GetSalesReport;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class SalesReportsController(IMediator mediator) : ApiController
{
    [HttpGet]
    [RequiresAnyPermissions(
        Permissions.Admin.DashboardManagement.View,
        Permissions.Accountant.DashboardManagement.View,
        Permissions.Factory.DashboardManagement.View)]
    [ProducesResponseType(typeof(SalesReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetSalesReportAsync(CancellationToken cancellationToken)
    {
        var query = new GetSalesReportQuery();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
