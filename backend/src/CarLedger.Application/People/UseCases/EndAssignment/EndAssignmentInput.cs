namespace CarLedger.Application.People.UseCases.EndAssignment;

/// <summary>
/// ValidTo defaults to today.
/// </summary>
public record EndAssignmentInput(DateOnly? ValidTo);
