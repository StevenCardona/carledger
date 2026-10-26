using CarLedger.WebServices.Application.Movements.UseCases.ListMovements;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Movements;

/// <summary>Unified feed of expenses, fuel fill-ups and incomes.</summary>
[ApiController]
[Authorize]
[Route("api/v1/movements")]
public sealed class MovementsController(
    IListMovementsUseCase listMovements,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Lists movements newest first with cursor pagination.</summary>
    /// <param name="vehicleId">Optional vehicle scope.</param>
    /// <param name="from">Optional start date (inclusive).</param>
    /// <param name="to">Optional end date (inclusive).</param>
    /// <param name="type"><c>all</c> (default), <c>expense</c> (excludes fuel), <c>fuel</c> or <c>income</c>.</param>
    /// <param name="limit">Default 20, max 100.</param>
    /// <param name="cursor">The <c>nextCursor</c> of the previous page.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(
        [FromQuery] Guid? vehicleId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? type,
        [FromQuery] int? limit,
        [FromQuery] string? cursor,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listMovements.ExecuteAsync(
            new ListMovementsInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = vehicleId,
                From = from,
                To = to,
                Type = type,
                Limit = limit,
                Cursor = cursor
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!));
    }
}