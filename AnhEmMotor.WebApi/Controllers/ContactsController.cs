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
using Domain.Constants.Permission;
using Domain.Enums;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class ContactsController(ISender sender) : ApiController
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create(CreateContactCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateSupportRequest(CreateSupportRequestCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetSupportRequestTracking(int id, [FromQuery] Guid token, CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new GetSupportRequestTrackingQuery(id, token), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> RateSupportEmployee(int id, CustomerSupportRatingRequest request, CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new RateSupportEmployeeCommand(id, request), cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetContactsQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateFeedback(CreateFeedbackCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateJobApplication(CreateJobApplicationCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadCv(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is empty.");
        }
        var command = new UploadCvCommand { FileContent = file.OpenReadStream(), FileName = file.FileName };
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetPaginated([FromQuery] string? contactType, [FromQuery] short? status, [FromQuery] Guid? assignedUserId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        string? statusText = null;
        if (status.HasValue)
        {
            statusText = EN_Contact_StatusExtensions.ToDbStatus(status.Value);
            if (statusText is null)
            {
                return HandleResult(Application.Common.Models.Result.Failure(Application.Common.Models.Error.BadRequest($"Trạng thái '{status.Value}' không hợp lệ.", "status")));
            }
        }
        var query = new GetPaginatedContactsQuery(contactType, statusText, assignedUserId, page, pageSize);
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> UpdateStatus([FromQuery] int id, [FromQuery] string contactType, [FromQuery] short status, CancellationToken cancellationToken)
    {
        var statusText = EN_Contact_StatusExtensions.ToDbStatus(status);
        if (statusText is null)
        {
            return HandleResult(Application.Common.Models.Result.Failure(Application.Common.Models.Error.BadRequest($"Trạng thái '{status}' không hợp lệ.", "status")));
        }
        var command = new UpdateContactStatusCommand(contactType, id, new UpdateContactStatusRequest { Status = statusText });
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [HasPermission(Permissions.Marketing.ContactManagement.Edit)]
    public async Task<IActionResult> Assign(int id, AssignSupportRequestCommand command, CancellationToken cancellationToken)
    {
        var cmd = command with { SupportRequestId = id };
        var result = await sender.Send(cmd, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Marketing.ContactManagement.Edit)]
    public async Task<IActionResult> GetAssignableUsers(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAssignableUsersQuery(), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Marketing.ContactManagement.Edit)]
    public async Task<IActionResult> RateSupportCustomer(int id, SupportRatingRequest request, CancellationToken cancellationToken)
    {
        var result = await sender
            .Send(new RateSupportCustomerCommand(id, request), cancellationToken);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Reply(CreateContactReplyCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> UpdateInternalNote(UpdateInternalNoteCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}
