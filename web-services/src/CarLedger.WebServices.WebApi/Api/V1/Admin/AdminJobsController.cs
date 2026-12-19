using CarLedger.WebServices.Application.IncomeSchedules.UseCases.GenerateIncomeSchedules;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Admin;

/// <summary>Manual triggers for scheduled jobs, protected with X-Api-Key (no JWT admin role).</summary>
[ApiController]
[AllowAnonymous]
[ReferenceApiKey]
[Route("api/v1/admin/jobs")]
public sealed class AdminJobsController(
    IGenerateIncomeSchedulesUseCase generateIncomeSchedules) : ControllerBase
{
    /// <summary>
    /// Generates the incomes due from every active income schedule up to today (America/Bogota).
    /// Idempotent; the daily run (02:00 America/Bogota) calls the same use case.
    /// </summary>
    [HttpPost("generate-income-schedules")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GenerateIncomeSchedules(CancellationToken cancellationToken)
    {
        var result = await generateIncomeSchedules.ExecuteAsync(
            new GenerateIncomeSchedulesInput(),
            cancellationToken);
        return ResultHttpMapper.ToActionResult(result);
    }
}