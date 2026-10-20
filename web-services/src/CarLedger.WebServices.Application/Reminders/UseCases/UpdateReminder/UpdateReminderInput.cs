using CarLedger.WebServices.Application.Reminders.Validation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;

public sealed class UpdateReminderInput : IReminderTriggerFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid ReminderId { get; set; }

    public required string Type { get; set; }

    public DateOnly? DueDate { get; set; }

    public int? DueOdometer { get; set; }

    public required string Status { get; set; }

    public string? Notes { get; set; }
}
