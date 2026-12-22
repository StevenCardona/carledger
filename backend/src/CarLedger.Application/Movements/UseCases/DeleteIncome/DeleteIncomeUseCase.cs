using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.DeleteIncome;

/// <summary>
/// Deletes a one-off income (soft delete). An odometer reading it created stays.
/// </summary>
public class DeleteIncomeUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<Income> incomes,
    IUnitOfWork unitOfWork)
{
    public async Task<Result> ExecuteAsync(Guid actorId, Guid vehicleId, Guid incomeId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result.Failure(VehicleErrors.NotFound());
        }

        Income? income = await incomes.GetByIdAsync(incomeId, cancellationToken);
        if (income is null || income.VehicleId != vehicleId)
        {
            return Result.Failure(MovementErrors.IncomeNotFound());
        }

        incomes.Remove(income);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
