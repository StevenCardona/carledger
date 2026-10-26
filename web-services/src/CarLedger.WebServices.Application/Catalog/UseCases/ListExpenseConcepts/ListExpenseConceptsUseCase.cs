using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseConcepts;

/// <summary>Static list of the seven expense concepts with Spanish labels (design §6.3).</summary>
public sealed class ListExpenseConceptsUseCase(
    IValidator<ListExpenseConceptsInput> validator) : IListExpenseConceptsUseCase
{
    public async Task<Result<ListExpenseConceptsOutput>> ExecuteAsync(
        ListExpenseConceptsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListExpenseConceptsOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var items = ExpenseConceptCodes.All
            .Select(concept => new CatalogExpenseConceptItem
            {
                Code = concept.Code,
                Label = concept.Label,
                CategoryCode = concept.CategoryCode
            })
            .ToArray();

        return Result<ListExpenseConceptsOutput>.Success(new ListExpenseConceptsOutput { Items = items });
    }
}
