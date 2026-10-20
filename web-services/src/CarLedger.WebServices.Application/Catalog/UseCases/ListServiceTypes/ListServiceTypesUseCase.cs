using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListServiceTypes;

public sealed class ListServiceTypesUseCase(
    IReadOnlyRepository<VehicleServiceType> serviceTypeReadRepository,
    IValidator<ListServiceTypesInput> validator) : IListServiceTypesUseCase
{
    public async Task<Result<ListServiceTypesOutput>> ExecuteAsync(
        ListServiceTypesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListServiceTypesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var types = await serviceTypeReadRepository.ListAsync(cancellationToken: cancellationToken);
        var items = types
            .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Select(item => new CatalogServiceTypeItem
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name
            })
            .ToArray();

        return Result<ListServiceTypesOutput>.Success(
            new ListServiceTypesOutput { Items = items });
    }
}
