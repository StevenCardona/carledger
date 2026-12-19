namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Status values for <c>pending_items.status</c>.</summary>
public static class PendingItemStatuses
{
    public const string Pending = "pending";
    public const string Done = "done";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Pending,
        Done
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}

/// <summary>Computed urgency of a pending item (never persisted).</summary>
public static class PendingUrgencies
{
    public const string Ok = "ok";
    public const string DueSoon = "due_soon";
    public const string Overdue = "overdue";
}

/// <summary>Defaults for pending item notification windows (design UX-05).</summary>
public static class PendingItemDefaults
{
    public const int NotifyDaysBefore = 30;
    public const int NotifyKmBefore = 500;
    public const int TitleMaxLength = 80;
}
