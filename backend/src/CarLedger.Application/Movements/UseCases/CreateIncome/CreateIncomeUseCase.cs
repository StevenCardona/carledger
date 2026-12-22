using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.CreateIncome;

/// <summary>
/// Records a one-off income: a km becomes an odometer reading (no regression).
/// </summary>
public class CreateIncomeUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<Income> incomes,
    IRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IUnitOfWork unitOfWork,
    IncomeReader incomeReader)
{
    public async Task<Result<IncomeOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        CreateIncomeInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        DateOnly date = input.Date ?? BogotaClock.Today();
        IncomeFields fields = new(input.Type, input.Amount, date, input.RentedFrom, input.RentedTo, input.Note);
        Error? fieldsError = fields.Validate(BogotaClock.Today());
        if (fieldsError is not null)
        {
            return Fail(fieldsError);
        }

        if (input.Km is not null)
        {
            Error? kmError = await MovementOdometer.CheckAsync(odometerReadings, vehicleId, input.Km.Value, date, cancellationToken);
            if (kmError is not null)
            {
                return Fail(kmError);
            }
        }

        bool isTakings = input.Type == IncomeType.Takings;
        Result<MovementPerson?> person = await MovementPeople.ResolveAsync(
            people, assignments, actorId, vehicleId, input.PersonId, isTakings, cancellationToken);
        if (person.Error is not null)
        {
            return Fail(person.Error);
        }

        Income income = new() { VehicleId = vehicleId, Km = input.Km, PersonId = person.Value?.Id };
        fields.CopyTo(income);
        incomes.Add(income);
        if (input.Km is not null)
        {
            MovementOdometer.AddReading(odometerReadings, vehicleId, input.Km.Value, date, OdometerSource.Income);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        IncomeOutput output = await incomeReader.ReadAsync(vehicleId, income.Id, cancellationToken);

        return Result<IncomeOutput>.Success(output);
    }

    private static Result<IncomeOutput> Fail(Error error)
    {
        return Result<IncomeOutput>.Failure(error);
    }
}
