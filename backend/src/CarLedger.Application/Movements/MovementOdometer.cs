using System.Globalization;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements;

/// <summary>
/// The km of a fuel log or expense becomes an odometer reading (KB §5.4). It cannot be lower than the last reading
/// on or before its date (no regression); a lower one is fixed with an odometer correction.
/// </summary>
public static class MovementOdometer
{
    public const int MaxKm = 3_000_000;

    private static readonly CultureInfo Colombia = CultureInfo.GetCultureInfo("es-CO");

    public static async Task<Error?> CheckAsync(
        IReadOnlyRepository<OdometerReading> odometerReadings,
        Guid vehicleId,
        int km,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        bool isValidKm = km is >= 0 and <= MaxKm;
        if (!isValidKm)
        {
            return MovementErrors.InvalidKm();
        }

        int? lastKm = await OdometerQueries.LastKmOnOrBeforeAsync(odometerReadings, vehicleId, date, cancellationToken);
        bool isRegression = lastKm is not null && km < lastKm;
        if (isRegression)
        {
            string last = lastKm!.Value.ToString("N0", Colombia);
            Error regression = Error.Validation(
                "odometer.regression",
                $"El kilometraje no puede ser menor a {last} km, el último que registraste.",
                new { field = "km", lastKm });

            return regression;
        }

        return null;
    }

    public static void AddReading(IRepository<OdometerReading> odometerReadings, Guid vehicleId, int km, DateOnly date, OdometerSource source)
    {
        OdometerReading reading = new()
        {
            VehicleId = vehicleId,
            Km = km,
            ReadingDate = date,
            Source = source
        };

        odometerReadings.Add(reading);
    }
}
