using CarLedger.Application.Dashboard;
using CarLedger.Application.Dashboard.UseCases.ListUpcoming;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Dashboard;

/// <summary>
/// Pendientes: everything due, most urgent first; only Vencido and Por vencer unless asked (D-32).
/// </summary>
[Route("api/upcoming")]
public class UpcomingController(ListUpcomingUseCase listUpcoming) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? status,
        [FromQuery] string? kind,
        [FromQuery] Guid? vehicleId,
        CancellationToken cancellationToken)
    {
        ListUpcomingInput input = new(status, kind, vehicleId);

        Result<UpcomingOutput> result = await listUpcoming.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return FromResult(result);
    }
}
