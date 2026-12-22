namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Money that really moved on a date: an assumed or partial quota payment, or a payment of debt.
/// </summary>
public record QuotaPayment(DateOnly Date, decimal Amount);
