using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.AddQuotaEntry;
using CarLedger.Application.Movements.UseCases.ChangeFixedQuota;
using CarLedger.Application.Movements.UseCases.CreateFixedQuota;
using CarLedger.Application.Movements.UseCases.GetFixedQuotaPeriods;
using CarLedger.Application.Movements.UseCases.ListVehicleFixedQuotas;
using CarLedger.Application.Movements.UseCases.UpdateFixedQuota;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// Fixed quotas: what the user is paid and what they pay, configured once. Each quota is assumed paid; only
/// exceptions are recorded.
/// </summary>
[Route("api")]
public class FixedQuotasController(
    CreateFixedQuotaUseCase createQuota,
    ListVehicleFixedQuotasUseCase listQuotas,
    UpdateFixedQuotaUseCase updateQuota,
    ChangeFixedQuotaUseCase changeQuota,
    AddQuotaEntryUseCase addEntry,
    GetFixedQuotaPeriodsUseCase getPeriods) : ApiController
{
    [HttpPost("vehicles/{vehicleId:guid}/fixed-quotas")]
    public async Task<IActionResult> Create(Guid vehicleId, CreateFixedQuotaInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await createQuota.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet("vehicles/{vehicleId:guid}/fixed-quotas")]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<FixedQuotaOutput>> result = await listQuotas.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }

    [HttpPut("fixed-quotas/{quotaId:guid}")]
    public async Task<IActionResult> Update(Guid quotaId, UpdateFixedQuotaInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await updateQuota.ExecuteAsync(CurrentUserId, quotaId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost("fixed-quotas/{quotaId:guid}/pause")]
    public async Task<IActionResult> Pause(Guid quotaId, ChangeFixedQuotaInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await changeQuota.ExecuteAsync(CurrentUserId, quotaId, FixedQuotaChange.Pause, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost("fixed-quotas/{quotaId:guid}/resume")]
    public async Task<IActionResult> Resume(Guid quotaId, ChangeFixedQuotaInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await changeQuota.ExecuteAsync(CurrentUserId, quotaId, FixedQuotaChange.Resume, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost("fixed-quotas/{quotaId:guid}/amount")]
    public async Task<IActionResult> ChangeAmount(Guid quotaId, ChangeFixedQuotaInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await changeQuota.ExecuteAsync(CurrentUserId, quotaId, FixedQuotaChange.ChangeAmount, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost("fixed-quotas/{quotaId:guid}/end")]
    public async Task<IActionResult> End(Guid quotaId, ChangeFixedQuotaInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await changeQuota.ExecuteAsync(CurrentUserId, quotaId, FixedQuotaChange.End, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost("fixed-quotas/{quotaId:guid}/entries")]
    public async Task<IActionResult> AddEntry(Guid quotaId, AddQuotaEntryInput input, CancellationToken cancellationToken)
    {
        Result<FixedQuotaOutput> result = await addEntry.ExecuteAsync(CurrentUserId, quotaId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet("fixed-quotas/{quotaId:guid}/periods")]
    public async Task<IActionResult> Periods(
        Guid quotaId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        Result<FixedQuotaPeriodsOutput> result = await getPeriods.ExecuteAsync(CurrentUserId, quotaId, from, to, cancellationToken);

        return FromResult(result);
    }
}
