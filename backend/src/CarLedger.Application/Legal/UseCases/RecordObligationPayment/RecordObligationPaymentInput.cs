namespace CarLedger.Application.Legal.UseCases.RecordObligationPayment;

/// <summary>
/// A document payment. ValidUntil is optional when the rule knows how long a payment lasts.
/// </summary>
public record RecordObligationPaymentInput(decimal? Amount, DateOnly? PaidOn, DateOnly? ValidUntil);
