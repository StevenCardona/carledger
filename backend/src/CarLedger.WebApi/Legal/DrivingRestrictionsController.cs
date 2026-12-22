using CarLedger.Application.Legal.UseCases.GetDrivingRestriction;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Legal;

/// <summary>
/// Pico y placa of a vehicle, only with a verified rule in force.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/restrictions")]
public class DrivingRestrictionsController(GetDrivingRestrictionUseCase getRestriction) : ApiController
{
    /// <summary>
    /// Whether the vehicle has pico y placa today.
    /// </summary>
    [HttpGet("today")]
    public async Task<IActionResult> Today(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<DrivingRestrictionOutput> result = await getRestriction.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }
}
