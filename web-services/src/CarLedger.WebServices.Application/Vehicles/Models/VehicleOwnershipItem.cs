namespace CarLedger.WebServices.Application.Vehicles.Models;

public sealed class VehicleOwnershipItem
{
    public required Guid Id { get; init; }

    public required Guid UserId { get; init; }

    public required DateOnly StartedOn { get; init; }

    public DateOnly? EndedOn { get; init; }
}
