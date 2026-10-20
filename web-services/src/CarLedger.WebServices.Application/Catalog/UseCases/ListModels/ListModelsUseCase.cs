using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListModels;

public sealed class ListModelsUseCase(
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IValidator<ListModelsInput> validator) : IListModelsUseCase
{
    public async Task<Result<ListModelsOutput>> ExecuteAsync(
        ListModelsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListModelsOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var make = await makeReadRepository.GetByIdAsync(input.MakeId, cancellationToken);
        if (make is null)
        {
            return Result<ListModelsOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("MAKE_NOT_FOUND", "Make was not found."));
        }

        var models = await modelReadRepository.ListAsync(
            model => model.MakeId == input.MakeId,
            cancellationToken);

        var items = models
            .OrderBy(model => model.Name, StringComparer.OrdinalIgnoreCase)
            .Select(model => new CatalogModelItem
            {
                Id = model.Id,
                MakeId = model.MakeId,
                Code = model.Code,
                Name = model.Name
            })
            .ToArray();

        return Result<ListModelsOutput>.Success(new ListModelsOutput { Items = items });
    }
}
