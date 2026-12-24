namespace CarLedger.Application.Movements;

/// <summary>
/// An expense. IsFromDocument marks a document payment (BC-07): it cannot be changed or deleted here.
/// </summary>
public record ExpenseOutput(
    Guid Id,
    Guid VehicleId,
    Guid ConceptId,
    string ConceptCode,
    string ConceptName,
    string CategoryCode,
    string CategoryName,
    decimal Amount,
    DateOnly Date,
    int? Km,
    string? Provider,
    string? Description,
    Guid? PersonId,
    string? PersonName,
    bool IsFromDocument,
    bool HasReceipt);
