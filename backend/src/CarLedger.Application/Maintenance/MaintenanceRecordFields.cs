using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance;

/// <summary>
/// The fields of a maintenance record that are checked the same way on create and edit (KB §8.1).
/// </summary>
public class MaintenanceRecordFields(
    IReadOnlyList<MaintenanceItemInput>? items,
    decimal? totalCost,
    DateOnly date,
    decimal? partsCost,
    decimal? laborCost,
    decimal? durationHours,
    bool isCorrective,
    string? note)
{
    public const int MaxItems = 10;
    public const int MaxDescriptionLength = 200;
    public const int MaxNoteLength = 500;
    public const decimal MaxDurationHours = 2000m;

    private readonly List<(Guid TypeId, string? Description)> cleanItems = [];

    public async Task<Error?> ValidateAsync(
        IReadOnlyRepository<MaintenanceType> maintenanceTypes,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        bool hasValidCount = items is not null && items.Count is >= 1 and <= MaxItems;
        if (!hasValidCount)
        {
            return MaintenanceErrors.ItemsRequired();
        }

        List<Guid?> typeIds = items!.Select(item => item.MaintenanceTypeId).ToList();
        bool hasMissingOrRepeated = typeIds.Any(typeId => typeId is null) || typeIds.Distinct().Count() != typeIds.Count;
        if (hasMissingOrRepeated)
        {
            return MaintenanceErrors.ItemsRequired();
        }

        List<Guid> wantedIds = typeIds.Select(typeId => typeId!.Value).ToList();
        Dictionary<Guid, bool> requiresDescription = await maintenanceTypes.Query()
            .Where(type => wantedIds.Contains(type.Id))
            .ToDictionaryAsync(type => type.Id, type => type.RequiresDescription, cancellationToken);
        if (requiresDescription.Count != wantedIds.Count)
        {
            return MaintenanceErrors.InvalidType();
        }

        foreach (MaintenanceItemInput item in items!)
        {
            Guid typeId = item.MaintenanceTypeId!.Value;
            string? description = MovementText.Clean(item.OtherDescription);
            if (requiresDescription[typeId] && description is null)
            {
                return MaintenanceErrors.DescriptionRequired();
            }

            if (description?.Length > MaxDescriptionLength)
            {
                return MaintenanceErrors.FieldTooLong("otherDescription");
            }

            cleanItems.Add((typeId, requiresDescription[typeId] ? description : null));
        }

        if (!MovementAmount.IsValid(totalCost))
        {
            return MovementErrors.InvalidAmount();
        }

        if (date > today)
        {
            return MovementErrors.InvalidDate();
        }

        if (!IsValidPart(partsCost))
        {
            return MaintenanceErrors.InvalidCost("partsCost");
        }

        if (!IsValidPart(laborCost))
        {
            return MaintenanceErrors.InvalidCost("laborCost");
        }

        bool isValidDuration = durationHours is null or >= 0.1m and <= MaxDurationHours;
        if (!isValidDuration)
        {
            return MaintenanceErrors.InvalidDuration();
        }

        if (MovementText.Clean(note)?.Length > MaxNoteLength)
        {
            return MaintenanceErrors.FieldTooLong("note");
        }

        return null;
    }

    /// <summary>
    /// Copies the checked fields; the items are new rows (on edit the old ones are removed first).
    /// </summary>
    public void CopyTo(MaintenanceRecord record)
    {
        record.TotalCost = totalCost!.Value;
        record.Date = date;
        record.PartsCost = partsCost;
        record.LaborCost = laborCost;
        record.DurationHours = durationHours is null ? null : decimal.Round(durationHours.Value, 2);
        record.IsCorrective = isCorrective;
        record.Note = MovementText.Clean(note);
    }

    public List<MaintenanceRecordItem> NewItems(Guid recordId)
    {
        List<MaintenanceRecordItem> newItems = cleanItems
            .Select(item => new MaintenanceRecordItem
            {
                MaintenanceRecordId = recordId,
                MaintenanceTypeId = item.TypeId,
                OtherDescription = item.Description
            })
            .ToList();

        return newItems;
    }

    private static bool IsValidPart(decimal? amount)
    {
        bool isValid = amount is null || (amount.Value is >= 0 and <= MovementAmount.Max && decimal.Truncate(amount.Value) == amount.Value);

        return isValid;
    }
}
