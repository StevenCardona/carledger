namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// What the next maintenance of an item is computed from. Without a last date and km the item is counted from today
/// and the current km (KB §8.2).
/// </summary>
public record MaintenanceDueInput(
    int? IntervalKm,
    int? IntervalMonths,
    DateOnly? LastDate,
    int? LastKm,
    int? CurrentKm,
    decimal? KmPerDay,
    DateOnly Today,
    int AlertLeadDays);
