using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.GetPersonQuotaSummary;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// The quota figures of a person (D-35): delivered, days met, what they owe and the year so far.
/// </summary>
[Route("api/people/{personId:guid}/summary")]
public class PersonQuotaSummaryController(GetPersonQuotaSummaryUseCase getSummary) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid personId, [FromQuery] string? month, CancellationToken cancellationToken)
    {
        Result<PersonQuotaSummaryOutput> result = await getSummary.ExecuteAsync(CurrentUserId, personId, month, cancellationToken);

        return FromResult(result);
    }
}
