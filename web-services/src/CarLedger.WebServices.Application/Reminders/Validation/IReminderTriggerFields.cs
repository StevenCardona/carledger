namespace CarLedger.WebServices.Application.Reminders.Validation;

/// <summary>Shared trigger fields for create/update reminder validators.</summary>
public interface IReminderTriggerFields
{
    string Type { get; }

    DateOnly? DueDate { get; }

    int? DueOdometer { get; }

    string? Notes { get; }
}
