using CarLedger.WebServices.Domain.Entities.Vehicles;

namespace CarLedger.WebServices.Application.VehicleEvents.Models;

internal static class VehicleEventMapper
{
    public static VehicleEventItem ToItem(VehicleEvent vehicleEvent) =>
        new()
        {
            Id = vehicleEvent.Id,
            VehicleId = vehicleEvent.VehicleId,
            Type = vehicleEvent.Type,
            EventDate = vehicleEvent.EventDate,
            Title = vehicleEvent.Title,
            Description = vehicleEvent.Description,
            OdometerKm = vehicleEvent.OdometerKm,
            ExpenseId = vehicleEvent.ExpenseId
        };
}