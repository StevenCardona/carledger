using CarLedger.WebServices.Application.Reminders.Models;

namespace CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;

public sealed class ListVehicleRemindersOutput
{
    public required IReadOnlyList<ReminderItem> Items { get; init; }
}
