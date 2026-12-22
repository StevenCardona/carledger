using CarLedger.Application.Shared.Results;
using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// The fields of a one-off income checked the same way when it is recorded and when it is edited (KB §7.1).
/// </summary>
public record IncomeFields(IncomeType? Type, decimal? Amount, DateOnly Date, DateOnly? RentedFrom, DateOnly? RentedTo, string? Note)
{
    public const int MaxNoteLength = 500;

    public Error? Validate(DateOnly today)
    {
        if (Type is null)
        {
            return Error.Validation("income.type_required", "Elige de qué fue el ingreso.", new { field = "type" });
        }

        if (!MovementAmount.IsValid(Amount))
        {
            return MovementErrors.InvalidAmount();
        }

        if (Date > today)
        {
            return MovementErrors.InvalidDate();
        }

        bool isInvalidRental = RentedFrom is not null && RentedTo is not null && RentedTo < RentedFrom;
        if (isInvalidRental)
        {
            return Error.Validation("income.invalid_rental_dates", "La fecha de entrega debe ser después de la de salida.", new { field = "rentedTo" });
        }

        string? note = MovementText.Clean(Note);
        if (note is not null && note.Length > MaxNoteLength)
        {
            return MovementErrors.FieldTooLong("note");
        }

        return null;
    }

    public void CopyTo(Income income)
    {
        income.Type = Type!.Value;
        income.Amount = Amount!.Value;
        income.Date = Date;
        bool isRental = Type == IncomeType.Rental;
        income.RentedFrom = isRental ? RentedFrom : null;
        income.RentedTo = isRental ? RentedTo : null;
        income.Note = MovementText.Clean(Note);
    }
}
