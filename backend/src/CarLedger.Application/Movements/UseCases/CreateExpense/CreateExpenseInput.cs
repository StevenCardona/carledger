namespace CarLedger.Application.Movements.UseCases.CreateExpense;

/// <summary>
/// A new one-off expense (KB §7.1). Date defaults to today and the person to the current main driver; km is optional.
/// AcceptWarnings saves it in spite of the soft warnings.
/// </summary>
public record CreateExpenseInput(
    Guid? ConceptId,
    decimal? Amount,
    DateOnly? Date,
    int? Km,
    string? Provider,
    string? Description,
    Guid? PersonId,
    bool AcceptWarnings);
