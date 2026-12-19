namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.DeleteIncomeSchedule;

public sealed class DeleteIncomeScheduleInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid ScheduleId { get; set; }
}