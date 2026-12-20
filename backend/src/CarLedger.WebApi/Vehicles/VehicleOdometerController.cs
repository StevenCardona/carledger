using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.UseCases.AddOdometerReading;
using CarLedger.Application.Vehicles.UseCases.ListOdometerReadings;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Vehicles;

/// <summary>
/// The kilometre readings of a vehicle. A reading is only added, never edited.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/odometer")]
public class VehicleOdometerController(
    AddOdometerReadingUseCase addReading,
    ListOdometerReadingsUseCase listReadings) : ApiController
{
    [HttpPost]
    public async Task<IActionResult> Add(Guid vehicleId, AddOdometerReadingInput input, CancellationToken cancellationToken)
    {
        Result<OdometerReadingOutput> result = await addReading.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        Guid vehicleId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        Result<PagedOutput<OdometerReadingOutput>> result = await listReadings.ExecuteAsync(CurrentUserId, vehicleId, page, pageSize, cancellationToken);

        return FromResult(result);
    }
}
