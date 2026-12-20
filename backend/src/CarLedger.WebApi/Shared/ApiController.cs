using CarLedger.Application.Shared.Results;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Shared;

/// <summary>
/// Base of every controller: turns a use case <see cref="Result"/> into an HTTP response.
/// </summary>
[ApiController]
public abstract class ApiController : ControllerBase
{
    protected IActionResult FromResult(Result result)
    {
        if (result.Error is not null)
        {
            return FromError(result.Error);
        }

        return NoContent();
    }

    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.Error is not null)
        {
            return FromError(result.Error);
        }

        return Ok(result.Value);
    }

    private ObjectResult FromError(Error error)
    {
        int statusCode = GetStatusCode(error.Type);

        ProblemDetails problem = new()
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Detail
        };
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }

    private static int GetStatusCode(ErrorType type)
    {
        switch (type)
        {
            case ErrorType.Validation:
                return StatusCodes.Status400BadRequest;
            case ErrorType.NotFound:
                return StatusCodes.Status404NotFound;
            case ErrorType.Conflict:
                return StatusCodes.Status409Conflict;
            case ErrorType.Busy:
                return StatusCodes.Status503ServiceUnavailable;
            default:
                return StatusCodes.Status500InternalServerError;
        }
    }
}
