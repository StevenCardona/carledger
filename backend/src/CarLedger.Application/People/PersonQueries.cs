using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;

namespace CarLedger.Application.People;

public static class PersonQueries
{
    /// <summary>
    /// Whether another person of the account already has the same document type and number.
    /// </summary>
    public static async Task<bool> IsDocumentTakenAsync(
        IReadOnlyRepository<Person> people,
        Guid actorId,
        Person person,
        CancellationToken cancellationToken)
    {
        if (person.DocumentNumberHash is null)
        {
            return false;
        }

        bool isTaken = await people.AnyAsync(
            other => other.UserId == actorId
                && other.Id != person.Id
                && other.DocumentType == person.DocumentType
                && other.DocumentNumberHash == person.DocumentNumberHash,
            cancellationToken);

        return isTaken;
    }
}
