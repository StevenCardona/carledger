using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.Movements;

/// <summary>
/// Expected failures of fuel logs, expenses and receipts, with Spanish text ready to show (KB §14).
/// </summary>
public static class MovementErrors
{
    public static Error FuelLogNotFound()
    {
        Error error = Error.NotFound("fuel_log.not_found", "No encontramos ese tanqueo.");

        return error;
    }

    public static Error ExpenseNotFound()
    {
        Error error = Error.NotFound("expense.not_found", "No encontramos ese gasto.");

        return error;
    }

    public static Error IncomeNotFound()
    {
        Error error = Error.NotFound("income.not_found", "No encontramos ese ingreso.");

        return error;
    }

    public static Error InvalidAmount()
    {
        Error error = Error.Validation("movement.invalid_amount", "Escribe cuánto fue.", new { field = "amount" });

        return error;
    }

    public static Error InvalidDate()
    {
        Error error = Error.Validation("movement.invalid_date", "La fecha no puede ser futura.", new { field = "date" });

        return error;
    }

    public static Error DateLocked()
    {
        Error error = Error.Validation(
            "movement.date_locked",
            "La fecha de un movimiento con kilometraje no se cambia. Bórralo y regístralo de nuevo.",
            new { field = "date" });

        return error;
    }

    public static Error InvalidKm()
    {
        Error error = Error.Validation("movement.invalid_km", "Escribe los kilómetros que marca el tablero.", new { field = "km" });

        return error;
    }

    public static Error FieldTooLong(string field)
    {
        Error error = Error.Validation("movement.field_too_long", "Ese dato es muy largo. Resúmelo un poco.", new { field });

        return error;
    }

    public static Error InvalidQuantity()
    {
        Error error = Error.Validation("fuel_log.invalid_quantity", "Revisa la cantidad.", new { field = "quantity" });

        return error;
    }

    public static Error UnitRequired()
    {
        Error error = Error.Validation("fuel_log.unit_required", "Elige qué echaste: galones, m³ de gas o kWh.", new { field = "unit" });

        return error;
    }

    public static Error InvalidConcept()
    {
        Error error = Error.Validation("expense.invalid_concept", "Elige qué fue el gasto.", new { field = "conceptId" });

        return error;
    }

    public static Error DescriptionRequired()
    {
        Error error = Error.Validation("expense.description_required", "Cuéntanos qué fue el gasto.", new { field = "description" });

        return error;
    }

    public static Error FromDocument()
    {
        Error error = Error.Conflict(
            "expense.from_document",
            "Este gasto es el pago de un documento y no se puede cambiar ni borrar desde aquí.");

        return error;
    }

    public static Error NeedsConfirmation(IReadOnlyList<MovementWarning> warnings)
    {
        Error error = Error.Conflict("movement.needs_confirmation", "Revisa estos datos antes de guardar.", warnings);

        return error;
    }

    public static Error InvalidReceipt()
    {
        Error error = Error.Validation(
            "receipt.invalid_file",
            "El recibo no sirve. Sube una foto JPG, PNG o WebP, o un PDF, de hasta 5 MB.");

        return error;
    }

    public static Error ReceiptNotFound()
    {
        Error error = Error.NotFound("receipt.not_found", "Este movimiento no tiene recibo.");

        return error;
    }
}
