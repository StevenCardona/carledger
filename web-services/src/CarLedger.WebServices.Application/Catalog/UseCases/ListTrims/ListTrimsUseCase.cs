using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListTrims;

public sealed class ListTrimsUseCase(
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IValidator<ListTrimsInput> validator) : IListTrimsUseCase
{
    public async Task<Result<ListTrimsOutput>> ExecuteAsync(
        ListTrimsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListTrimsOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var model = await modelReadRepository.GetByIdAsync(input.ModelId, cancellationToken);
        if (model is null)
        {
            return Result<ListTrimsOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("MODEL_NOT_FOUND", "Model was not found."));
        }

        var trims = await trimReadRepository.ListAsync(
            trim => trim.ModelId == input.ModelId,
            cancellationToken);

        var items = trims
            .OrderBy(trim => trim.Name, StringComparer.OrdinalIgnoreCase)
            .Select(trim => new CatalogTrimItem
            {
                Id = trim.Id,
                ModelId = trim.ModelId,
                Code = trim.Code,
                Name = trim.Name,
                ProductionStartYear = trim.ProductionStartYear,
                ProductionEndYear = trim.ProductionEndYear,
                Engine = trim.Engine,
                DisplacementCc = trim.DisplacementCc,
                FuelType = trim.FuelType,
                Transmission = trim.Transmission,
                OfficialConsumptionKmPerGallon = trim.OfficialConsumptionKmPerGallon
            })
            .ToArray();

        return Result<ListTrimsOutput>.Success(new ListTrimsOutput { Items = items });
    }
}
