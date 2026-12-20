using CarLedger.Models.People;
using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Legal;

/// <summary>
/// Something legal that a vehicle (or, for the licence, a person) must keep up to date (KB §6.1). The next due date
/// and the rule that produced it are stored with each payment, so a later rule change never rewrites them (KB §6.4).
/// </summary>
public class Obligation : AuditableEntity
{
    public Guid? VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid? PersonId { get; set; }

    public Person? Person { get; set; }

    public ObligationType Type { get; set; }

    public DateOnly? LastPaidOn { get; set; }

    public decimal? LastPaidAmount { get; set; }

    public DateOnly? NextDueDate { get; set; }

    /// <summary>
    /// Stable id of the legal rule used to compute the due date or the estimate.
    /// </summary>
    public string? RuleId { get; set; }
}
