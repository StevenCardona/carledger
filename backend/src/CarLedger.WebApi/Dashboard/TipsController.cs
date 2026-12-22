using CarLedger.Application.Dashboard;
using CarLedger.Application.Dashboard.UseCases.DismissTip;
using CarLedger.Application.Dashboard.UseCases.GetTip;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Dashboard;

/// <summary>
/// The one tip to show and closing it for good.
/// </summary>
[Route("api/tips")]
public class TipsController(GetTipUseCase getTip, DismissTipUseCase dismissTip) : ApiController
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        TipsOutput output = await getTip.ExecuteAsync(CurrentUserId, cancellationToken);

        return Ok(output);
    }

    [HttpPost("{key}/dismiss")]
    public async Task<IActionResult> Dismiss(string key, CancellationToken cancellationToken)
    {
        Result result = await dismissTip.ExecuteAsync(CurrentUserId, key, cancellationToken);

        return FromResult(result);
    }
}
