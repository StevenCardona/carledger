namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Closed set of attachment type codes.</summary>
public static class AttachmentTypes
{
    public const string Invoice = "invoice";
    public const string Document = "document";

    public const string VehiclePhoto = "vehicle_photo";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Invoice,
        Document,
        VehiclePhoto
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
