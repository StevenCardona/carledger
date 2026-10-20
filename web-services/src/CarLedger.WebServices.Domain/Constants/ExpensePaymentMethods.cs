namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>expenses.payment_method</c>.</summary>
public static class ExpensePaymentMethods
{
    public const string Cash = "cash";
    public const string Card = "card";
    public const string Transfer = "transfer";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Cash,
        Card,
        Transfer,
        Other
    };

    public static bool IsValid(string? value) =>
        value is null
        || (!string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant()));

    public static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
}
