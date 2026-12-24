namespace CarLedger.Application.Dashboard;

/// <summary>
/// The person who owes the user the most on their fixed quotas.
/// </summary>
public record DebtorOutput(Guid PersonId, string PersonName, decimal Amount);
