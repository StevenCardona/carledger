using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.AddOdometerReading;

/// <summary>
/// Adds a kilometre reading. Readings are only added, never edited (KB §4.5); a lower one than the last is
/// rejected unless it is an explicit correction with its reason, which is saved and flagged.
/// </summary>
public class AddOdometerReadingUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<OdometerReading> odometerReadings,
    IUnitOfWork unitOfWork)
{
    private const int MaxKm = 3_000_000;
    private const int MaxReasonLength = 300;

    public async Task<Result<OdometerReadingOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        AddOdometerReadingInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        bool isValidKm = input.Km is >= 0 and <= MaxKm;
        if (!isValidKm)
        {
            return Fail(Error.Validation("vehicle.invalid_km", "Escribe los kilómetros que marca el tablero hoy."));
        }

        DateOnly today = BogotaClock.Today();
        DateOnly readingDate = input.ReadingDate ?? today;
        if (readingDate > today)
        {
            return Fail(Error.Validation("odometer.invalid_date", "La fecha de la lectura no puede ser futura."));
        }

        string? reason = CleanReason(input.Reason);
        if (input.IsCorrection && reason is null)
        {
            return Fail(Error.Validation("odometer.reason_required", "Cuéntanos por qué corriges el kilometraje (por ejemplo, cambiaste el tablero)."));
        }

        if (reason is not null && reason.Length > MaxReasonLength)
        {
            return Fail(Error.Validation("odometer.reason_too_long", "El motivo es muy largo. Resúmelo en 300 caracteres o menos."));
        }

        int? lastKm = await OdometerQueries.LastKmAsync(odometerReadings, vehicleId, cancellationToken);
        bool isRegression = lastKm is not null && input.Km < lastKm;
        if (isRegression && !input.IsCorrection)
        {
            return Fail(Error.Validation(
                "odometer.regression",
                "El kilometraje no puede ser menor que el último registrado. Si cambiaste el tablero, marca que es una corrección."));
        }

        OdometerReading reading = new()
        {
            VehicleId = vehicleId,
            Km = input.Km!.Value,
            ReadingDate = readingDate,
            Source = OdometerSource.Manual,
            IsCorrection = input.IsCorrection,
            Reason = input.IsCorrection ? reason : null
        };

        odometerReadings.Add(reading);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        OdometerReadingOutput output = new(reading.Id, reading.Km, reading.ReadingDate, reading.Source, reading.IsCorrection, reading.Reason);

        return Result<OdometerReadingOutput>.Success(output);
    }

    private static string? CleanReason(string? reason)
    {
        string trimmed = reason?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }

    private static Result<OdometerReadingOutput> Fail(Error error)
    {
        return Result<OdometerReadingOutput>.Failure(error);
    }
}
