using CarLedger.WebServices.Domain.Entities.Operations;

namespace CarLedger.WebServices.Application.Reminders.Models;

internal static class ReminderMapper
{
    public static ReminderItem ToItem(Reminder reminder) =>
        new()
        {
            Id = reminder.Id,
            VehicleId = reminder.VehicleId,
            Type = reminder.ReminderType,
            DueDate = reminder.DueDate,
            DueOdometer = reminder.DueOdometer,
            Status = reminder.Status,
            Notes = reminder.Notes
        };
}
