using CarLedger.WebServices.Application.Imports.Models;

namespace CarLedger.WebServices.Application.Imports.UseCases.ConfirmHistoricImport;

public sealed class ConfirmHistoricImportOutput
{
    public required ImportPreviewItem Import { get; init; }

    public required int CreatedCount { get; init; }
}
