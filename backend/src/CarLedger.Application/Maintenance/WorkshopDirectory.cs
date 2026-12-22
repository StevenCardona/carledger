using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Text;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance;

/// <summary>
/// The account's private list of workshops (KB §8.3): a typed name finds the workshop with the same normalized name
/// ("Taller Pérez" = "taller perez") or creates it.
/// </summary>
public static class WorkshopDirectory
{
    public const int MaxNameLength = 120;

    public static Error? Check(string? workshopName)
    {
        if (MovementText.Clean(workshopName)?.Length > MaxNameLength)
        {
            return MaintenanceErrors.FieldTooLong("workshopName");
        }

        return null;
    }

    public static async Task<Guid?> FindOrAddAsync(
        IRepository<Workshop> workshops,
        Guid actorId,
        string? workshopName,
        CancellationToken cancellationToken)
    {
        string? name = MovementText.Clean(workshopName);
        if (name is null)
        {
            return null;
        }

        string normalizedName = TextNormalizer.Normalize(name);
        Guid? existingId = await workshops.Query()
            .Where(workshop => workshop.UserId == actorId && workshop.NormalizedName == normalizedName)
            .Select(workshop => (Guid?)workshop.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingId is not null)
        {
            return existingId;
        }

        Workshop workshop = new() { UserId = actorId, Name = name, NormalizedName = normalizedName };
        workshops.Add(workshop);

        return workshop.Id;
    }
}
