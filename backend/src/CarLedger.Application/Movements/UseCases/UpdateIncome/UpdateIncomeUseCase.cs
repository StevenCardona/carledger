using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.UpdateIncome;

/// <summary>
/// Changes a one-off income, except its km.
/// </summary>
public class UpdateIncomeUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<Income> incomes,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IUnitOfWork unitOfWork,
    IncomeReader incomeReader)
{
    public async Task<Result<IncomeOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        Guid incomeId,
        UpdateIncomeInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        Income? income = await incomes.GetByIdAsync(incomeId, cancellationToken);
        if (income is null || income.VehicleId != vehicleId)
        {
            return Fail(MovementErrors.IncomeNotFound());
        }

        DateOnly date = input.Date ?? income.Date;
        bool isDateChangeWithKm = income.Km is not null && date != income.Date;
        if (isDateChangeWithKm)
        {
            return Fail(MovementErrors.DateLocked());
        }

        IncomeFields fields = new(input.Type, input.Amount, date, input.RentedFrom, input.RentedTo, input.Note);
        Error? fieldsError = fields.Validate(BogotaClock.Today());
        if (fieldsError is not null)
        {
            return Fail(fieldsError);
        }

        Result<MovementPerson?> person = await MovementPeople.ResolveAsync(
            people, assignments, actorId, vehicleId, input.PersonId, false, cancellationToken);
        if (person.Error is not null)
        {
            return Fail(person.Error);
        }

        fields.CopyTo(income);
        income.PersonId = person.Value?.Id;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        IncomeOutput output = await incomeReader.ReadAsync(vehicleId, incomeId, cancellationToken);

        return Result<IncomeOutput>.Success(output);
    }

    private static Result<IncomeOutput> Fail(Error error)
    {
        return Result<IncomeOutput>.Failure(error);
    }
}
