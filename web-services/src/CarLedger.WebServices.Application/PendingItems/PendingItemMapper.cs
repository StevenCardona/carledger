using CarLedger.WebServices.Application.PendingItems.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.Entities.Catalog;

namespace CarLedger.WebServices.Application.PendingItems;

internal static class PendingItemMapper
{
    public static PendingItemItem ToItem(
        PendingItem item,
        Vehicle vehicle,
        string vehicleName,
        DateOnly today)
    {
        var evaluation = PendingUrgency.Evaluate(item, today, vehicle.CurrentOdometer);
        var label = ExpenseConceptCodes.LabelFor(item.ConceptCode);
        var title = string.IsNullOrWhiteSpace(item.Title) ? null : item.Title;

        return new PendingItemItem
        {
            Id = item.Id,
            VehicleId = item.VehicleId,
            VehiclePlate = vehicle.Plate,
            VehicleName = vehicleName,
            ConceptCode = item.ConceptCode,
            ConceptLabel = label,
            Title = title,
            DisplayTitle = title ?? (string.IsNullOrEmpty(label) ? item.ConceptCode : label),
            DueDate = item.DueDate,
            DueOdometerKm = item.DueOdometerKm,
            RepeatEveryMonths = item.RepeatEveryMonths,
            RepeatEveryKm = item.RepeatEveryKm,
            EstimatedAmount = item.EstimatedAmount,
            NotifyDaysBefore = item.NotifyDaysBefore,
            NotifyKmBefore = item.NotifyKmBefore,
            Notes = item.Notes,
            Status = item.Status,
            CompletedAt = item.CompletedAt,
            CompletedExpenseId = item.CompletedExpenseId,
            Urgency = evaluation.Urgency,
            RemainingDays = evaluation.RemainingDays,
            RemainingKm = evaluation.RemainingKm
        };
    }

    /// <summary>Projects items of several vehicles and sorts them by urgency, then closeness.</summary>
    public static async Task<IReadOnlyList<PendingItemItem>> ProjectAsync(
        IReadOnlyList<PendingItem> items,
        IReadOnlyList<Vehicle> vehicles,
        IReadOnlyRepository<VehicleTrim> trimReadRepository,
        IReadOnlyRepository<VehicleModel> modelReadRepository,
        IReadOnlyRepository<VehicleMake> makeReadRepository,
        CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return [];
        }

        var vehiclesById = vehicles.ToDictionary(vehicle => vehicle.Id);
        var names = await VehicleNaming.ResolveManyAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            vehicles,
            cancellationToken);
        var today = ColombiaCalendar.Today();

        return items
            .Where(item => vehiclesById.ContainsKey(item.VehicleId))
            .Select(item =>
            {
                var vehicle = vehiclesById[item.VehicleId];
                var vehicleNames = names.TryGetValue(vehicle.Id, out var found)
                    ? found
                    : VehicleNaming.CatalogNames.Empty;
                return ToItem(
                    item,
                    vehicle,
                    VehicleNaming.BuildDisplayName(vehicleNames, vehicle.Plate),
                    today);
            })
            .OrderBy(projected => PendingUrgency.Rank(projected.Urgency))
            .ThenBy(projected => PendingUrgency.Closeness(projected.RemainingDays, projected.RemainingKm))
            .ThenBy(projected => projected.DisplayTitle, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
