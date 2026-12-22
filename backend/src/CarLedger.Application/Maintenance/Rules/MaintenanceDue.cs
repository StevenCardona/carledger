using CarLedger.Application.Shared.Alerts;

namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// The next maintenance of an item: at what km and how many are left, the date by months, the date estimated from
/// usage, the earlier of the two, and the status.
/// </summary>
public record MaintenanceDue(
    int? DueKm,
    int? RemainingKm,
    DateOnly? DueDate,
    DateOnly? EstimatedDate,
    DateOnly? NextDate,
    ObligationStatus Status);
