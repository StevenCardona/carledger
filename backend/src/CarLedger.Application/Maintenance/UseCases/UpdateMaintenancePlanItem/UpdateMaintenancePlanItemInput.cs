namespace CarLedger.Application.Maintenance.UseCases.UpdateMaintenancePlanItem;

/// <summary>
/// The user's version of a plan item: its interval, whether it stays in the plan, and when the last one was (when
/// there is no record of it). Every field is replaced.
/// </summary>
public record UpdateMaintenancePlanItemInput(
    int? IntervalKm,
    int? IntervalMonths,
    bool? IsActive,
    DateOnly? LastDoneDate,
    int? LastDoneKm);
