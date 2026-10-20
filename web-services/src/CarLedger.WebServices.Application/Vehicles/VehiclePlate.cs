namespace CarLedger.WebServices.Application.Vehicles;

internal static class VehiclePlate
{
    public static string Normalize(string plate) =>
        string.Concat(plate.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
}
