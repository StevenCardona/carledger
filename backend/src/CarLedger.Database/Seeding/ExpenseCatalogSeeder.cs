using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Database.Seeding;

/// <summary>
/// Loads the expense categories and concepts (KB §7.2). Safe to run again: it matches by code.
/// </summary>
internal class ExpenseCatalogSeeder
{
    private sealed record ConceptSeed(string Code, string Name, bool IsUserSelectable = true, bool RequiresDescription = false);

    private sealed record CategorySeed(string Code, string Name, List<ConceptSeed> Concepts);

    private sealed record ExpenseCatalogSeed(List<CategorySeed> Categories);

    public async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        ExpenseCatalogSeed seed = await SeedDataReader.ReadAsync<ExpenseCatalogSeed>("expense-catalog.json", cancellationToken);

        Dictionary<string, ExpenseCategory> categories = await context.Set<ExpenseCategory>()
            .Include(category => category.Concepts)
            .ToDictionaryAsync(category => category.Code, cancellationToken);

        int categoryOrder = 0;
        foreach (CategorySeed categorySeed in seed.Categories)
        {
            categoryOrder++;

            bool categoryExists = categories.TryGetValue(categorySeed.Code, out ExpenseCategory? category);
            if (!categoryExists)
            {
                category = new ExpenseCategory { Code = categorySeed.Code };
                context.Add(category);
                categories[categorySeed.Code] = category;
            }

            category!.Name = categorySeed.Name;
            category.SortOrder = categoryOrder;

            int conceptOrder = 0;
            foreach (ConceptSeed conceptSeed in categorySeed.Concepts)
            {
                conceptOrder++;

                ExpenseConcept? concept = category.Concepts.SingleOrDefault(existing => existing.Code == conceptSeed.Code);
                if (concept is null)
                {
                    concept = new ExpenseConcept { Code = conceptSeed.Code, Category = category };
                    category.Concepts.Add(concept);
                }

                concept.Name = conceptSeed.Name;
                concept.SortOrder = conceptOrder;
                concept.IsUserSelectable = conceptSeed.IsUserSelectable;
                concept.RequiresDescription = conceptSeed.RequiresDescription;
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
