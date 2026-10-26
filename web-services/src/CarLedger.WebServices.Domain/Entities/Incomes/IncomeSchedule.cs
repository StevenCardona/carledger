using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Incomes;

/// <summary>Recurring income template (design B-07).</summary>
public sealed class IncomeSchedule : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Money Amount { get; set; } = new(0);

    public string? Description { get; set; }

    public string Frequency { get; set; } = IncomeScheduleFrequencies.Daily;

    public bool IncludeSundays { get; set; } = true;

    public DateOnly StartsOn { get; set; }

    public DateOnly? EndsOn { get; set; }

    public DateOnly? LastGeneratedOn { get; set; }

    public string Status { get; set; } = IncomeScheduleStatuses.Active;

    public Guid? CreatedByUserId { get; set; }
}
