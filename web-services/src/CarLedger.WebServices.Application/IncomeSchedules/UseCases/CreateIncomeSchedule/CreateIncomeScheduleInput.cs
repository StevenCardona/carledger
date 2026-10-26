using CarLedger.WebServices.Application.IncomeSchedules.Validation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.CreateIncomeSchedule;

public sealed class CreateIncomeScheduleInput : IIncomeScheduleWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public string? Description { get; set; }

    public required string Frequency { get; set; }

    public bool? IncludeSundays { get; set; }

    public DateOnly StartsOn { get; set; }

    public DateOnly? EndsOn { get; set; }
}