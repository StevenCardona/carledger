using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.CreateIncome;
using CarLedger.Application.Movements.UseCases.DeleteIncome;
using CarLedger.Application.Movements.UseCases.UpdateIncome;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// One-off incomes of a vehicle. They are listed in the vehicle's history.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/incomes")]
public class IncomesController(
    CreateIncomeUseCase createIncome,
    UpdateIncomeUseCase updateIncome,
    DeleteIncomeUseCase deleteIncome) : ApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(Guid vehicleId, CreateIncomeInput input, CancellationToken cancellationToken)
    {
        Result<IncomeOutput> result = await createIncome.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{incomeId:guid}")]
    public async Task<IActionResult> Update(Guid vehicleId, Guid incomeId, UpdateIncomeInput input, CancellationToken cancellationToken)
    {
        Result<IncomeOutput> result = await updateIncome.ExecuteAsync(CurrentUserId, vehicleId, incomeId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpDelete("{incomeId:guid}")]
    public async Task<IActionResult> Delete(Guid vehicleId, Guid incomeId, CancellationToken cancellationToken)
    {
        Result result = await deleteIncome.ExecuteAsync(CurrentUserId, vehicleId, incomeId, cancellationToken);

        return FromResult(result);
    }
}
