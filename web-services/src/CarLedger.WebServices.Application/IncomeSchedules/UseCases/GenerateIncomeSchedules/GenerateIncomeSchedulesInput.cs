namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.GenerateIncomeSchedules;

public sealed class GenerateIncomeSchedulesInput
{
    /// <summary>Generate up to this date (inclusive). Defaults to today in America/Bogota.</summary>
    public DateOnly? AsOf { get; set; }
}