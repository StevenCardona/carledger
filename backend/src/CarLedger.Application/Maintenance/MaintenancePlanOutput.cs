namespace CarLedger.Application.Maintenance;

/// <summary>
/// A vehicle's maintenance plan: the reference note, the current km, how much it is driven (null without enough
/// readings) and the items, most urgent first.
/// </summary>
public record MaintenancePlanOutput(
    Guid VehicleId,
    string Note,
    int? CurrentKm,
    decimal? KmPerDay,
    IReadOnlyList<MaintenancePlanItemOutput> Items);
