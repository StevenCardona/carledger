using CarLedger.WebServices.Application.Reminders.Models;

namespace CarLedger.WebServices.Application.Reminders.UseCases.CreateReminder;

public sealed class CreateReminderOutput
{
    public required ReminderItem Reminder { get; init; }
}
