using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.DeleteExpense;

/// <summary>
/// Deletes an expense (soft delete). A document payment (BC-07) cannot be deleted here; an odometer reading it
/// created stays.
/// </summary>
public class DeleteExpenseUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<Expense> expenses,
    IUnitOfWork unitOfWork)
{
    public async Task<Result> ExecuteAsync(Guid actorId, Guid vehicleId, Guid expenseId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result.Failure(VehicleErrors.NotFound());
        }

        Expense? expense = await expenses.GetByIdAsync(expenseId, cancellationToken);
        if (expense is null || expense.VehicleId != vehicleId)
        {
            return Result.Failure(MovementErrors.ExpenseNotFound());
        }

        if (expense.RuleId is not null)
        {
            return Result.Failure(MovementErrors.FromDocument());
        }

        expenses.Remove(expense);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
