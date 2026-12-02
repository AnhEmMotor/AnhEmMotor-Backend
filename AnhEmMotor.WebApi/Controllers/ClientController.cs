using Application.ApiContracts.Client.Auth;
using Application.ApiContracts.Client.Catalog;
using Application.ApiContracts.Client.Profile;
using Application.ApiContracts.Product.Requests;
using Application.Common.Models;
using Application.Features.Client.Auth;
using Application.Features.Client.Catalog;
using Application.Features.Client.Invoices;
using Application.Features.Client.Outputs.Queries.GetPersonalOutputs;
using Application.Features.Client.Profile;
using Application.Features.Client.Repairs.Queries.GetPersonalRepairs;
using Application.Features.Client.Vouchers.Queries.GetPersonalVouchers;
using Application.Features.Products.Commands.TrackProductView;
using Application.Features.Products.Queries.GetPersonalizedRecommendations;
using Application.Features.Products.Queries.GetProductAttributeLabels;
using Application.Features.Products.Queries.GetProductsList;
using Application.Features.Products.Queries.GetProductStoreDetailBySlug;
using Application.Features.Products.Queries.GetSitemapSlugs;
using Application.Interfaces.Repositories.SalesContract;
using Application.Interfaces.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebAPI.Attributes;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers;

[Route("[controller]/[action]")]
[Authorize]
public class ClientController(IMediator mediator, ICurrentUserContext currentUserContext, ISalesContractReadRepository salesContractReadRepository) : ApiController
{
    [HttpPost]
    [HttpPost("/ClientAuth/LoginPhone")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginPhone([FromBody] LoginPhoneRequest request)
    {
        var result = await mediator.Send(new LoginPhoneCommand(request.PhoneNumber));
        return result ? Ok(new { message = "OTP sent successfully" }) : BadRequest("Failed to send OTP");
    }

    [HttpPost]
    [HttpPost("/ClientAuth/VerifyOtp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        var result = await mediator.Send(new VerifyOtpCommand(request.PhoneNumber, request.OtpCode));
        return result != null ? Ok(result) : BadRequest("Invalid OTP");
    }

    [HttpGet]
    [HttpGet("/Profile/GetProfile")]
    public async Task<IActionResult> GetProfile()
    {
        var result = await mediator.Send(new GetProfileQuery());
        return Ok(result);
    }

    [HttpPut]
    [HttpPut("/Profile/UpdateProfile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var result = await mediator.Send(new UpdateProfileCommand(request));
        return result ? Ok() : BadRequest();
    }

    [HttpGet]
    [HttpGet("/ClientVoucher/GetPersonalVouchers")]
    public async Task<IActionResult> GetPersonalVouchers(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await mediator.Send(new GetPersonalVouchersQuery(userId), cancellationToken);
        return Ok(new { value = result });
    }

    [HttpGet]
    [HttpGet("/ClientOutput/GetPersonalOutputs")]
    public async Task<IActionResult> GetPersonalOutputs([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var result = await mediator.Send(
            new GetPersonalOutputsQuery { CurrentUserId = currentUserId, SieveModel = sieveModel },
            cancellationToken);
        return Ok(Result<object>.Success(result));
    }

    [HttpGet]
    [HttpGet("/ClientRepair/GetPersonalRepairs")]
    public async Task<IActionResult> GetPersonalRepairs([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var result = await mediator.Send(
            new GetPersonalRepairsQuery { CurrentUserId = currentUserId, SieveModel = sieveModel },
            cancellationToken);
        return Ok(Result<object>.Success(result));
    }

    [HttpGet]
    [HttpGet("/ClientFinanceContract/GetMyFinanceContracts")]
    public async Task<IActionResult> GetMyFinanceContracts(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
        {
            return BadRequest(new { message = "Invalid user identifier" });
        }

        var contracts = await salesContractReadRepository.GetByCustomerIdAsync(userId, cancellationToken);
        var result = contracts.Select(c => new
        {
            c.Id,
            c.ContractNumber,
            c.CustomerFullName,
            c.CustomerPhone,
            c.VehicleModel,
            c.VehicleVersion,
            c.VehicleColor,
            c.FrameNumber,
            c.EngineNumber,
            c.ActualSalePrice,
            c.DepositAmount,
            c.RemainingAmount,
            c.WarrantyPeriod,
            c.WarrantyScope,
            c.Status,
            c.ShowroomName,
            c.ShowroomAddress,
            c.ShowroomRepresentative,
            SignedDate = c.SignedDate.HasValue ? c.SignedDate.Value.ToString("dd/MM/yyyy") : null,
            FinalPaymentDeadline = c.FinalPaymentDeadline.HasValue ? c.FinalPaymentDeadline.Value.ToString("dd/MM/yyyy") : null,
        }).ToList();

        return Ok(result);
    }

    [HttpGet]
    [HttpGet("/Invoice/GetMyInvoices")]
    public async Task<IActionResult> GetMyInvoices(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == Guid.Empty)
        {
            return BadRequest(new { message = "Invalid user identifier" });
        }

        var result = await mediator.Send(new GetMyInvoicesQuery(userId), cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    [HttpGet("/Invoice/GetInvoiceDetail")]
    public async Task<IActionResult> GetInvoiceDetail(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetInvoiceDetailQuery(id), cancellationToken);
        return result != null ? Ok(result) : NotFound();
    }

    [HttpGet]
    [HttpGet("/Catalog/GetProducts")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProducts([FromQuery] string? search, [FromQuery] int? categoryId)
    {
        var result = await mediator.Send(new GetProductsQuery(search, categoryId));
        return Ok(result);
    }

    [HttpGet]
    [HttpGet("/Catalog/GetProductDetail")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductDetail(int id)
    {
        var result = await mediator.Send(new GetProductDetailQuery(id));
        return result != null ? Ok(result) : NotFound();
    }

    [HttpPost]
    [HttpPost("/Catalog/RequestConsultation")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestConsultation([FromBody] ConsultationRequest request)
    {
        var result = await mediator.Send(new RequestConsultationCommand(request));
        return result ? Ok() : BadRequest();
    }

    [HttpGet("/Product/GetSitemapSlugs")]
    [AllowAnonymous]
    [LocalhostOnly]
    public async Task<IActionResult> GetSitemapSlugs(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSitemapSlugsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/Product/GetProducts")]
    [AllowAnonymous]
    public async Task<IActionResult> GetStoreProducts([FromQuery] GetProductsRequest request, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, CancellationToken cancellationToken)
    {
        var query = GetProductsListQuery.FromRequest(request, minPrice, maxPrice);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/Product/GetRecommendations")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRecommendations([FromQuery] int pageSize, [FromQuery] string? visitorKey, CancellationToken cancellationToken)
    {
        var query = new GetPersonalizedRecommendationsQuery(pageSize <= 0 ? 4 : pageSize, visitorKey);
        var result = await mediator.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost("/Product/TrackView")]
    [AllowAnonymous]
    public async Task<IActionResult> TrackView(int id, [FromBody] TrackProductViewRequest request, CancellationToken cancellationToken)
    {
        var command = new TrackProductViewCommand(id, request.DwellTimeMs, request.VisitorKey, request.VariantId, request.VariantColorId);
        var result = await mediator.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/Product/GetProductDetailBySlug")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductDetailBySlug(string slug, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductStoreDetailBySlugQuery(slug), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("/Product/GetAttributeLabels")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAttributeLabels(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductAttributeLabelsQuery(), cancellationToken);
        return HandleResult(result);
    }

    private Guid GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
            User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ??
            User.FindFirst("sub")?.Value ??
            User.Identity?.Name ??
            string.Empty;
        return Guid.TryParse(userIdStr, out var userId) ? userId : Guid.Empty;
    }
}
