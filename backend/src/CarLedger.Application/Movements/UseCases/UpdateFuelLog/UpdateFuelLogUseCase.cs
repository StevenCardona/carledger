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

namespace CarLedger.Application.Movements.UseCases.UpdateFuelLog;

/// <summary>
/// Changes a fuel log, except its km and date (they are an odometer reading), checking the soft warnings again.
/// </summary>
public class UpdateFuelLogUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<FuelLog> fuelLogs,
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
        Guid fuelLogId,
        UpdateFuelLogInput input,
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

        FuelLog? fuelLog = await fuelLogs.GetByIdAsync(fuelLogId, cancellationToken);
        if (fuelLog is null || fuelLog.VehicleId != vehicleId)
        {
            return Fail(MovementErrors.FuelLogNotFound());
        }

        DateOnly date = input.Date ?? fuelLog.Date;
        if (date != fuelLog.Date)
        {
            return Fail(MovementErrors.DateLocked());
        }

        FuelLogFields fields = new(input.Amount, input.Quantity, input.Unit, input.IsFullTank, date, input.Station);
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

        List<FuelLogPoint> points = await fuelLogReader.PointsAsync(vehicleId, cancellationToken);
        points.RemoveAll(point => point.Id == fuelLogId);
        points.Add(new FuelLogPoint(fuelLogId, fuelLog.Km, input.Quantity!.Value, input.Unit!.Value, input.IsFullTank));
        Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach(points);
        decimal? newKmPerUnit = kmPerUnit.TryGetValue(fuelLogId, out decimal value) ? value : null;

        VehicleGroup group = vehicleRules.Types.First(type => type.Code == vehicleType.Value).Group;
        List<MovementWarning> warnings = BuildFuelLogWarnings.For(
            input.Amount!.Value, input.Quantity.Value, input.Unit.Value, newKmPerUnit, group, warningRules);
        bool needsConfirmation = warnings.Count > 0 && !input.AcceptWarnings;
        if (needsConfirmation)
        {
            return Fail(MovementErrors.NeedsConfirmation(warnings));
        }

        fields.CopyTo(fuelLog);
        fuelLog.PersonId = person.Value?.Id;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        FuelLogOutput output = await fuelLogReader.ReadAsync(vehicleId, fuelLogId, cancellationToken);

        return Result<FuelLogOutput>.Success(output);
    }

    private static Result<FuelLogOutput> Fail(Error error)
    {
        return Result<FuelLogOutput>.Failure(error);
    }
}
