namespace CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;

/// <summary>
/// Onboarding fields for PUT /users/me.
/// Body binds city/phone/consent; identity fields are filled by the Web API from the JWT.
/// </summary>
public sealed class UpdateCurrentUserInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? DisplayName { get; set; }

    public Guid CityId { get; set; }

    public string? Phone { get; set; }

    /// <summary>C1 — tratamiento de datos personales (obligatorio).</summary>
    public bool DataConsentGranted { get; set; }

    /// <summary>C2 — datos anónimos para comparativos (opcional; F1-07).</summary>
    public bool ConsentAggregateGranted { get; set; }
}
