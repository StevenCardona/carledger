using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.CreateFixedQuota;

/// <summary>
/// A new fixed quota (KB §7.3). ApplicableDays is for daily quotas (Monday to Saturday when empty); StartDate
/// defaults to today; no EndDate = current; TotalQuotas is optional ("48 cuotas").
/// </summary>
public record CreateFixedQuotaInput(
    QuotaDirection? Direction,
    Guid? PersonId,
    string? CounterpartyName,
    Guid? ExpenseConceptId,
    decimal? Amount,
    QuotaFrequency? Frequency,
    WeekDays? ApplicableDays,
    DateOnly? StartDate,
    DateOnly? EndDate,
    int? TotalQuotas);
