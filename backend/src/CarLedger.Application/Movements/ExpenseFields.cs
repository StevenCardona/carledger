using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// The fields of an expense checked the same way when it is recorded and when it is edited (KB §7.2, §14).
/// Fuel and maintenance are not concepts the user can pick; "Otro gasto" needs a description.
/// </summary>
public record ExpenseFields(Guid? ConceptId, decimal? Amount, DateOnly Date, string? Provider, string? Description)
{
    public const int MaxProviderLength = 120;
    public const int MaxDescriptionLength = 500;

    public async Task<Error?> ValidateAsync(
        IReadOnlyRepository<ExpenseConcept> expenseConcepts,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        ExpenseConcept? concept = null;
        if (ConceptId is not null)
        {
            concept = await expenseConcepts.Query()
                .FirstOrDefaultAsync(candidate => candidate.Id == ConceptId && candidate.IsUserSelectable, cancellationToken);
        }

        if (concept is null)
        {
            return MovementErrors.InvalidConcept();
        }

        if (!MovementAmount.IsValid(Amount))
        {
            return MovementErrors.InvalidAmount();
        }

        if (Date > today)
        {
            return MovementErrors.InvalidDate();
        }

        string? provider = MovementText.Clean(Provider);
        if (provider is not null && provider.Length > MaxProviderLength)
        {
            return MovementErrors.FieldTooLong("provider");
        }

        string? description = MovementText.Clean(Description);
        if (concept.RequiresDescription && description is null)
        {
            return MovementErrors.DescriptionRequired();
        }

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            return MovementErrors.FieldTooLong("description");
        }

        return null;
    }

    public void CopyTo(Expense expense)
    {
        expense.ConceptId = ConceptId!.Value;
        expense.Amount = Amount!.Value;
        expense.Date = Date;
        expense.Provider = MovementText.Clean(Provider);
        expense.Description = MovementText.Clean(Description);
    }
}
