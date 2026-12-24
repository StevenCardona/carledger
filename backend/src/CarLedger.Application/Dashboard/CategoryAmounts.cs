using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// Groups what was spent by expense category, with the category names, largest first.
/// </summary>
public static class CategoryAmounts
{
    public static async Task<List<CategoryAmountOutput>> ByCategoryAsync(
        IReadOnlyRepository<ExpenseCategory> categories,
        IEnumerable<VehicleMoney> money,
        CancellationToken cancellationToken)
    {
        Dictionary<string, string> names = await categories.Query()
            .ToDictionaryAsync(category => category.Code, category => category.Name, cancellationToken);

        List<CategoryAmountOutput> amounts = money
            .Where(item => !item.IsReceived)
            .GroupBy(item => item.CategoryCode ?? VehicleMoneyReader.OtherCategory)
            .Select(group => new CategoryAmountOutput(group.Key, names.GetValueOrDefault(group.Key) ?? group.Key, group.Sum(item => item.Amount)))
            .Where(amount => amount.Amount > 0)
            .OrderByDescending(amount => amount.Amount)
            .ThenBy(amount => amount.Code)
            .ToList();

        return amounts;
    }
}
