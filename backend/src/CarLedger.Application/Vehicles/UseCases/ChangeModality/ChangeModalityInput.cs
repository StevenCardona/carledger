using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.UseCases.ChangeModality;

/// <summary>
/// What the vehicle does from <see cref="ValidFrom"/> (today when it is not sent), with the extra data that modality asks for.
/// </summary>
public record ChangeModalityInput(
    Modality? Modality,
    ModalityDetails? ModalityDetails,
    DateOnly? ValidFrom);
