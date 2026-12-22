using CarLedger.Application.Catalog.UseCases.GetVehicleTypes;
using CarLedger.Application.Catalog.UseCases.SearchMakeModels;
using CarLedger.Application.Catalog.UseCases.SearchMakes;
using CarLedger.Application.Catalog.UseCases.SearchMunicipalities;
using CarLedger.Application.Legal;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Legal.UseCases.GetDrivingRestriction;
using CarLedger.Application.Legal.UseCases.ListObligationHelp;
using CarLedger.Application.Legal.UseCases.ListObligations;
using CarLedger.Application.Legal.UseCases.RecordObligationPayment;
using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.AcceptConsent;
using CarLedger.Application.Profile.UseCases.ConfirmIdCard;
using CarLedger.Application.Profile.UseCases.GetIdCard;
using CarLedger.Application.Profile.UseCases.GetIdCardFile;
using CarLedger.Application.Profile.UseCases.UploadIdCard;
using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.AddOdometerReading;
using CarLedger.Application.Vehicles.UseCases.AddVehiclePhoto;
using CarLedger.Application.Vehicles.UseCases.ChangeModality;
using CarLedger.Application.Vehicles.UseCases.CreateVehicle;
using CarLedger.Application.Vehicles.UseCases.DeleteVehiclePhoto;
using CarLedger.Application.Vehicles.UseCases.GetVehiclePhotoFile;
using CarLedger.Application.Vehicles.UseCases.SetCoverPhoto;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Application.Vehicles.UseCases.GetVehicleDocumentFile;
using CarLedger.Application.Vehicles.UseCases.ListOdometerReadings;
using CarLedger.Application.Vehicles.UseCases.ListVehicleDocuments;
using CarLedger.Application.Vehicles.UseCases.ReplaceRegistrationCard;
using CarLedger.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.Application.Vehicles.UseCases.UpdateVehicle;
using CarLedger.Application.Vehicles.UseCases.ReadRegistrationCard;
using CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Application.Profile.UseCases.UpdateProfile;
using Microsoft.Extensions.DependencyInjection;

namespace CarLedger.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases. Each one is a concrete class injected straight into its controller.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, PromptSettings promptSettings, VehicleRules vehicleRules, DepreciationRules depreciationRules, LegalRules legalRules)
    {
        services.AddSingleton(promptSettings);
        services.AddSingleton(vehicleRules);
        services.AddSingleton(depreciationRules);
        services.AddSingleton(legalRules);
        services.AddSingleton<AiJson>();
        services.AddScoped<DocumentFilePreparer>();
        services.AddScoped<IdentityCardReader>();
        services.AddScoped<RegistrationCardReader>();
        services.AddScoped<VehicleCatalogLookup>();
        services.AddScoped<VehicleObligationsReader>();

        services.AddScoped<GetVehicleTypesUseCase>();
        services.AddScoped<SearchMunicipalitiesUseCase>();
        services.AddScoped<SearchMakesUseCase>();
        services.AddScoped<SearchMakeModelsUseCase>();

        services.AddScoped<GetOrCreateCurrentUserUseCase>();
        services.AddScoped<GetProfileUseCase>();
        services.AddScoped<UpdateProfileUseCase>();
        services.AddScoped<AcceptConsentUseCase>();
        services.AddScoped<UploadIdCardUseCase>();
        services.AddScoped<ConfirmIdCardUseCase>();
        services.AddScoped<GetIdCardUseCase>();
        services.AddScoped<GetIdCardFileUseCase>();
        services.AddScoped<ReadRegistrationCardUseCase>();
        services.AddScoped<CreateVehicleUseCase>();
        services.AddScoped<ListVehiclesUseCase>();
        services.AddScoped<GetVehicleUseCase>();
        services.AddScoped<UpdateVehicleUseCase>();
        services.AddScoped<ChangeModalityUseCase>();
        services.AddScoped<AddOdometerReadingUseCase>();
        services.AddScoped<ListOdometerReadingsUseCase>();
        services.AddScoped<AddVehiclePhotoUseCase>();
        services.AddScoped<SetCoverPhotoUseCase>();
        services.AddScoped<DeleteVehiclePhotoUseCase>();
        services.AddScoped<GetVehiclePhotoFileUseCase>();
        services.AddScoped<ReplaceRegistrationCardUseCase>();
        services.AddScoped<ListVehicleDocumentsUseCase>();
        services.AddScoped<GetVehicleDocumentFileUseCase>();

        services.AddScoped<ListObligationsUseCase>();
        services.AddScoped<RecordObligationPaymentUseCase>();
        services.AddScoped<GetDrivingRestrictionUseCase>();
        services.AddScoped<ListObligationHelpUseCase>();

        return services;
    }
}
