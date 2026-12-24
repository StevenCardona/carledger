namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// What a rule says about the document: how long a payment lasts, when the first one is due and what it costs.
/// A missing value means it is not verified yet ("Sin datos"), never zero.
/// </summary>
public class LegalRuleEffect
{
    /// <summary>
    /// How long a payment lasts. Without it the user writes the valid-until date when paying.
    /// </summary>
    public int? PeriodMonths { get; set; }

    /// <summary>
    /// First due date counted from the registration date (RTM).
    /// </summary>
    public int? FirstDueAfterYears { get; set; }

    /// <summary>
    /// The first due date only applies to vehicles registered from this date (RTM: 2023-05-19).
    /// </summary>
    public DateOnly? FirstDueRegisteredFrom { get; set; }

    /// <summary>
    /// Years of service from the model year before the vehicle must be replaced.
    /// </summary>
    public int? UsefulLifeYears { get; set; }

    /// <summary>
    /// Estimated yearly cost in COP, used only when the user has not paid in the last 12 months.
    /// </summary>
    public decimal? AnnualAmount { get; set; }
}
