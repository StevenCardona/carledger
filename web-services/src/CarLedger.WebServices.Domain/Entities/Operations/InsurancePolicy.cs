using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>Insurance policy for a vehicle (design B-05).</summary>
public sealed class InsurancePolicy : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid? InsurerProviderId { get; set; }

    public Provider? InsurerProvider { get; set; }

    public string PolicyType { get; set; } = InsurancePolicyTypes.Other;

    public string? PolicyNumber { get; set; }

    public string? CoverageNotes { get; set; }

    public Money PremiumTotal { get; set; } = new(0);

    public string PaymentMode { get; set; } = InsurancePaymentModes.Single;

    public int? InstallmentsCount { get; set; }

    public decimal? InstallmentAmount { get; set; }

    public DateOnly StartsOn { get; set; }

    public DateOnly EndsOn { get; set; }

    public string Status { get; set; } = InsurancePolicyStatuses.Active;

    public Guid? CreatedByUserId { get; set; }
}
