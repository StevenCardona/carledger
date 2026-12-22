using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// A one-off income. RentedFrom and RentedTo are for rentals by days.
/// </summary>
public record IncomeOutput(
    Guid Id,
    Guid VehicleId,
    IncomeType Type,
    decimal Amount,
    DateOnly Date,
    DateOnly? RentedFrom,
    DateOnly? RentedTo,
    Guid? PersonId,
    string? PersonName,
    int? Km,
    string? Note);
