using CarLedger.Application.Shared.Documents;

namespace CarLedger.Application.Vehicles.UseCases.AddVehiclePhoto;

public record AddVehiclePhotoInput(UploadedFile? File);
