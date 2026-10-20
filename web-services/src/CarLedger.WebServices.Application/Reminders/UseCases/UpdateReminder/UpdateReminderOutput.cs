using CarLedger.WebServices.Application.Reminders.Models;

namespace CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;

public sealed class UpdateReminderOutput
{
    public required ReminderItem Reminder { get; init; }
}
