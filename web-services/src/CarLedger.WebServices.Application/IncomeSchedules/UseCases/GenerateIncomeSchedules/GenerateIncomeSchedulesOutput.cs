namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.GenerateIncomeSchedules;

public sealed class GenerateIncomeSchedulesOutput
{
    public required DateOnly AsOf { get; init; }

    /// <summary>Active schedules examined.</summary>
    public required int SchedulesProcessed { get; init; }

    /// <summary>Incomes inserted by this run (zero when everything was already generated).</summary>
    public required int IncomesCreated { get; init; }
}