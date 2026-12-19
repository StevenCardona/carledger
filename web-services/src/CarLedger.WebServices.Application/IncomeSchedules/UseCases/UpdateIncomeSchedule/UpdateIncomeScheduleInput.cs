using CarLedger.WebServices.Application.IncomeSchedules.Validation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.UpdateIncomeSchedule;

public sealed class UpdateIncomeScheduleInput : IIncomeScheduleWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid ScheduleId { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public string? Description { get; set; }

    public required string Frequency { get; set; }

    public bool? IncludeSundays { get; set; }

    public DateOnly StartsOn { get; set; }

    public DateOnly? EndsOn { get; set; }

    /// <summary>Optional: <c>active</c> or <c>stopped</c>. Use <c>stopped</c> to stop generating incomes.</summary>
    public string? Status { get; set; }
}