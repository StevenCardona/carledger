using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Imports.UseCases.CreateHistoricImport;

public interface ICreateHistoricImportUseCase
{
    Task<Result<CreateHistoricImportOutput>> ExecuteAsync(
        CreateHistoricImportInput input,
        CancellationToken cancellationToken);
}
