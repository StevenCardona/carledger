namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// What the next maintenance of an item is computed from. Without a last date and km the item is counted from today
/// and the current km (KB §8.2). <paramref name="SoonKm"/>: Por vencer when this many km or fewer are left (KB §11).
/// </summary>
public record MaintenanceDueInput(
    int? IntervalKm,
    int? IntervalMonths,
    DateOnly? LastDate,
    int? LastKm,
    int? CurrentKm,
    decimal? KmPerDay,
    DateOnly Today,
    int AlertLeadDays,
    int SoonKm);
