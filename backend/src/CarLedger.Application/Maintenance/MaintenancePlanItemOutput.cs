using CarLedger.Application.Shared.Alerts;

namespace CarLedger.Application.Maintenance;

/// <summary>
/// One item of a vehicle's maintenance plan: its interval, the last one done and the next one.
/// </summary>
public record MaintenancePlanItemOutput(
    Guid MaintenanceTypeId,
    string Code,
    string Name,
    int? IntervalKm,
    int? IntervalMonths,
    bool IsActive,
    bool IsCustomized,
    DateOnly? LastDate,
    int? LastKm,
    MaintenanceLastSource? LastSource,
    int? DueKm,
    int? RemainingKm,
    DateOnly? DueDate,
    DateOnly? EstimatedDate,
    DateOnly? NextDate,
    ObligationStatus Status);
