using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// Errors every vehicle use case can return. A vehicle of another user is "not found", never "forbidden".
/// </summary>
public static class VehicleErrors
{
    public static Error NotFound()
    {
        Error error = Error.NotFound("vehicle.not_found", "No encontramos ese vehículo.");

        return error;
    }

    public static Error PhotoNotFound()
    {
        Error error = Error.NotFound("vehicle.photo_not_found", "No encontramos esa foto.");

        return error;
    }
}
