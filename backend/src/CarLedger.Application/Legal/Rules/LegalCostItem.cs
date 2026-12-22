namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// One document for the monthly cost: its rule and the user's last payment, if any.
/// </summary>
public record LegalCostItem(LegalRule Rule, DateOnly? LastPaidOn, decimal? LastPaidAmount);
