using CarLedger.Application.Catalog.UseCases.GetVehicleTypes;
using CarLedger.Application.Catalog.UseCases.ListExpenseConcepts;
using CarLedger.Application.Catalog.UseCases.SearchMakeModels;
using CarLedger.Application.Catalog.UseCases.SearchMakes;
using CarLedger.Application.Catalog.UseCases.SearchMunicipalities;
using CarLedger.Application.Legal;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Legal.UseCases.GetDrivingRestriction;
using CarLedger.Application.Legal.UseCases.ListObligationHelp;
using CarLedger.Application.Legal.UseCases.ListObligations;
using CarLedger.Application.Legal.UseCases.RecordObligationPayment;
using CarLedger.Application.Movements;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Movements.UseCases.AddQuotaEntry;
using CarLedger.Application.Movements.UseCases.ChangeFixedQuota;
using CarLedger.Application.Movements.UseCases.CreateExpense;
using CarLedger.Application.Movements.UseCases.CreateFixedQuota;
using CarLedger.Application.Movements.UseCases.CreateFuelLog;
using CarLedger.Application.Movements.UseCases.CreateIncome;
using CarLedger.Application.Movements.UseCases.DeleteExpense;
using CarLedger.Application.Movements.UseCases.DeleteFuelLog;
using CarLedger.Application.Movements.UseCases.DeleteIncome;
using CarLedger.Application.Movements.UseCases.GetFixedQuotaPeriods;
using CarLedger.Application.Movements.UseCases.GetPersonQuotaSummary;
using CarLedger.Application.Movements.UseCases.GetReceiptFile;
using CarLedger.Application.Movements.UseCases.GetVehicleHistory;
using CarLedger.Application.Movements.UseCases.ListVehicleFixedQuotas;
using CarLedger.Application.Movements.UseCases.UpdateExpense;
using CarLedger.Application.Movements.UseCases.UpdateFixedQuota;
using CarLedger.Application.Movements.UseCases.UpdateFuelLog;
using CarLedger.Application.Movements.UseCases.UpdateIncome;
using CarLedger.Application.Movements.UseCases.UploadReceipt;
using CarLedger.Application.People;
using CarLedger.Application.People.UseCases.ActivatePerson;
using CarLedger.Application.People.UseCases.AssignPerson;
using CarLedger.Application.People.UseCases.CreatePerson;
using CarLedger.Application.People.UseCases.EndAssignment;
using CarLedger.Application.People.UseCases.GetPerson;
using CarLedger.Application.People.UseCases.GetPersonDocumentFile;
using CarLedger.Application.People.UseCases.InactivatePerson;
using CarLedger.Application.People.UseCases.ListPeople;
using CarLedger.Application.People.UseCases.ListVehicleAssignments;
using CarLedger.Application.People.UseCases.UpdatePerson;
using CarLedger.Application.People.UseCases.UploadPersonDocument;
using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.AcceptConsent;
using CarLedger.Application.Profile.UseCases.ConfirmIdCard;
using CarLedger.Application.Profile.UseCases.GetIdCard;
using CarLedger.Application.Profile.UseCases.GetIdCardFile;
using CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Application.Profile.UseCases.UpdateProfile;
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
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Application.Vehicles.UseCases.GetVehicleDocumentFile;
using CarLedger.Application.Vehicles.UseCases.GetVehiclePhotoFile;
using CarLedger.Application.Vehicles.UseCases.ListOdometerReadings;
using CarLedger.Application.Vehicles.UseCases.ListVehicleDocuments;
using CarLedger.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.Application.Vehicles.UseCases.ReadRegistrationCard;
using CarLedger.Application.Vehicles.UseCases.ReplaceRegistrationCard;
using CarLedger.Application.Vehicles.UseCases.SetCoverPhoto;
using CarLedger.Application.Vehicles.UseCases.UpdateVehicle;
using Microsoft.Extensions.DependencyInjection;

namespace CarLedger.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases. Each one is a concrete class injected straight into its controller.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, PromptSettings promptSettings, VehicleRules vehicleRules, DepreciationRules depreciationRules, LegalRules legalRules, MovementWarningRules movementWarningRules)
    {
        services.AddSingleton(promptSettings);
        services.AddSingleton(vehicleRules);
        services.AddSingleton(depreciationRules);
        services.AddSingleton(legalRules);
        services.AddSingleton(movementWarningRules);
        services.AddSingleton<AiJson>();
        services.AddScoped<DocumentFilePreparer>();
        services.AddScoped<IdentityCardReader>();
        services.AddScoped<DrivingLicenceReader>();
        services.AddScoped<PersonDetailReader>();
        services.AddScoped<RegistrationCardReader>();
        services.AddScoped<VehicleCatalogLookup>();
        services.AddScoped<VehicleObligationsReader>();
        services.AddScoped<FuelLogReader>();
        services.AddScoped<ExpenseReader>();
        services.AddScoped<ReceiptOwner>();
        services.AddScoped<IncomeReader>();
        services.AddScoped<FixedQuotaReader>();

        services.AddScoped<GetVehicleTypesUseCase>();
        services.AddScoped<SearchMunicipalitiesUseCase>();
        services.AddScoped<SearchMakesUseCase>();
        services.AddScoped<SearchMakeModelsUseCase>();
        services.AddScoped<ListExpenseConceptsUseCase>();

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

        services.AddScoped<CreatePersonUseCase>();
        services.AddScoped<UpdatePersonUseCase>();
        services.AddScoped<ListPeopleUseCase>();
        services.AddScoped<GetPersonUseCase>();
        services.AddScoped<InactivatePersonUseCase>();
        services.AddScoped<ActivatePersonUseCase>();
        services.AddScoped<UploadPersonDocumentUseCase>();
        services.AddScoped<GetPersonDocumentFileUseCase>();
        services.AddScoped<AssignPersonUseCase>();
        services.AddScoped<EndAssignmentUseCase>();
        services.AddScoped<ListVehicleAssignmentsUseCase>();

        services.AddScoped<CreateFuelLogUseCase>();
        services.AddScoped<UpdateFuelLogUseCase>();
        services.AddScoped<DeleteFuelLogUseCase>();
        services.AddScoped<CreateExpenseUseCase>();
        services.AddScoped<UpdateExpenseUseCase>();
        services.AddScoped<DeleteExpenseUseCase>();
        services.AddScoped<UploadReceiptUseCase>();
        services.AddScoped<GetReceiptFileUseCase>();
        services.AddScoped<GetVehicleHistoryUseCase>();
        services.AddScoped<CreateIncomeUseCase>();
        services.AddScoped<UpdateIncomeUseCase>();
        services.AddScoped<DeleteIncomeUseCase>();
        services.AddScoped<CreateFixedQuotaUseCase>();
        services.AddScoped<ListVehicleFixedQuotasUseCase>();
        services.AddScoped<UpdateFixedQuotaUseCase>();
        services.AddScoped<ChangeFixedQuotaUseCase>();
        services.AddScoped<AddQuotaEntryUseCase>();
        services.AddScoped<GetFixedQuotaPeriodsUseCase>();
        services.AddScoped<GetPersonQuotaSummaryUseCase>();

        return services;
    }
}
