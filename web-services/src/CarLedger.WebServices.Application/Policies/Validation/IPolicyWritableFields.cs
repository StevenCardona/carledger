namespace CarLedger.WebServices.Application.Policies.Validation;

/// <summary>Fields shared by create and update policy inputs.</summary>
public interface IPolicyWritableFields
{
    /// <summary>Existing insurer provider; alternative to <see cref="InsurerProviderName"/>.</summary>
    Guid? InsurerProviderId { get; }

    /// <summary>Free-text insurer; found or created with type <c>insurer</c>.</summary>
    string? InsurerProviderName { get; }

    string PolicyType { get; }

    string? PolicyNumber { get; }

    string? CoverageNotes { get; }

    decimal PremiumTotal { get; }

    string? Currency { get; }

    /// <summary><c>single</c> (default) or <c>installments</c>.</summary>
    string? PaymentMode { get; }

    int? InstallmentsCount { get; }

    decimal? InstallmentAmount { get; }

    DateOnly StartsOn { get; }

    DateOnly EndsOn { get; }
}
