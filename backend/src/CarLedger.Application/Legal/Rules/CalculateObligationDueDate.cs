namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Due dates of a document: the first one, from the vehicle (RTM from the registration date, useful life from the model year),
/// and the next one after a payment.
/// </summary>
public static class CalculateObligationDueDate
{
    /// <summary>
    /// Null when the rule gives no first date or the vehicle lacks the data: the user's payment sets it.
    /// </summary>
    public static DateOnly? FirstDueDate(LegalRule rule, LegalVehicleProfile vehicle)
    {
        LegalRuleEffect effect = rule.Effect;

        // normativa §8.4: end of useful life = model year + the rule's years.
        if (effect.UsefulLifeYears is not null)
        {
            DateOnly endOfUsefulLife = new(vehicle.Year + effect.UsefulLifeYears.Value, 12, 31);

            return endOfUsefulLife;
        }

        if (effect.FirstDueAfterYears is null || vehicle.RegistrationDate is null)
        {
            return null;
        }

        // normativa §5: vehicles registered before the rule's start date keep a transition that is not confirmed yet.
        bool isRegisteredBeforeRule = effect.FirstDueRegisteredFrom is not null && vehicle.RegistrationDate < effect.FirstDueRegisteredFrom;
        if (isRegisteredBeforeRule)
        {
            return null;
        }

        DateOnly firstDueDate = vehicle.RegistrationDate.Value.AddYears(effect.FirstDueAfterYears.Value);

        return firstDueDate;
    }

    /// <summary>
    /// The valid-until date the user wrote wins; otherwise the payment date plus the rule's period. Null when neither is known.
    /// </summary>
    public static DateOnly? NextDueDateAfterPayment(LegalRule rule, DateOnly paidOn, DateOnly? validUntil)
    {
        if (validUntil is not null)
        {
            return validUntil;
        }

        if (rule.Effect.PeriodMonths is null)
        {
            return null;
        }

        DateOnly nextDueDate = paidOn.AddMonths(rule.Effect.PeriodMonths.Value);

        return nextDueDate;
    }
}
