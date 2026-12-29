using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.People;

/// <summary>
/// Builds the detail of a person of the acting user: licence state, assignment history and documents.
/// Shared by the people use cases that answer with the person.
/// </summary>
public class PersonDetailReader(
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IReadOnlyRepository<Document> documents,
    IReadOnlyRepository<User> users)
{
    /// <summary>
    /// Null when the person does not exist or belongs to another user.
    /// </summary>
    public async Task<PersonDetailOutput?> ReadAsync(Guid actorId, Guid personId, CancellationToken cancellationToken)
    {
        Person? person = await people.Query()
            .Where(candidate => candidate.Id == personId && candidate.UserId == actorId)
            .FirstOrDefaultAsync(cancellationToken);
        if (person is null)
        {
            return null;
        }

        List<PersonAssignmentOutput> history = await assignments.Query()
            .Where(assignment => assignment.PersonId == personId)
            .OrderByDescending(assignment => assignment.ValidFrom)
            .ThenByDescending(assignment => assignment.CreatedAt)
            .Select(assignment => new PersonAssignmentOutput(
                assignment.Id,
                assignment.VehicleId,
                assignment.Vehicle!.Plate,
                assignment.Vehicle.RegistrationMunicipality!.Name,
                assignment.Vehicle.Service,
                assignment.Vehicle.MakeName,
                assignment.Vehicle.LineName,
                assignment.Vehicle.Photos
                    .Where(photo => photo.IsCover)
                    .Select(photo => (Guid?)photo.Id)
                    .FirstOrDefault(),
                assignment.Role,
                assignment.ValidFrom,
                assignment.ValidTo))
            .ToListAsync(cancellationToken);

        List<PersonDocumentOutput> personDocuments = await documents.Query()
            .Where(document => document.OwnerType == DocumentOwnerType.Person && document.OwnerId == personId && document.ConfirmedAt != null)
            .OrderByDescending(document => document.UploadedAt)
            .Select(document => new PersonDocumentOutput(document.Id, document.Type, document.UploadedAt, document.IsCurrent))
            .ToListAsync(cancellationToken);

        User user = (await users.GetByIdAsync(actorId, cancellationToken))!;
        PersonDetailOutput output = Map(person, history, personDocuments, BogotaClock.Today(), user.AlertLeadDays);

        return output;
    }

    private static PersonDetailOutput Map(
        Person person,
        List<PersonAssignmentOutput> history,
        List<PersonDocumentOutput> personDocuments,
        DateOnly today,
        int alertLeadDays)
    {
        // A JSON column without value loads as null.
        List<LicenceCategory> held = person.LicenceCategories ?? [];
        List<LicenceCategoryOutput> categories = held
            .OrderBy(category => category.Category, StringComparer.Ordinal)
            .Select(category => new LicenceCategoryOutput(
                category.Category,
                category.ExpiryDate,
                CalculateObligationStatus.Calculate(category.ExpiryDate, today, alertLeadDays)))
            .ToList();
        LicenceState licenceState = CalculateLicenceState.Calculate(held, today, alertLeadDays);

        PersonDetailOutput output = new(
            person.Id,
            person.FullName,
            person.DocumentType,
            person.DocumentNumber,
            person.Phone,
            person.Role,
            person.LicenceNumber,
            categories,
            licenceState.Status,
            person.Note,
            person.Status,
            person.IsGenericClient,
            history,
            personDocuments);

        return output;
    }
}
