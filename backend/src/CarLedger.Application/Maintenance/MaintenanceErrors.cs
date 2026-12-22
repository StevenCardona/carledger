using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.Maintenance;

/// <summary>
/// Expected failures of maintenance records, workshops and the plan, with Spanish text ready to show.
/// </summary>
public static class MaintenanceErrors
{
    public static Error NotFound()
    {
        Error error = Error.NotFound("maintenance.not_found", "No encontramos ese mantenimiento.");

        return error;
    }

    public static Error TypeNotFound()
    {
        Error error = Error.NotFound("maintenance.type_not_found", "No encontramos ese tipo de mantenimiento.");

        return error;
    }

    public static Error ItemsRequired()
    {
        Error error = Error.Validation(
            "maintenance.items_required",
            $"Elige qué se le hizo: de 1 a {MaintenanceRecordFields.MaxItems} tipos sin repetir.",
            new { field = "items" });

        return error;
    }

    public static Error InvalidType()
    {
        Error error = Error.Validation("maintenance.invalid_type", "Uno de los tipos de mantenimiento no existe.", new { field = "items" });

        return error;
    }

    public static Error DescriptionRequired()
    {
        Error error = Error.Validation(
            "maintenance.description_required",
            "Cuéntanos qué se le hizo en \"Otro\".",
            new { field = "otherDescription" });

        return error;
    }

    public static Error FieldTooLong(string field)
    {
        Error error = Error.Validation("maintenance.field_too_long", "El texto es muy largo.", new { field });

        return error;
    }

    public static Error InvalidCost(string field)
    {
        Error error = Error.Validation(
            "maintenance.invalid_cost",
            "Revisa el valor: debe ser un número entero de pesos.",
            new { field });

        return error;
    }

    public static Error InvalidDuration()
    {
        Error error = Error.Validation(
            "maintenance.invalid_duration",
            "Revisa cuánto tardó: entre 0,1 y 2.000 horas.",
            new { field = "durationHours" });

        return error;
    }

    public static Error IntervalRequired()
    {
        Error error = Error.Validation(
            "maintenance.interval_required",
            "Pon cada cuántos kilómetros o meses se hace.",
            new { field = "intervalKm" });

        return error;
    }

    public static Error InvalidInterval()
    {
        Error error = Error.Validation(
            "maintenance.invalid_interval",
            "Revisa el intervalo: de 100 a 1.000.000 km o de 1 a 120 meses.",
            new { field = "intervalKm" });

        return error;
    }

    public static Error InvalidLastDone()
    {
        Error error = Error.Validation(
            "maintenance.invalid_last_done",
            "Revisa cuándo fue el último: la fecha no puede ser futura y los kilómetros no pueden pasar los actuales.",
            new { field = "lastDoneDate" });

        return error;
    }
}
