using CarLedger.Application.Maintenance;
using CarLedger.Application.Maintenance.UseCases.SearchWorkshops;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Maintenance;

/// <summary>
/// The account's workshops, for the autocomplete. They are created when a maintenance names a new one.
/// </summary>
[Route("api/workshops")]
public class WorkshopsController(SearchWorkshopsUseCase searchWorkshops) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? query, CancellationToken cancellationToken)
    {
        IReadOnlyList<WorkshopOutput> workshops = await searchWorkshops.ExecuteAsync(CurrentUserId, query, cancellationToken);

        return Ok(workshops);
    }
}
