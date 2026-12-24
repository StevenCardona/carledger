namespace CarLedger.Application.Maintenance.UseCases.UpdateMaintenanceRecord;

/// <summary>
/// Replaces every field of a maintenance record but the km (its km is an odometer reading). The date cannot change
/// either, for the same reason.
/// </summary>
public record UpdateMaintenanceRecordInput(
    IReadOnlyList<MaintenanceItemInput>? Items,
    decimal? TotalCost,
    DateOnly? Date,
    string? WorkshopName,
    decimal? PartsCost,
    decimal? LaborCost,
    decimal? DurationHours,
    bool? IsCorrective,
    string? Note);
