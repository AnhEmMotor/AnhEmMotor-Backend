using Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.RateLimiting;

namespace WebAPI.Controllers.Base;

[ApiController]
[EnableRateLimiting("auth_api")]
[Route("[controller]/[action]")]
public abstract class ApiController : ControllerBase
{
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return NoContent();
        return MapErrorsToResponse(result);
    }

    protected IActionResult HandleCreated<T>(Result<T> result, string actionName, object? routeValues = null)
    {
        if (result.IsSuccess)
        {
            return CreatedAtRoute(actionName, routeValues, result.Value);
        }
        return MapErrorsToResponse(result);
    }

    protected IActionResult HandleCreated<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Created(string.Empty, result.Value);
        }
        return MapErrorsToResponse(result);
    }

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            if (result.Value is IStreamFileResult streamFile)
            {
                return File(streamFile.FileStream, streamFile.ContentType);
            }
            if (result.Value is Application.Common.Models.FileStreamResult byteFile)
            {
                return File(byteFile.FileContents, byteFile.ContentType, byteFile.FileName);
            }
            return Ok(result.Value);
        }
        return MapErrorsToResponse(result);
    }

    protected IActionResult HandleSseResult<T>(IAsyncEnumerable<Result<T>> stream)
    {
        return new SseResult<T>(stream);
    }

    protected IActionResult HandlePaymentRedirect<T>(
        Result<T> result,
        string method,
        Func<T?, string?> getOrderId,
        string? fallbackOrderId = null,
        Func<T?, bool>? checkCustomSuccess = null)
    {
        return new PaymentRedirectResult<T>(result, method, getOrderId, fallbackOrderId, checkCustomSuccess);
    }

    private IActionResult MapErrorsToResponse(Result result)
    {
        var error = result.Errors?.FirstOrDefault() ?? result.Error;
        if (error is null)
        {
            return StatusCode(500, ErrorResponse.CreateProductionError("Unknown error occurred."));
        }
        var errorResponse = result.Errors is not null && result.Errors.Count > 0
            ? ErrorResponse.FromErrors(result.Errors)
            : ErrorResponse.FromError(error);
        if (result.Errors is not null && result.Errors.Count > 1)
        {
            return BadRequest(errorResponse);
        }
        return error.Code switch
        {
            "NotFound" => NotFound(errorResponse),
            "Unauthorized" => Unauthorized(errorResponse),
            "Forbidden" => StatusCode(403, errorResponse),
            "Conflict" => Conflict(errorResponse),
            "ServiceUnavailable" => StatusCode(503, errorResponse),
            _ => BadRequest(errorResponse)
        };
    }
}
