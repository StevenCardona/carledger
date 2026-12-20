namespace CarLedger.Application.Vehicles;

/// <summary>
/// What the vehicle form starts from. <see cref="Fields"/> holds what the AI read: the form shows those locked and
/// leaves editable the ones that are null. <see cref="UnreadFields"/> lists the must-match fields the AI could not
/// read: with any of them the vehicle cannot be created, so the user takes another photo.
/// </summary>
public record CardReadingOutput(
    Guid ReadingId,
    RegistrationCardFields Fields,
    IReadOnlyList<VehicleTypeOption> TypeOptions,
    Guid? SuggestedMunicipalityId,
    string? SuggestedMunicipalityName,
    IReadOnlyList<string> UnreadFields);
