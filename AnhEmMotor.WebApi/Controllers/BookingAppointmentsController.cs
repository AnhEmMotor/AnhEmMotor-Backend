using Application.ApiContracts.BookingAppointments.Responses;
using Application.Common.Models;
using Application.Features.BookingAppointments.Commands;
using Application.Features.BookingAppointments.Queries;
using Application.Interfaces.Services;
using Domain.Constants.Permission;
using Infrastructure.Authorization.Attribute;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using WebAPI.Controllers.Base;

namespace WebAPI.Controllers.V1;

[Route("[controller]/[action]")]
public class BookingAppointmentsController(ISender sender, ICurrentUserContext currentUserContext) : ApiController
{
    [HttpGet]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.View)]
    public async Task<IActionResult> GetList([FromQuery] SieveModel sieveModel, CancellationToken cancellationToken)
    {
        var query = new GetBookingAppointmentsQuery { Sieve = sieveModel };
        var result = await sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.View)]
    public async Task<IActionResult> GetDetail(int id, CancellationToken cancellationToken)
    {
        var query = new GetBookingAppointmentDetailQuery { Id = id };
        var result = await sender.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.Create)]
    public async Task<IActionResult> Create([FromBody] CreateBookingAppointmentCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetDetail), new { id = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookingAppointmentCommand command, CancellationToken cancellationToken)
    {
        var cmd = command with { Id = id };
        var result = await sender.Send(cmd, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleResult(result);
    }

    [HttpDelete]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.Delete)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteBookingAppointmentCommand(id), cancellationToken);
        return result.IsSuccess ? NoContent() : HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.Confirm)]
    public async Task<IActionResult> Confirm(int id, [FromBody] ConfirmBookingAppointmentRequest request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserContext.GetUserId();
        var command = new ConfirmBookingAppointmentCommand(id, request.AppointmentAt, currentUserId);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleResult(result);
    }

    [HttpPost]
    [HasPermission(Permissions.Factory.BookingAppointmentManagement.Cancel)]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelBookingAppointmentRequest request, CancellationToken cancellationToken)
    {
        var command = new CancelBookingAppointmentCommand(id, request.CancelReason);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleResult(result);
    }
}

public class ConfirmBookingAppointmentRequest
{
    public DateTimeOffset? AppointmentAt { get; set; }
}

public class CancelBookingAppointmentRequest
{
    public string? CancelReason { get; set; }
}
