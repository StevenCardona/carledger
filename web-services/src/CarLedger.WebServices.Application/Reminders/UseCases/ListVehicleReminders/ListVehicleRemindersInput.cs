namespace CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;

public sealed class ListVehicleRemindersInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }
}
