using CarLedger.WebServices.Application.FuelLogs.UseCases.UpdateFuelLog;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.FuelLogs;

/// <summary>Fuel fill-up edits by id (ownership via the parent vehicle).</summary>
[ApiController]
[Authorize]
[Route("api/v1/fuel-logs")]
public sealed class FuelLogsController(
    IUpdateFuelLogUseCase updateFuelLog,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Updates a fuel fill-up and its linked expense (amount, date, odometer).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateFuelLogInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.FuelLogId = id;
        var result = await updateFuelLog.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.FuelLog));
    }
}