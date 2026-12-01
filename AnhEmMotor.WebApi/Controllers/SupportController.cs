using Application.ApiContracts.Client.Support;
using Application.Features.Client.Support;
using Application.Features.Contacts.Queries.GetMyFeedbacks;
using Application.Interfaces.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1.Client;

[ApiController]
[Route("[controller]/[action]")]
public class SupportController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserContext _currentUserContext;

    public SupportController(IMediator mediator, ICurrentUserContext currentUserContext)
    {
        _mediator = mediator;
        _currentUserContext = currentUserContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetFaqs([FromQuery] string search)
    {
        var result = await _mediator.Send(new GetFaqsQuery(search));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> RequestCallback([FromBody] CallbackRequest request)
    {
        var result = await _mediator.Send(new RequestCallbackCommand(request));
        return result ? Ok() : BadRequest();
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackRequest request)
    {
        var result = await _mediator.Send(new SubmitFeedbackCommand(request));
        return result ? Ok() : BadRequest();
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetMyFeedbacks()
    {
        var result = await _mediator.Send(new GetMyFeedbacksQuery(_currentUserContext.GetUserId()));
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
