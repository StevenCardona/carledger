using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.UpdateIncome;

/// <summary>
/// Changes an income. The km is not here (it became an odometer reading); with a km the date stays too.
/// Every other field is replaced; no person = none.
/// </summary>
public record UpdateIncomeInput(
    IncomeType? Type,
    decimal? Amount,
    DateOnly? Date,
    DateOnly? RentedFrom,
    DateOnly? RentedTo,
    Guid? PersonId,
    string? Note);
