using Application.ApiContracts.Contacts.Requests;
using Application.ApiContracts.Contacts.Responses;
using Application.Common.Models;
using Application.Features.Contacts.Commands.AssignSupportRequest;
using Application.Features.Contacts.Commands.CreateContact;
using Application.Features.Contacts.Commands.CreateContactReply;
using Application.Features.Contacts.Commands.CreateFeedback;
using Application.Features.Contacts.Commands.CreateJobApplication;
using Application.Features.Contacts.Commands.CreateSupportRequest;
using Application.Features.Contacts.Commands.RateSupportCustomer;
using Application.Features.Contacts.Commands.RateSupportEmployee;
using Application.Features.Contacts.Commands.UpdateContactStatus;
using Application.Features.Contacts.Commands.UpdateInternalNote;
using Application.Features.Contacts.Commands.UploadCv;
using Application.Features.Contacts.Queries.GetAssignableUsers;
using Application.Features.Contacts.Queries.GetContacts;
using Application.Features.Contacts.Queries.GetPaginatedContacts;
using Application.Features.Contacts.Queries.GetSupportRequestTracking;
using Asp.Versioning;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[ApiVersion("1.0")]
[Route("[controller]/[action]")]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
public class ContactsController(ISender sender) : ApiController
{
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync(CreateContactCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<CreateSupportRequestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSupportRequestAsync(
        CreateSupportRequestCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SupportRequestTrackingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSupportRequestTrackingAsync(
        int id,
        [FromQuery] Guid token,
        CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new GetSupportRequestTrackingQuery(id, token), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RateSupportEmployeeAsync(
        int id,
        CustomerSupportRatingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new RateSupportEmployeeCommand(id, request), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetContactsQuery(), cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFeedbackAsync(
        CreateFeedbackCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<JobApplicationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateJobApplicationAsync(
        CreateJobApplicationCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadCvAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is empty.");
        }
        var command = new UploadCvCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetPaginatedAsync(
        [FromQuery] string? contactType,
        [FromQuery] string? status,
        [FromQuery] Guid? assignedUserId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPaginatedContactsQuery(contactType, status, assignedUserId, page, pageSize);
        var result = await sender.Send(query, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPatch]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStatusAsync(
        int id,
        [FromQuery] string contactType,
        UpdateContactStatusRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateContactStatusCommand(contactType, id, request);
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(true);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Marketing.ContactManagement.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignAsync(
        int id,
        AssignSupportRequestCommand command,
        CancellationToken cancellationToken)
    {
        var cmd = command with { SupportRequestId = id };
        var result = await sender.Send(cmd, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.ContactManagement.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAssignableUsersAsync(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAssignableUsersQuery(), cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.ContactManagement.Edit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RateSupportCustomerAsync(
        int id,
        SupportRatingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new RateSupportCustomerCommand(id, request), cancellationToken)
            .ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReplyAsync(CreateContactReplyCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }

    [HttpPatch]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateInternalNoteAsync(
        UpdateInternalNoteCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken).ConfigureAwait(false);
        return HandleResult(result);
    }
}
