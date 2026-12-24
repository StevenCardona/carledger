using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// How a fixed quota repeats, as the rules need it.
/// </summary>
public record QuotaPlan(
    QuotaFrequency Frequency,
    WeekDays ApplicableDays,
    DateOnly StartDate,
    DateOnly? EndDate,
    int? TotalQuotas,
    decimal StartingAmount);
