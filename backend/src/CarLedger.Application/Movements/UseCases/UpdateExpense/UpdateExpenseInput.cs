namespace CarLedger.Application.Movements.UseCases.UpdateExpense;

/// <summary>
/// Changes an expense. The km is not here (it became an odometer reading); with a km the date stays too.
/// Every other field is replaced; no person = none.
/// </summary>
public record UpdateExpenseInput(
    Guid? ConceptId,
    decimal? Amount,
    DateOnly? Date,
    string? Provider,
    string? Description,
    Guid? PersonId,
    bool AcceptWarnings);
