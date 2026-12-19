namespace CarLedger.WebServices.Application.Imports.UseCases.CreateHistoricImport;

public sealed class CreateHistoricImportInput
{
    public const int MaxFileBytes = 2 * 1024 * 1024;
    public const int MaxRows = 500;

    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    /// <summary>Original file name (only <c>.csv</c> is accepted for now).</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Raw file bytes (max 2 MB).</summary>
    public byte[] Content { get; set; } = [];
}
