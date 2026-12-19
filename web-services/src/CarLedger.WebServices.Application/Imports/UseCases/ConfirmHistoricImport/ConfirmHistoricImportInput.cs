namespace CarLedger.WebServices.Application.Imports.UseCases.ConfirmHistoricImport;

public sealed class ConfirmHistoricImportInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid ImportId { get; set; }
}
