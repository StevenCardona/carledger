using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseCategories;

public sealed class ListExpenseCategoriesUseCase(
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IValidator<ListExpenseCategoriesInput> validator) : IListExpenseCategoriesUseCase
{
    public async Task<Result<ListExpenseCategoriesOutput>> ExecuteAsync(
        ListExpenseCategoriesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListExpenseCategoriesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var categories = await categoryReadRepository.ListAsync(
            category => category.IsActive,
            cancellationToken);
        var items = categories
            .OrderBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .Select(category => new CatalogExpenseCategoryItem
            {
                Id = category.Id,
                Code = category.Code,
                Name = category.Name,
                Group = category.Group
            })
            .ToArray();

        return Result<ListExpenseCategoriesOutput>.Success(
            new ListExpenseCategoriesOutput { Items = items });
    }
}
