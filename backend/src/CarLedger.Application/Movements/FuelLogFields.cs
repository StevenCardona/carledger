using CarLedger.Application.Shared.Results;
using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// The fields of a fuel log that are checked the same way when it is recorded and when it is edited (KB §14).
/// </summary>
public record FuelLogFields(decimal? Amount, decimal? Quantity, FuelUnit? Unit, bool IsFullTank, DateOnly Date, string? Station)
{
    public const decimal MinQuantity = 0.1m;
    public const decimal MaxQuantity = 300m;
    public const int MaxStationLength = 120;

    public Error? Validate(DateOnly today)
    {
        if (!MovementAmount.IsValid(Amount))
        {
            return MovementErrors.InvalidAmount();
        }

        bool isValidQuantity = Quantity is >= MinQuantity and <= MaxQuantity;
        if (!isValidQuantity)
        {
            return MovementErrors.InvalidQuantity();
        }

        if (Unit is null)
        {
            return MovementErrors.UnitRequired();
        }

        if (Date > today)
        {
            return MovementErrors.InvalidDate();
        }

        string? station = MovementText.Clean(Station);
        if (station is not null && station.Length > MaxStationLength)
        {
            return MovementErrors.FieldTooLong("station");
        }

        return null;
    }

    public void CopyTo(FuelLog fuelLog)
    {
        fuelLog.Amount = Amount!.Value;
        fuelLog.Quantity = Quantity!.Value;
        fuelLog.Unit = Unit!.Value;
        fuelLog.IsFullTank = IsFullTank;
        fuelLog.Date = Date;
        fuelLog.Station = MovementText.Clean(Station);
    }
}
