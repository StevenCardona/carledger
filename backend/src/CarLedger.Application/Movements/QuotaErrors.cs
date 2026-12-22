using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.Movements;

/// <summary>
/// Expected failures of fixed quotas and their entries, with Spanish text ready to show.
/// </summary>
public static class QuotaErrors
{
    public static Error NotFound()
    {
        Error error = Error.NotFound("quota.not_found", "No encontramos esa cuota fija.");

        return error;
    }

    public static Error DirectionRequired()
    {
        Error error = Error.Validation("quota.direction_required", "Elige si te pagan o si pagas.", new { field = "direction" });

        return error;
    }

    public static Error PersonRequired()
    {
        Error error = Error.Validation("quota.person_required", "Elige quién te paga.", new { field = "personId" });

        return error;
    }

    public static Error CounterpartyRequired()
    {
        Error error = Error.Validation("quota.counterparty_required", "Escribe a quién le pagas.", new { field = "counterpartyName" });

        return error;
    }

    public static Error ConceptRequired()
    {
        Error error = Error.Validation("quota.concept_required", "Elige por qué pagas esta cuota.", new { field = "expenseConceptId" });

        return error;
    }

    public static Error FrequencyRequired()
    {
        Error error = Error.Validation("quota.frequency_required", "Elige cada cuánto es la cuota.", new { field = "frequency" });

        return error;
    }

    public static Error DaysRequired()
    {
        Error error = Error.Validation("quota.days_required", "Elige al menos un día en que aplica la cuota.", new { field = "applicableDays" });

        return error;
    }

    public static Error InvalidEndDate()
    {
        Error error = Error.Validation("quota.invalid_end_date", "La fecha final debe ser después del inicio.", new { field = "endDate" });

        return error;
    }

    public static Error InvalidTotal()
    {
        Error error = Error.Validation("quota.invalid_total", "El número de cuotas debe ser de 1 a 1.000.", new { field = "totalQuotas" });

        return error;
    }

    public static Error InvalidDate()
    {
        Error error = Error.Validation("quota.invalid_date", "Revisa la fecha: no puede ser futura ni antes de que empiece la cuota.", new { field = "date" });

        return error;
    }

    public static Error Ended()
    {
        Error error = Error.Conflict("quota.ended", "Esta cuota ya terminó. Solo puedes registrar abonos o perdonar la deuda.");

        return error;
    }

    public static Error AlreadyPaused()
    {
        Error error = Error.Conflict("quota.already_paused", "Esta cuota ya está en pausa.");

        return error;
    }

    public static Error NotPaused()
    {
        Error error = Error.Conflict("quota.not_paused", "Esta cuota no está en pausa.");

        return error;
    }

    public static Error NotDue()
    {
        Error error = Error.Validation("quota.not_due", "Ese día no tocaba cuota.", new { field = "date" });

        return error;
    }

    public static Error EntryExists()
    {
        Error error = Error.Conflict("quota.entry_exists", "Esa cuota ya tiene una novedad registrada.");

        return error;
    }

    public static Error InvalidPartial()
    {
        Error error = Error.Validation("quota.invalid_partial", "Escribe cuánto pagó: más de cero y menos que la cuota.", new { field = "amount" });

        return error;
    }

    public static Error NoDebt()
    {
        Error error = Error.Conflict("quota.no_debt", "Esta cuota no tiene deuda.");

        return error;
    }

    public static Error PaymentExceedsDebt()
    {
        Error error = Error.Validation("quota.payment_exceeds_debt", "El valor es mayor que lo que se debe.", new { field = "amount" });

        return error;
    }

    public static Error InvalidEntryType()
    {
        Error error = Error.Validation("quota.invalid_entry_type", "Elige qué pasó con la cuota.", new { field = "type" });

        return error;
    }
}
