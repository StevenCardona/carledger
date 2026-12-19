namespace CarLedger.WebServices.Application.Policies.Models;

/// <summary>Insurance policy projection (design B-05).</summary>
public sealed class PolicyItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public Guid? InsurerProviderId { get; init; }

    public required string PolicyType { get; init; }

    public string? PolicyNumber { get; init; }

    public string? CoverageNotes { get; init; }

    public required decimal PremiumTotal { get; init; }

    public required string PaymentMode { get; init; }

    public int? InstallmentsCount { get; init; }

    public decimal? InstallmentAmount { get; init; }

    public required DateOnly StartsOn { get; init; }

    public required DateOnly EndsOn { get; init; }

    public required string Status { get; init; }

    /// <summary>Sum of the expenses linked to this policy (<c>expenses.policy_id</c>).</summary>
    public required decimal PaidAmount { get; init; }

    public required string Currency { get; init; }
}
