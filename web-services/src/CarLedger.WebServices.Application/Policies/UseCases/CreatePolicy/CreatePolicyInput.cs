using CarLedger.WebServices.Application.Policies.Validation;

namespace CarLedger.WebServices.Application.Policies.UseCases.CreatePolicy;

public sealed class CreatePolicyInput : IPolicyWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public Guid? InsurerProviderId { get; set; }

    public string? InsurerProviderName { get; set; }

    public required string PolicyType { get; set; }

    public string? PolicyNumber { get; set; }

    public string? CoverageNotes { get; set; }

    public decimal PremiumTotal { get; set; }

    public string? Currency { get; set; }

    public string? PaymentMode { get; set; }

    public int? InstallmentsCount { get; set; }

    public decimal? InstallmentAmount { get; set; }

    public DateOnly StartsOn { get; set; }

    public DateOnly EndsOn { get; set; }
}