using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// A fuel log. KmPerUnit is km per gallon (or per m³ / kWh) since the previous full tank; null when it cannot be
/// calculated yet.
/// </summary>
public record FuelLogOutput(
    Guid Id,
    Guid VehicleId,
    DateOnly Date,
    int Km,
    decimal Amount,
    decimal Quantity,
    FuelUnit Unit,
    bool IsFullTank,
    string? Station,
    Guid? PersonId,
    string? PersonName,
    decimal? KmPerUnit,
    bool HasReceipt);
