using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.GetVehicleHistory;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// Everything that came in and went out with a vehicle, newest first.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/history")]
public class VehicleHistoryController(GetVehicleHistoryUseCase getHistory) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> Get(
        Guid vehicleId,
        [FromQuery] HistoryFilter type = HistoryFilter.All,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = GetVehicleHistoryUseCase.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        GetVehicleHistoryInput input = new(type, page, pageSize);
        Result<HistoryOutput> result = await getHistory.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);

        return FromResult(result);
    }
}
