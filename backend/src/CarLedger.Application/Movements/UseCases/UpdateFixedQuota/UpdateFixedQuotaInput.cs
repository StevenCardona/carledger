namespace CarLedger.Application.Movements.UseCases.UpdateFixedQuota;

/// <summary>
/// Changes who and why of a quota and its total. Frequency, days and start are not edited (they would change the
/// past): end the quota and create another. The amount changes from a date with its own call.
/// </summary>
public record UpdateFixedQuotaInput(Guid? PersonId, string? CounterpartyName, Guid? ExpenseConceptId, int? TotalQuotas);
