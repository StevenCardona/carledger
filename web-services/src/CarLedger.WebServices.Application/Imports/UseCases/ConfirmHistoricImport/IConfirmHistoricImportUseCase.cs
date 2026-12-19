using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Imports.UseCases.ConfirmHistoricImport;

public interface IConfirmHistoricImportUseCase
{
    Task<Result<ConfirmHistoricImportOutput>> ExecuteAsync(
        ConfirmHistoricImportInput input,
        CancellationToken cancellationToken);
}
