namespace CarLedger.Application.Maintenance.UseCases.CreateMaintenanceRecord;

/// <summary>
/// A new maintenance record (KB §8.1). Km defaults to the last known; date to today; corrective to no.
/// </summary>
public record CreateMaintenanceRecordInput(
    IReadOnlyList<MaintenanceItemInput>? Items,
    decimal? TotalCost,
    int? Km,
    DateOnly? Date,
    string? WorkshopName,
    decimal? PartsCost,
    decimal? LaborCost,
    decimal? DurationHours,
    bool? IsCorrective,
    string? Note);
