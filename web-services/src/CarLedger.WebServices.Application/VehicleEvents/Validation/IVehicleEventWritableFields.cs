namespace CarLedger.WebServices.Application.VehicleEvents.Validation;

/// <summary>Fields shared by create and update vehicle event inputs.</summary>
public interface IVehicleEventWritableFields
{
    string Type { get; }

    DateOnly EventDate { get; }

    string Title { get; }

    string? Description { get; }

    int? OdometerKm { get; }

    /// <summary>Optional expense of the same vehicle that this event relates to.</summary>
    Guid? ExpenseId { get; }
}