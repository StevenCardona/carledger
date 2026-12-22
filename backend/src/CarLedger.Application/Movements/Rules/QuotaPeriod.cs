namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// One due date of a quota. Number is "quota N" (null when it did not apply or the quota was paused).
/// </summary>
public record QuotaPeriod(DateOnly DueDate, int? Number, decimal Amount, decimal Paid, decimal Owed, QuotaPeriodState State);
