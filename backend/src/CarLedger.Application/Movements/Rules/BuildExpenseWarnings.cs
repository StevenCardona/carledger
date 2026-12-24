namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Soft warning of an expense (KB §14): more than the configured times the vehicle's average expense.
/// </summary>
public static class BuildExpenseWarnings
{
    public static List<MovementWarning> For(decimal amount, IReadOnlyCollection<decimal> previousAmounts, MovementWarningRules rules)
    {
        List<MovementWarning> warnings = [];
        bool hasAverage = previousAmounts.Count >= rules.OutlierExpense.MinPreviousExpenses;
        if (!hasAverage)
        {
            return warnings;
        }

        decimal average = previousAmounts.Average();
        if (amount > average * rules.OutlierExpense.Factor)
        {
            warnings.Add(new MovementWarning(
                "expense.outlier",
                "Este gasto es mucho más alto de lo que sueles gastar en este vehículo. Revisa el monto."));
        }

        return warnings;
    }
}
