using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Catalog.UseCases.ListExpenseConcepts;

/// <summary>
/// The expense concepts the user can pick, grouped by category in catalog order.
/// </summary>
public class ListExpenseConceptsUseCase(IReadOnlyRepository<ExpenseCategory> categories)
{
    public async Task<IReadOnlyList<ExpenseCategoryOutput>> ExecuteAsync(CancellationToken cancellationToken)
    {
        List<ExpenseCategory> all = await categories.Query()
            .Include(category => category.Concepts)
            .OrderBy(category => category.SortOrder)
            .ToListAsync(cancellationToken);

        List<ExpenseCategoryOutput> output = all
            .Select(category => new ExpenseCategoryOutput(
                category.Code,
                category.Name,
                category.Concepts
                    .Where(concept => concept.IsUserSelectable)
                    .OrderBy(concept => concept.SortOrder)
                    .Select(concept => new ExpenseConceptOutput(concept.Id, concept.Code, concept.Name, concept.RequiresDescription))
                    .ToList()))
            .Where(category => category.Concepts.Count > 0)
            .ToList();

        return output;
    }
}
