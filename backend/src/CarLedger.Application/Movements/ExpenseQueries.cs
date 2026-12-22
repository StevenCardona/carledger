using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

public static class ExpenseQueries
{
    /// <summary>
    /// The amounts of the vehicle's other expenses, for the outlier warning (KB §14).
    /// </summary>
    public static async Task<List<decimal>> OtherAmountsAsync(
        IReadOnlyRepository<Expense> expenses,
        Guid vehicleId,
        Guid? exceptExpenseId,
        CancellationToken cancellationToken)
    {
        List<decimal> amounts = await expenses.Query()
            .Where(expense => expense.VehicleId == vehicleId && expense.Id != exceptExpenseId)
            .Select(expense => expense.Amount)
            .ToListAsync(cancellationToken);

        return amounts;
    }
}
