using CarLedger.WebServices.Application.Dashboard.UseCases.GetDashboard;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Dashboard;

/// <summary>Home dashboard numbers computed by the server (design section 6.6).</summary>
[ApiController]
[Authorize]
[Route("api/v1/dashboard")]
public sealed class DashboardController(
    IGetDashboardUseCase getDashboard,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Totals, per-vehicle rows, category split and comparison for a month or a year.</summary>
    /// <param name="vehicleId">Optional vehicle scope; omit for all vehicles.</param>
    /// <param name="period"><c>month</c> (default) or <c>year</c>.</param>
    /// <param name="year">Defaults to the current year.</param>
    /// <param name="month">1-12; defaults to the current month.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(
        [FromQuery] Guid? vehicleId,
        [FromQuery] string? period,
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await getDashboard.ExecuteAsync(
            new GetDashboardInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = vehicleId,
                Period = period,
                Year = year,
                Month = month
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!));
    }
}