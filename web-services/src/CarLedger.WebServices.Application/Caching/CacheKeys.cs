namespace CarLedger.WebServices.Application.Caching;

/// <summary>Product cache key fragments for F1-02 (adapter adds <c>cl:{env}:</c>).</summary>
public static class CacheKeys
{
    public static readonly TimeSpan CatalogTtl = TimeSpan.FromHours(24);
    public static readonly TimeSpan RulesTtl = TimeSpan.FromHours(24);
    public static readonly TimeSpan SummaryTtl = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan DashboardTtl = TimeSpan.FromMinutes(5);

    public static string Catalog(string kind) => $"catalog:{kind}";

    public static string Summary(Guid vehicleId, string periodKey) =>
        $"summary:{vehicleId:D}:{periodKey}";

    public static string Dashboard(Guid userId, string scopeKey, string periodKey) =>
        $"dashboard:{userId:D}:{scopeKey}:{periodKey}";

    public static string Rules(string type, Guid? cityId) =>
        $"rules:{type}:{(cityId is { } id ? id.ToString("D") : "none")}";

    public static string RulesPattern(string? type = null) =>
        type is null ? "rules:*" : $"rules:{type}:*";
}
