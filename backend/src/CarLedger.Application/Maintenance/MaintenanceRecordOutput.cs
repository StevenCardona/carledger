namespace CarLedger.Application.Maintenance;

/// <summary>
/// A maintenance record as the app shows it.
/// </summary>
public record MaintenanceRecordOutput(
    Guid Id,
    Guid VehicleId,
    DateOnly Date,
    int Km,
    IReadOnlyList<MaintenanceRecordItemOutput> Items,
    decimal TotalCost,
    decimal? PartsCost,
    decimal? LaborCost,
    decimal? DurationHours,
    bool IsCorrective,
    string? Note,
    Guid? WorkshopId,
    string? WorkshopName,
    bool HasReceipt);
