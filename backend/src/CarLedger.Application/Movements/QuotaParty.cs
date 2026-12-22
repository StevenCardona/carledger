using CarLedger.Application.People;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// Who and why of a fixed quota (KB §7.3). Incoming: the person who pays (a driver, a client or the generic client),
/// active. Outgoing: a concept the user can pick, and a person or a name ("Cootaxi", "Banco").
/// </summary>
public static class QuotaParty
{
    public const int MaxCounterpartyLength = 150;

    public static async Task<Error?> CheckAsync(
        IReadOnlyRepository<Person> people,
        IReadOnlyRepository<ExpenseConcept> expenseConcepts,
        Guid actorId,
        QuotaDirection direction,
        Guid? personId,
        string? counterpartyName,
        Guid? expenseConceptId,
        CancellationToken cancellationToken)
    {
        if (personId is not null)
        {
            Person? person = await people.Query()
                .FirstOrDefaultAsync(candidate => candidate.Id == personId && candidate.UserId == actorId, cancellationToken);
            if (person is null)
            {
                return PersonErrors.NotFound();
            }

            if (person.Status == PersonStatus.Inactive)
            {
                return PersonErrors.Inactive();
            }
        }

        if (direction == QuotaDirection.Incoming)
        {
            return personId is null ? QuotaErrors.PersonRequired() : null;
        }

        string? name = MovementText.Clean(counterpartyName);
        if (personId is null && name is null)
        {
            return QuotaErrors.CounterpartyRequired();
        }

        if (name is not null && name.Length > MaxCounterpartyLength)
        {
            return MovementErrors.FieldTooLong("counterpartyName");
        }

        bool isValidConcept = expenseConceptId is not null && await expenseConcepts.AnyAsync(
            concept => concept.Id == expenseConceptId && concept.IsUserSelectable,
            cancellationToken);
        if (!isValidConcept)
        {
            return QuotaErrors.ConceptRequired();
        }

        return null;
    }

    public static void CopyTo(FixedQuota quota, Guid? personId, string? counterpartyName, Guid? expenseConceptId)
    {
        quota.PersonId = personId;
        bool isOutgoing = quota.Direction == QuotaDirection.Outgoing;
        quota.CounterpartyName = isOutgoing ? MovementText.Clean(counterpartyName) : null;
        quota.ExpenseConceptId = isOutgoing ? expenseConceptId : null;
    }
}
