namespace CarLedger.WebServices.Application.IncomeSchedules.Validation;

/// <summary>Fields shared by create and update income schedule inputs.</summary>
public interface IIncomeScheduleWritableFields
{
    decimal Amount { get; }

    string? Currency { get; }

    string? Description { get; }

    /// <summary><c>daily</c>, <c>weekly</c> or <c>monthly</c>.</summary>
    string Frequency { get; }

    /// <summary>Only meaningful for daily schedules; defaults to true when omitted.</summary>
    bool? IncludeSundays { get; }

    DateOnly StartsOn { get; }

    DateOnly? EndsOn { get; }
}