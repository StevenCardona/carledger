using CarLedger.Models.Catalog;
using CarLedger.Models.People;
using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Movements;

/// <summary>
/// An agreement that repeats: what a driver or client pays the user, or what the user pays (KB §7.3).
/// Each expected quota is assumed paid and computed when read, so there is no row per day; only the exceptions are
/// stored as <see cref="FixedQuotaEntry"/>.
/// </summary>
public class FixedQuota : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public QuotaDirection Direction { get; set; }

    /// <summary>
    /// Who pays the user (incoming), or the person the user pays when it is registered as one.
    /// </summary>
    public Guid? PersonId { get; set; }

    public Person? Person { get; set; }

    /// <summary>
    /// Who the user pays when there is no person: "Cootaxi", "Banco".
    /// </summary>
    public string? CounterpartyName { get; set; }

    /// <summary>
    /// Why the user pays (outgoing quotas).
    /// </summary>
    public Guid? ExpenseConceptId { get; set; }

    public ExpenseConcept? ExpenseConcept { get; set; }

    public decimal Amount { get; set; }

    public QuotaFrequency Frequency { get; set; }

    /// <summary>
    /// For daily quotas: the days it applies.
    /// </summary>
    public WeekDays ApplicableDays { get; set; } = WeekDays.Monday | WeekDays.Tuesday | WeekDays.Wednesday
        | WeekDays.Thursday | WeekDays.Friday | WeekDays.Saturday;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? TotalQuotas { get; set; }

    public QuotaStatus Status { get; set; } = QuotaStatus.Active;
}
