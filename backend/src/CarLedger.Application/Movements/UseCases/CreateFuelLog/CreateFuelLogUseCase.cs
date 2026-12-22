using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements.UseCases.CreateFuelLog;

/// <summary>
/// Records a fuel log: its km becomes an odometer reading (no regression), and the soft warnings of KB §14 are
/// checked with the user before saving.
/// </summary>
public class CreateFuelLogUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<FuelLog> fuelLogs,
    IRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IUnitOfWork unitOfWork,
    FuelLogReader fuelLogReader,
    VehicleRules vehicleRules,
    MovementWarningRules warningRules)
{
    public async Task<Result<FuelLogOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        CreateFuelLogInput input,
        CancellationToken cancellationToken)
    {
        VehicleType? vehicleType = await vehicles.Query()
            .Where(vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId)
            .Select(vehicle => (VehicleType?)vehicle.Type)
            .FirstOrDefaultAsync(cancellationToken);
        if (vehicleType is null)
        {
            return Fail(VehicleErrors.NotFound());
        }

        DateOnly date = input.Date ?? BogotaClock.Today();
        FuelLogFields fields = new(input.Amount, input.Quantity, input.Unit, input.IsFullTank ?? true, date, input.Station);
        Error? fieldsError = fields.Validate(BogotaClock.Today());
        if (fieldsError is not null)
        {
            return Fail(fieldsError);
        }

        if (input.Km is null)
        {
            return Fail(MovementErrors.InvalidKm());
        }

        int km = input.Km.Value;
        Error? kmError = await MovementOdometer.CheckAsync(odometerReadings, vehicleId, km, date, cancellationToken);
        if (kmError is not null)
        {
            return Fail(kmError);
        }

        Result<MovementPerson?> person = await MovementPeople.ResolveAsync(
            people, assignments, actorId, vehicleId, input.PersonId, true, cancellationToken);
        if (person.Error is not null)
        {
            return Fail(person.Error);
        }

        FuelLog fuelLog = new() { VehicleId = vehicleId, Km = km, PersonId = person.Value?.Id };
        fields.CopyTo(fuelLog);

        List<FuelLogPoint> points = await fuelLogReader.PointsAsync(vehicleId, cancellationToken);
        points.Add(new FuelLogPoint(fuelLog.Id, km, fuelLog.Quantity, fuelLog.Unit, fuelLog.IsFullTank));
        Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach(points);
        decimal? newKmPerUnit = kmPerUnit.TryGetValue(fuelLog.Id, out decimal value) ? value : null;

        VehicleGroup group = vehicleRules.Types.First(type => type.Code == vehicleType.Value).Group;
        List<MovementWarning> warnings = BuildFuelLogWarnings.For(
            fuelLog.Amount, fuelLog.Quantity, fuelLog.Unit, newKmPerUnit, group, warningRules);
        bool needsConfirmation = warnings.Count > 0 && !input.AcceptWarnings;
        if (needsConfirmation)
        {
            return Fail(MovementErrors.NeedsConfirmation(warnings));
        }

        fuelLogs.Add(fuelLog);
        MovementOdometer.AddReading(odometerReadings, vehicleId, km, date, OdometerSource.FuelLog);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        FuelLogOutput output = await fuelLogReader.ReadAsync(vehicleId, fuelLog.Id, cancellationToken);

        return Result<FuelLogOutput>.Success(output);
    }

    private static Result<FuelLogOutput> Fail(Error error)
    {
        return Result<FuelLogOutput>.Failure(error);
    }
}
