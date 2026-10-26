using CarLedger.WebServices.Application.Imports.Models;

namespace CarLedger.WebServices.Application.Imports.UseCases.CreateHistoricImport;

public sealed class CreateHistoricImportOutput
{
    public required ImportPreviewItem Import { get; init; }
}
