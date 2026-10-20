using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListVehicleClasses;

public sealed class ListVehicleClassesUseCase(
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IValidator<ListVehicleClassesInput> validator) : IListVehicleClassesUseCase
{
    public async Task<Result<ListVehicleClassesOutput>> ExecuteAsync(
        ListVehicleClassesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleClassesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var classes = await classReadRepository.ListAsync(cancellationToken: cancellationToken);
        var items = classes
            .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Select(item => new CatalogVehicleClassItem
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Group = item.Group
            })
            .ToArray();

        return Result<ListVehicleClassesOutput>.Success(
            new ListVehicleClassesOutput { Items = items });
    }
}
