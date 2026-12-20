namespace CarLedger.Application.Profile;

/// <summary>
/// What is stored (encrypted) in a cédula document: the fields as text, exactly as printed or as the user confirmed them.
/// </summary>
public record IdCardFields(string? DocumentNumber, string? LastNames, string? FirstNames, string? BirthDate);
