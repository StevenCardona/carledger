namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Statuses for historic import jobs (design B-11).</summary>
public static class ImportStatuses
{
    public const string Preview = "preview";
    public const string Confirmed = "confirmed";
    public const string Failed = "failed";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Preview,
        Confirmed,
        Failed
    };
}

/// <summary>Row movement types accepted in import files.</summary>
public static class ImportRowTypes
{
    public const string Expense = "gasto";
    public const string Fuel = "tanqueo";
    public const string Income = "ingreso";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Expense,
        Fuel,
        Income
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
