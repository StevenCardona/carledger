namespace CarLedger.Application.Movements.UseCases.ChangeFixedQuota;

/// <summary>
/// The date of a pause, a resume, an amount change or an end (today when empty), and the new amount for an amount
/// change.
/// </summary>
public record ChangeFixedQuotaInput(DateOnly? Date, decimal? Amount);
