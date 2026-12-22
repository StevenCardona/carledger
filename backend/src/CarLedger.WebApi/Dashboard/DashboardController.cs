using CarLedger.Application.Dashboard;
using CarLedger.Application.Dashboard.UseCases.GetDashboardSummary;
using CarLedger.Application.Dashboard.UseCases.GetDashboardTrend;
using CarLedger.Application.Dashboard.UseCases.GetForecast;
using CarLedger.Application.Dashboard.UseCases.GetQuotaWeek;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Dashboard;

/// <summary>
/// The Inicio figures, one endpoint per group of cards that loads and refreshes together (D-35).
/// </summary>
[Route("api/dashboard")]
public class DashboardController(
    GetDashboardSummaryUseCase getSummary,
    GetDashboardTrendUseCase getTrend,
    GetQuotaWeekUseCase getQuotaWeek,
    GetForecastUseCase getForecast) : ApiController
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary([FromQuery] string? month, CancellationToken cancellationToken)
    {
        Result<DashboardSummaryOutput> result = await getSummary.ExecuteAsync(CurrentUserId, month, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("trend")]
    public async Task<IActionResult> Trend([FromQuery] int? months, [FromQuery] Guid? vehicleId, CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<TrendMonthOutput>> result = await getTrend.ExecuteAsync(CurrentUserId, months, vehicleId, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("quota-week")]
    public async Task<IActionResult> QuotaWeek(CancellationToken cancellationToken)
    {
        QuotaWeekOutput output = await getQuotaWeek.ExecuteAsync(CurrentUserId, cancellationToken);

        return Ok(output);
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> Forecast(CancellationToken cancellationToken)
    {
        ForecastOutput output = await getForecast.ExecuteAsync(CurrentUserId, cancellationToken);

        return Ok(output);
    }
}
