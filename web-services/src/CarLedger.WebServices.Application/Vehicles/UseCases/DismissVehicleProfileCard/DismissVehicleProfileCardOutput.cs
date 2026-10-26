namespace CarLedger.WebServices.Application.Vehicles.UseCases.DismissVehicleProfileCard;

public sealed class DismissVehicleProfileCardOutput
{
    public required Guid VehicleId { get; init; }

    public required DateTimeOffset ProfileCardDismissedAt { get; init; }
}
