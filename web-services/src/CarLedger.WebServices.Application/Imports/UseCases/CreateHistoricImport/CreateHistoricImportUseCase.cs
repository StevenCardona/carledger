using CarLedger.WebServices.Application.Imports.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Imports.UseCases.CreateHistoricImport;

/// <summary>
/// Parses a CSV file (max 500 rows, 2 MB), validates each row and stores a preview
/// (design B-11). Nothing is created until <c>confirm</c>.
/// </summary>
public sealed class CreateHistoricImportUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IRepository<HistoricImport> importRepository,
    IRepository<HistoricImportRow> rowRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateHistoricImportInput> validator) : ICreateHistoricImportUseCase
{
    public async Task<Result<CreateHistoricImportOutput>> ExecuteAsync(
        CreateHistoricImportInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateHistoricImportOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<CreateHistoricImportOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (denial is not null)
        {
            return Result<CreateHistoricImportOutput>.Failure(denial.Status, denial.Message);
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<CreateHistoricImportOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        if (!input.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
        {
            return Unprocessable(
                "FILE_TYPE_UNSUPPORTED",
                "Por ahora solo se aceptan archivos CSV. Guarda tu Excel como CSV e inténtalo de nuevo.");
        }

        if (input.Content.Length > CreateHistoricImportInput.MaxFileBytes)
        {
            return Unprocessable("FILE_TOO_LARGE", "El archivo supera los 2 MB.");
        }

        var document = ImportCsvParser.Parse(input.Content);
        var missing = ImportRowValidator.RequiredColumns
            .Where(column => !document.Headers.Contains(column))
            .ToArray();
        if (missing.Length > 0)
        {
            return Unprocessable(
                "COLUMNS_MISSING",
                $"Faltan columnas en el archivo: {string.Join(", ", missing)}. Usa la plantilla.");
        }

        if (document.Records.Count == 0)
        {
            return Unprocessable("FILE_WITHOUT_ROWS", "El archivo no tiene filas para importar.");
        }

        if (document.Records.Count > CreateHistoricImportInput.MaxRows)
        {
            return Unprocessable(
                "TOO_MANY_ROWS",
                $"El archivo tiene más de {CreateHistoricImportInput.MaxRows} filas. Divídelo en archivos más pequeños.");
        }

        var today = ColombiaCalendar.Today();
        var drafts = document.Records
            .Select(record => ImportRowValidator.Validate(record, today))
            .ToArray();

        var import = new HistoricImport
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicle.Id,
            CreatedByUserId = profile.Data.Id,
            FileName = Truncate(Path.GetFileName(input.FileName.Trim()), 255),
            Status = ImportStatuses.Preview,
            TotalRows = drafts.Length,
            ValidRows = drafts.Count(draft => draft.IsValid),
            InvalidRows = drafts.Count(draft => !draft.IsValid)
        };
        importRepository.Add(import);

        var rows = new List<HistoricImportRow>(drafts.Length);
        foreach (var draft in drafts)
        {
            var row = new HistoricImportRow
            {
                Id = Guid.NewGuid(),
                ImportId = import.Id,
                RowNumber = draft.RowNumber,
                EventDate = draft.Date,
                RowType = draft.RowType,
                ConceptCode = draft.ConceptCode,
                Amount = draft.Amount,
                OdometerKm = draft.OdometerKm,
                Gallons = draft.Gallons,
                Description = draft.Description,
                ProviderName = draft.ProviderName,
                IsValid = draft.IsValid,
                ErrorMessage = draft.Error
            };
            rows.Add(row);
            rowRepository.Add(row);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateHistoricImportOutput>.Success(new CreateHistoricImportOutput
        {
            Import = ImportMapper.ToPreview(import, rows)
        });
    }

    private static Result<CreateHistoricImportOutput> Unprocessable(string code, string message) =>
        Result<CreateHistoricImportOutput>.Failure(
            ResultStatus.UnprocessableEntity,
            new Message(code, message));

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
