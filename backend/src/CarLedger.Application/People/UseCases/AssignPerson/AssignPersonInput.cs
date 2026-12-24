using CarLedger.Models.People;

namespace CarLedger.Application.People.UseCases.AssignPerson;

/// <summary>
/// ValidFrom defaults to today.
/// </summary>
public record AssignPersonInput(Guid? PersonId, AssignmentRole? Role, DateOnly? ValidFrom);
