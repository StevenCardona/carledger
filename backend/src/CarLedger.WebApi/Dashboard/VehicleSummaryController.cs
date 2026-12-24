using CarLedger.Application.Dashboard;
using CarLedger.Application.Dashboard.UseCases.GetVehicleSummary;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Dashboard;

/// <summary>
/// The Resumen tab of a vehicle.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/summary")]
public class VehicleSummaryController(GetVehicleSummaryUseCase getSummary) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid vehicleId, [FromQuery] string? month, CancellationToken cancellationToken)
    {
        Result<VehicleSummaryOutput> result = await getSummary.ExecuteAsync(CurrentUserId, vehicleId, month, cancellationToken);

        return FromResult(result);
    }
}
