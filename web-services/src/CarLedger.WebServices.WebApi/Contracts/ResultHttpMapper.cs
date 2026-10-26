using CarLedger.WebServices.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Contracts;

public static class ResultHttpMapper
{
    public static IActionResult ToActionResult<T>(Result<T> result)
    {
        var statusCode = MapStatusCode(result.Status);
        var response = ApiResponse.From(result.Data, result.Messages, statusCode);
        return new ObjectResult(response) { StatusCode = statusCode };
    }

    public static int MapStatusCode(ResultStatus status) =>
        status switch
        {
            ResultStatus.Success => StatusCodes.Status200OK,
            ResultStatus.ValidationError => StatusCodes.Status400BadRequest,
            ResultStatus.Unauthorized => StatusCodes.Status401Unauthorized,
            ResultStatus.Forbidden => StatusCodes.Status403Forbidden,
            ResultStatus.NotFound => StatusCodes.Status404NotFound,
            ResultStatus.Conflict => StatusCodes.Status409Conflict,
            ResultStatus.TooManyRequests => StatusCodes.Status429TooManyRequests,
            ResultStatus.UnprocessableEntity => StatusCodes.Status422UnprocessableEntity,
            ResultStatus.Error => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };
}
