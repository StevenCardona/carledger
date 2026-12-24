using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CarLedger.Application.Profile.UseCases.AnonymizeDeletedAccounts;

/// <summary>
/// For each account deleted longer ago than the retention period: deletes its files (documents, receipts, vehicle
/// photos) and their rows, and clears the personal columns of the user, their people and their vehicles. Returns how
/// many accounts were anonymised.
/// </summary>
public class AnonymizeDeletedAccountsUseCase(
    IRepository<User> users,
    IRepository<Person> people,
    IRepository<Vehicle> vehicles,
    IRepository<Document> documents,
    IRepository<Attachment> attachments,
    IRepository<VehiclePhoto> vehiclePhotos,
    IUnitOfWork unitOfWork,
    FileStorage fileStorage,
    IOptions<AccountDeletionSettings> settings)
{
    public async Task<int> ExecuteAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset cutoff = DateTimeOffset.UtcNow.AddDays(-settings.Value.RetentionDays);
        List<User> due = await users.QueryIncludingDeleted()
            .Where(user => user.DeletedAt != null && user.DeletedAt <= cutoff && user.ClerkUserId.StartsWith(DeletedAccount.DeletedPrefix))
            .ToListAsync(cancellationToken);

        foreach (User user in due)
        {
            await AnonymizeAsync(user, cancellationToken);
        }

        return due.Count;
    }

    private async Task AnonymizeAsync(User user, CancellationToken cancellationToken)
    {
        List<Document> userDocuments = await documents.Query().Where(document => document.UserId == user.Id).ToListAsync(cancellationToken);
        foreach (Document document in userDocuments)
        {
            fileStorage.Delete(document.FrontFileKey);
            if (document.BackFileKey is not null)
            {
                fileStorage.Delete(document.BackFileKey);
            }

            document.ReadFieldsJson = null;
            document.DifferencesJson = null;
            documents.Remove(document);
        }

        List<Attachment> userAttachments = await attachments.Query().Where(attachment => attachment.UserId == user.Id).ToListAsync(cancellationToken);
        foreach (Attachment attachment in userAttachments)
        {
            fileStorage.Delete(attachment.FileKey);
            attachments.Remove(attachment);
        }

        List<Vehicle> userVehicles = await vehicles.Query().Where(vehicle => vehicle.UserId == user.Id).ToListAsync(cancellationToken);
        List<Guid> vehicleIds = userVehicles.Select(vehicle => vehicle.Id).ToList();
        List<VehiclePhoto> photos = await vehiclePhotos.Query().Where(photo => vehicleIds.Contains(photo.VehicleId)).ToListAsync(cancellationToken);
        foreach (VehiclePhoto photo in photos)
        {
            fileStorage.Delete(photo.FileKey);
            vehiclePhotos.Remove(photo);
        }

        foreach (Vehicle vehicle in userVehicles)
        {
            vehicle.OwnerName = null;
            vehicle.OwnerDocumentNumber = null;
            vehicle.Vin = null;
            vehicle.EngineNumber = null;
            vehicle.ChassisNumber = null;
            vehicle.SerialNumber = null;
            vehicle.TransitLicenceNumber = null;
            vehicles.Update(vehicle);
        }

        List<Person> userPeople = await people.Query().Where(person => person.UserId == user.Id).ToListAsync(cancellationToken);
        foreach (Person person in userPeople)
        {
            person.FullName = DeletedAccount.AnonymizedPersonName;
            person.DocumentNumber = null;
            person.DocumentNumberHash = null;
            person.Phone = null;
            person.LicenceNumber = null;
            person.LicenceCategories = [];
            person.Note = null;
            people.Update(person);
        }

        user.FullName = null;
        user.Email = null;
        user.IdentityDocumentNumber = null;
        user.ClerkUserId = DeletedAccount.AnonymizedPrefix + user.Id;
        users.Update(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
