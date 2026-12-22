using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// A fixed quota with where it stands today. StartingAmount is what it began with; CurrentAmount is today's (after
/// amount changes). Balance is what is owed: the person owes the user (incoming) or the user owes (outgoing).
/// QuotasCounted is "quota N" and, with TotalQuotas, "of M".
/// </summary>
public record FixedQuotaOutput(
    Guid Id,
    Guid VehicleId,
    string Plate,
    QuotaDirection Direction,
    Guid? PersonId,
    string? PersonName,
    string? CounterpartyName,
    Guid? ExpenseConceptId,
    string? ExpenseConceptName,
    decimal StartingAmount,
    decimal CurrentAmount,
    QuotaFrequency Frequency,
    WeekDays ApplicableDays,
    DateOnly StartDate,
    DateOnly? EndDate,
    int? TotalQuotas,
    int QuotasCounted,
    bool IsComplete,
    QuotaStatus Status,
    decimal Balance,
    IReadOnlyList<DateOnly> OwedDates);
