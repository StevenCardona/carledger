using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.CreateIncome;

/// <summary>
/// A new one-off income (KB §7.1). Date defaults to today; "producido" takes the current main driver when no person
/// is given; km is optional; RentedFrom–RentedTo only for rentals.
/// </summary>
public record CreateIncomeInput(
    IncomeType? Type,
    decimal? Amount,
    DateOnly? Date,
    DateOnly? RentedFrom,
    DateOnly? RentedTo,
    Guid? PersonId,
    int? Km,
    string? Note);
