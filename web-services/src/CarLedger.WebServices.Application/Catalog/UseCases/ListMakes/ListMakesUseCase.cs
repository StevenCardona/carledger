using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;

public sealed class ListMakesUseCase(
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IValidator<ListMakesInput> validator) : IListMakesUseCase
{
    public async Task<Result<ListMakesOutput>> ExecuteAsync(
        ListMakesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListMakesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var makes = await makeReadRepository.ListAsync(cancellationToken: cancellationToken);
        var items = makes
            .OrderBy(make => make.Name, StringComparer.OrdinalIgnoreCase)
            .Select(make => new CatalogMakeItem
            {
                Id = make.Id,
                Code = make.Code,
                Name = make.Name
            })
            .ToArray();

        return Result<ListMakesOutput>.Success(new ListMakesOutput { Items = items });
    }
}
