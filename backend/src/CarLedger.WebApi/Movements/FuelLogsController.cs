using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.CreateFuelLog;
using CarLedger.Application.Movements.UseCases.DeleteFuelLog;
using CarLedger.Application.Movements.UseCases.UpdateFuelLog;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// Fuel logs of a vehicle. They are listed in the vehicle's history.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/fuel-logs")]
public class FuelLogsController(
    CreateFuelLogUseCase createFuelLog,
    UpdateFuelLogUseCase updateFuelLog,
    DeleteFuelLogUseCase deleteFuelLog) : ApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(Guid vehicleId, CreateFuelLogInput input, CancellationToken cancellationToken)
    {
        Result<FuelLogOutput> result = await createFuelLog.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{fuelLogId:guid}")]
    public async Task<IActionResult> Update(Guid vehicleId, Guid fuelLogId, UpdateFuelLogInput input, CancellationToken cancellationToken)
    {
        Result<FuelLogOutput> result = await updateFuelLog.ExecuteAsync(CurrentUserId, vehicleId, fuelLogId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpDelete("{fuelLogId:guid}")]
    public async Task<IActionResult> Delete(Guid vehicleId, Guid fuelLogId, CancellationToken cancellationToken)
    {
        Result result = await deleteFuelLog.ExecuteAsync(CurrentUserId, vehicleId, fuelLogId, cancellationToken);

        return FromResult(result);
    }
}
