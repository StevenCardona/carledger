using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.CreateExpense;
using CarLedger.Application.Movements.UseCases.DeleteExpense;
using CarLedger.Application.Movements.UseCases.UpdateExpense;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// One-off expenses of a vehicle. They are listed in the vehicle's history.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/expenses")]
public class ExpensesController(
    CreateExpenseUseCase createExpense,
    UpdateExpenseUseCase updateExpense,
    DeleteExpenseUseCase deleteExpense) : ApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(Guid vehicleId, CreateExpenseInput input, CancellationToken cancellationToken)
    {
        Result<ExpenseOutput> result = await createExpense.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{expenseId:guid}")]
    public async Task<IActionResult> Update(Guid vehicleId, Guid expenseId, UpdateExpenseInput input, CancellationToken cancellationToken)
    {
        Result<ExpenseOutput> result = await updateExpense.ExecuteAsync(CurrentUserId, vehicleId, expenseId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpDelete("{expenseId:guid}")]
    public async Task<IActionResult> Delete(Guid vehicleId, Guid expenseId, CancellationToken cancellationToken)
    {
        Result result = await deleteExpense.ExecuteAsync(CurrentUserId, vehicleId, expenseId, cancellationToken);

        return FromResult(result);
    }
}
