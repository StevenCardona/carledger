using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.VehicleEvents.Validation;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.VehicleEvents;

/// <summary>Validates business rules and applies writable fields to a <see cref="VehicleEvent"/>.</summary>
internal static class VehicleEventWriter
{
    /// <summary>Returns a 422 message when a business rule fails; otherwise mutates the event.</summary>
    public static async Task<Message?> ApplyAsync(
        VehicleEvent vehicleEvent,
        IVehicleEventWritableFields fields,
        IReadOnlyRepository<Expense> expenseReadRepository,
        CancellationToken cancellationToken)
    {
        if (fields.EventDate > ColombiaCalendar.Today())
        {
            return new Message("DATE_IN_FUTURE", "La fecha del evento no puede ser futura.");
        }

        if (fields.ExpenseId is Guid expenseId)
        {
            var expense = await expenseReadRepository.GetByIdAsync(expenseId, cancellationToken);
            if (expense is null || expense.VehicleId != vehicleEvent.VehicleId)
            {
                return new Message(
                    "EXPENSE_INVALID",
                    "El gasto indicado no existe o no pertenece a este vehículo.");
            }
        }

        vehicleEvent.Type = VehicleEventTypes.Normalize(fields.Type);
        vehicleEvent.EventDate = fields.EventDate;
        vehicleEvent.Title = fields.Title.Trim();
        vehicleEvent.Description = string.IsNullOrWhiteSpace(fields.Description)
            ? null
            : fields.Description.Trim();
        vehicleEvent.OdometerKm = fields.OdometerKm;
        vehicleEvent.ExpenseId = fields.ExpenseId;
        return null;
    }
}