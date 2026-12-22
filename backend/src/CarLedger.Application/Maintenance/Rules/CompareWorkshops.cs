namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// Compares workshops for one maintenance type (KB §8.3): the latest price at each workshop; with at least two
/// workshops and a difference of at least the threshold over the cheaper price, the dearest and the cheapest are shown.
/// </summary>
public static class CompareWorkshops
{
    public static WorkshopComparison? For(IEnumerable<WorkshopPrice> prices, decimal minDifference)
    {
        List<WorkshopPrice> latestPerWorkshop = prices
            .GroupBy(price => price.WorkshopId)
            .Select(sameWorkshop => sameWorkshop
                .OrderByDescending(price => price.Date)
                .ThenByDescending(price => price.CreatedAt)
                .First())
            .ToList();
        if (latestPerWorkshop.Count < 2)
        {
            return null;
        }

        WorkshopPrice expensive = latestPerWorkshop.OrderByDescending(price => price.Price).ThenBy(price => price.WorkshopName).First();
        WorkshopPrice cheap = latestPerWorkshop.OrderBy(price => price.Price).ThenBy(price => price.WorkshopName).First();
        decimal difference = expensive.Price - cheap.Price;
        bool isWorthShowing = cheap.Price > 0 && difference / cheap.Price >= minDifference;
        if (!isWorthShowing)
        {
            return null;
        }

        WorkshopComparison comparison = new(
            expensive.WorkshopId,
            expensive.WorkshopName,
            expensive.Price,
            cheap.WorkshopId,
            cheap.WorkshopName,
            cheap.Price,
            difference);

        return comparison;
    }
}
