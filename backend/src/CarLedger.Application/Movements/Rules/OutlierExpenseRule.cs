namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// An expense above <see cref="Factor"/> times the vehicle's average is checked with the user (KB §14).
/// Below <see cref="MinPreviousExpenses"/> earlier expenses there is no average to compare with.
/// </summary>
public class OutlierExpenseRule
{
    public decimal Factor { get; set; }

    public int MinPreviousExpenses { get; set; }
}
