namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>insurance_policies.policy_type</c> (design B-05).</summary>
public static class InsurancePolicyTypes
{
    public const string Soat = "soat";
    public const string AllRisk = "all_risk";
    public const string CivilLiability = "civil_liability";
    public const string Life = "life";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Soat,
        AllRisk,
        CivilLiability,
        Life,
        Other
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}

/// <summary>Payment modes for insurance policies.</summary>
public static class InsurancePaymentModes
{
    public const string Single = "single";
    public const string Installments = "installments";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Single,
        Installments
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}

/// <summary>Lifecycle statuses for insurance policies.</summary>
public static class InsurancePolicyStatuses
{
    public const string Active = "active";
    public const string Expired = "expired";
    public const string Cancelled = "cancelled";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Active,
        Expired,
        Cancelled
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
