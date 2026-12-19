using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Expenses;

/// <summary>Maps an expense concept to its (derived) category and enforces the "no fuel here" rule.</summary>
internal static class ExpenseConceptResolver
{
    public static Message FuelNotAllowed() =>
        new("FUEL_NOT_ALLOWED", ExpenseConceptCodes.FuelNotAllowedMessage);

    public static async Task<Result<ExpenseCategory>> ResolveAsync(
        IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
        string conceptCode,
        CancellationToken cancellationToken)
    {
        if (ExpenseConceptCodes.IsFuel(conceptCode))
        {
            return Result<ExpenseCategory>.Failure(ResultStatus.UnprocessableEntity, FuelNotAllowed());
        }

        var categoryCode = ExpenseConceptCodes.CategoryCodeFor(conceptCode);
        if (categoryCode is null)
        {
            return Result<ExpenseCategory>.Failure(
                ResultStatus.ValidationError,
                new Message("CONCEPT_INVALID", "conceptCode is not valid."));
        }

        var categories = await categoryReadRepository.ListAsync(
            category => category.Code == categoryCode && category.IsActive,
            cancellationToken);
        var category = categories.FirstOrDefault();
        if (category is null)
        {
            return Result<ExpenseCategory>.Failure(
                ResultStatus.ValidationError,
                new Message("CATEGORY_NOT_FOUND", "Expense category was not found."));
        }

        return Result<ExpenseCategory>.Success(category);
    }
}
