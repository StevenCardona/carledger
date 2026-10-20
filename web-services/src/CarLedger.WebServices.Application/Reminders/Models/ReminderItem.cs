namespace CarLedger.WebServices.Application.Reminders.Models;

public sealed class ReminderItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string Type { get; init; }

    public DateOnly? DueDate { get; init; }

    public int? DueOdometer { get; init; }

    public required string Status { get; init; }

    public string? Notes { get; init; }
}
