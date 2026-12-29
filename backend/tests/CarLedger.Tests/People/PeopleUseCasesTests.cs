using CarLedger.Application.Movements;
using CarLedger.Application.People;
using CarLedger.Application.People.UseCases.ActivatePerson;
using CarLedger.Application.People.UseCases.AssignPerson;
using CarLedger.Application.People.UseCases.CreatePerson;
using CarLedger.Application.People.UseCases.EndAssignment;
using CarLedger.Application.People.UseCases.InactivatePerson;
using CarLedger.Application.People.UseCases.ListPeople;
using CarLedger.Application.People.UseCases.ListVehicleAssignments;
using CarLedger.Application.People.UseCases.UpdatePerson;
using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.People;

public class PeopleUseCasesTests
{
    [Fact]
    public async Task Inactivate_EndsTheCurrentAssignmentsToday_AndKeepsThePersonAndTheHistory()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Inactivate_EndsTheCurrentAssignmentsToday_AndKeepsThePersonAndTheHistory));
        PersonDetailOutput person = (await scenario.CreateAsync(Input("Pedro Pérez"))).Value!;
        await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.MainDriver, BogotaClock.Today().AddDays(-30));

        Result<PersonDetailOutput> result = await scenario.InactivateAsync(person.Id);

        Assert.Null(result.Error);
        Assert.Equal(PersonStatus.Inactive, result.Value!.Status);
        PersonAssignmentOutput assignment = Assert.Single(result.Value.Assignments);
        Assert.Equal(("Cali", ServiceType.Public), (assignment.MunicipalityName, assignment.Service));
        Assert.Equal(BogotaClock.Today(), assignment.ValidTo);
        Assert.Equal(1, await scenario.Context.Set<Person>().CountAsync(saved => saved.Id == person.Id));
    }

    [Fact]
    public async Task Assignments_ShowTheCoverPhotoOfTheVehicle_AndNoneWithoutPhotos()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Assignments_ShowTheCoverPhotoOfTheVehicle_AndNoneWithoutPhotos));
        VehiclePhoto otherPhoto = new() { VehicleId = scenario.BusetaId, SortOrder = 0 };
        VehiclePhoto coverPhoto = new() { VehicleId = scenario.BusetaId, SortOrder = 1, IsCover = true };
        scenario.Context.AddRange(otherPhoto, coverPhoto);
        await scenario.Context.SaveChangesAsync();
        PersonDetailOutput person = (await scenario.CreateAsync(Input("Pedro Pérez"))).Value!;
        await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.MainDriver, BogotaClock.Today().AddDays(-30));
        await scenario.AssignAsync(person.Id, scenario.CarId, AssignmentRole.RelayDriver, BogotaClock.Today().AddDays(-10));

        PersonDetailOutput detail = (await scenario.InactivateAsync(person.Id)).Value!;

        PersonAssignmentOutput withPhotos = Assert.Single(detail.Assignments, assignment => assignment.VehicleId == scenario.BusetaId);
        PersonAssignmentOutput withoutPhotos = Assert.Single(detail.Assignments, assignment => assignment.VehicleId == scenario.CarId);
        Assert.Equal(coverPhoto.Id, withPhotos.CoverPhotoId);
        Assert.Null(withoutPhotos.CoverPhotoId);
    }

    [Fact]
    public async Task GenericClient_CannotBeEditedInactivatedOrActivated()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(GenericClient_CannotBeEditedInactivatedOrActivated));

        Result<PersonDetailOutput> edit = await scenario.UpdateAsync(scenario.GenericClientId, Input("Otro nombre"));
        Result<PersonDetailOutput> inactivate = await scenario.InactivateAsync(scenario.GenericClientId);
        Result<PersonDetailOutput> activate = await scenario.ActivateAsync(scenario.GenericClientId);

        Assert.Equal("person.generic_locked", edit.Error!.Code);
        Assert.Equal(ErrorType.Conflict, edit.Error.Type);
        Assert.Equal("person.generic_locked", inactivate.Error!.Code);
        Assert.Equal("person.generic_locked", activate.Error!.Code);
    }

    [Fact]
    public async Task Create_WithADocumentAnotherPersonHas_IsAConflict()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithADocumentAnotherPersonHas_IsAConflict));
        await scenario.CreateAsync(Input("Pedro") with { DocumentType = IdentityDocumentType.CitizenshipCard, DocumentNumber = "1020304" });

        Result<PersonDetailOutput> repeated = await scenario.CreateAsync(
            Input("Juan") with { DocumentType = IdentityDocumentType.CitizenshipCard, DocumentNumber = " 1020304 " });

        Assert.Equal("person.document_taken", repeated.Error!.Code);
        Person saved = await scenario.Context.Set<Person>().SingleAsync(person => person.FullName == "Pedro");
        Assert.NotNull(saved.DocumentNumberHash);
    }

    [Theory]
    [InlineData(" ", null, null, "person.name_required")]
    [InlineData("Pedro", null, "123", "person.document_incomplete")]
    [InlineData("Pedro", "Z9", null, "person.invalid_licence_category")]
    public async Task Create_WithWrongData_Fails(string fullName, string? category, string? documentNumber, string expectedCode)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithWrongData_Fails) + expectedCode);
        List<LicenceCategoryInput> categories = category is null ? [] : [new LicenceCategoryInput(category, null)];

        Result<PersonDetailOutput> result = await scenario.CreateAsync(
            Input(fullName) with { DocumentNumber = documentNumber, LicenceCategories = categories });

        Assert.Equal(expectedCode, result.Error!.Code);
    }

    [Fact]
    public async Task Assign_AB1DriverToABuseta_SavesItWithACategoryWarning()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Assign_AB1DriverToABuseta_SavesItWithACategoryWarning));
        PersonInput b1Driver = Input("Pedro") with { LicenceCategories = [new LicenceCategoryInput("b1", BogotaClock.Today().AddYears(3))] };
        PersonDetailOutput person = (await scenario.CreateAsync(b1Driver)).Value!;

        Result<AssignmentOutput> result = await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.MainDriver, null);

        Assert.Null(result.Error);
        Assert.Equal(BogotaClock.Today(), result.Value!.ValidFrom);
        Assert.Equal("assignment.licence_category", Assert.Single(result.Value.Warnings).Code);
    }

    [Fact]
    public async Task Assign_TheDriverOfAnotherVehicle_WarnsButSaves_AndTheSameVehicleTwiceIsAConflict()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Assign_TheDriverOfAnotherVehicle_WarnsButSaves_AndTheSameVehicleTwiceIsAConflict));
        PersonDetailOutput person = (await scenario.CreateAsync(Input("Pedro"))).Value!;
        await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.MainDriver, null);

        Result<AssignmentOutput> other = await scenario.AssignAsync(person.Id, scenario.CarId, AssignmentRole.RelayDriver, null);
        Result<AssignmentOutput> repeated = await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.Helper, null);

        Assert.Equal("assignment.driver_elsewhere", Assert.Single(other.Value!.Warnings).Code);
        Assert.Equal("assignment.already_assigned", repeated.Error!.Code);
    }

    [Fact]
    public async Task Assign_AnInactivePersonOrAnotherUsersVehicle_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Assign_AnInactivePersonOrAnotherUsersVehicle_Fails));
        PersonDetailOutput person = (await scenario.CreateAsync(Input("Pedro"))).Value!;
        await scenario.InactivateAsync(person.Id);

        Result<AssignmentOutput> inactive = await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.MainDriver, null);
        Result<AssignmentOutput> foreign = await scenario.AssignAsync(scenario.GenericClientId, Guid.NewGuid(), AssignmentRole.MainDriver, null);

        Assert.Equal("person.inactive", inactive.Error!.Code);
        Assert.Equal("vehicle.not_found", foreign.Error!.Code);
    }

    [Fact]
    public async Task End_MovesTheAssignmentToTheHistory_AndCannotEndTwice()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(End_MovesTheAssignmentToTheHistory_AndCannotEndTwice));
        PersonDetailOutput person = (await scenario.CreateAsync(Input("Pedro"))).Value!;
        AssignmentOutput assignment = (await scenario.AssignAsync(person.Id, scenario.BusetaId, AssignmentRole.MainDriver, BogotaClock.Today().AddDays(-5))).Value!;

        Result<AssignmentOutput> ended = await scenario.EndAsync(assignment.Id);
        Result<AssignmentOutput> again = await scenario.EndAsync(assignment.Id);
        Result<VehicleAssignmentsOutput> list = await scenario.ListAssignmentsAsync(scenario.BusetaId);

        Assert.Equal(BogotaClock.Today(), ended.Value!.ValidTo);
        Assert.Equal("assignment.already_ended", again.Error!.Code);
        Assert.Empty(list.Value!.Current);
        Assert.Equal(assignment.Id, Assert.Single(list.Value.History).Id);
    }

    [Fact]
    public async Task List_PutsTheGenericClientFirst_SearchesByName_AndShowsCurrentVehicles()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(List_PutsTheGenericClientFirst_SearchesByName_AndShowsCurrentVehicles));
        PersonDetailOutput pedro = (await scenario.CreateAsync(Input("Pedro Pérez"))).Value!;
        await scenario.CreateAsync(Input("Ana Gómez"));
        await scenario.AssignAsync(pedro.Id, scenario.BusetaId, AssignmentRole.MainDriver, null);
        VehiclePhoto otherPhoto = new() { VehicleId = scenario.BusetaId, SortOrder = 0 };
        VehiclePhoto coverPhoto = new() { VehicleId = scenario.BusetaId, SortOrder = 1, IsCover = true };
        scenario.Context.AddRange(otherPhoto, coverPhoto);
        await scenario.Context.SaveChangesAsync();

        PagedOutput<PersonListItemOutput> everyone = await scenario.ListAsync(new ListPeopleInput(null, null));
        PagedOutput<PersonListItemOutput> search = await scenario.ListAsync(new ListPeopleInput("pérez", null));

        Assert.Equal(["Cliente ocasional", "Ana Gómez", "Pedro Pérez"], everyone.Items.Select(item => item.FullName));
        PersonListItemOutput found = Assert.Single(search.Items);
        CurrentVehicleOutput vehicle = Assert.Single(found.CurrentVehicles);
        Assert.Equal(("XYZ123", "Cali", ServiceType.Public), (vehicle.Plate, vehicle.MunicipalityName, vehicle.Service));
        Assert.Equal(coverPhoto.Id, vehicle.CoverPhotoId);
    }

    private static PersonInput Input(string fullName)
    {
        PersonInput input = new(fullName, null, null, null, PersonRole.Driver, null, [], null);

        return input;
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid genericClientId, Guid busetaId, Guid carId)
    {
        public TestDbContext Context { get; } = context;

        public Guid GenericClientId { get; } = genericClientId;

        public Guid BusetaId { get; } = busetaId;

        public Guid CarId { get; } = carId;

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "76", Name = "Valle del Cauca" };
            Municipality municipality = new() { DaneCode = "76001", Name = "Cali", NormalizedName = "CALI", Department = department };
            User user = new() { ClerkUserId = "user_" + name, AlertLeadDays = 15 };
            context.Add(municipality);
            context.Add(user);
            Person genericClient = new() { UserId = user.Id, FullName = "Cliente ocasional", IsGenericClient = true };
            context.Add(genericClient);
            Vehicle buseta = NewVehicle(user.Id, municipality.Id, "XYZ123", VehicleType.Minibus, ServiceType.Public);
            Vehicle car = NewVehicle(user.Id, municipality.Id, "ABC123", VehicleType.Car, ServiceType.Private);
            context.Add(buseta);
            context.Add(car);
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, genericClient.Id, buseta.Id, car.Id);
        }

        public Task<Result<PersonDetailOutput>> CreateAsync(PersonInput input)
        {
            CreatePersonUseCase useCase = new(new Repository<Person>(Context), new UnitOfWork(Context), TestKeys.CreateProtector(), DetailReader());

            return useCase.ExecuteAsync(userId, input, CancellationToken.None);
        }

        public Task<Result<PersonDetailOutput>> UpdateAsync(Guid personId, PersonInput input)
        {
            UpdatePersonUseCase useCase = new(new Repository<Person>(Context), new UnitOfWork(Context), TestKeys.CreateProtector(), DetailReader());

            return useCase.ExecuteAsync(userId, personId, input, CancellationToken.None);
        }

        public Task<Result<PersonDetailOutput>> InactivateAsync(Guid personId)
        {
            InactivatePersonUseCase useCase = new(
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new Repository<FixedQuota>(Context),
                new UnitOfWork(Context),
                DetailReader());

            return useCase.ExecuteAsync(userId, personId, CancellationToken.None);
        }

        public Task<Result<PersonDetailOutput>> ActivateAsync(Guid personId)
        {
            ActivatePersonUseCase useCase = new(new Repository<Person>(Context), new UnitOfWork(Context), DetailReader());

            return useCase.ExecuteAsync(userId, personId, CancellationToken.None);
        }

        public Task<Result<AssignmentOutput>> AssignAsync(Guid personId, Guid vehicleId, AssignmentRole role, DateOnly? validFrom)
        {
            AssignPersonUseCase useCase = new(
                new Repository<Vehicle>(Context),
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new UnitOfWork(Context),
                TestRules.Vehicle);

            return useCase.ExecuteAsync(userId, vehicleId, new AssignPersonInput(personId, role, validFrom), CancellationToken.None);
        }

        public Task<Result<AssignmentOutput>> EndAsync(Guid assignmentId)
        {
            EndAssignmentUseCase useCase = new(
                new Repository<DriverAssignment>(Context), new Repository<Vehicle>(Context), new Repository<Person>(Context), new UnitOfWork(Context));

            return useCase.ExecuteAsync(userId, assignmentId, new EndAssignmentInput(null), CancellationToken.None);
        }

        public Task<Result<VehicleAssignmentsOutput>> ListAssignmentsAsync(Guid vehicleId)
        {
            ListVehicleAssignmentsUseCase useCase = new(new Repository<Vehicle>(Context), new Repository<DriverAssignment>(Context), TestRules.Vehicle);

            return useCase.ExecuteAsync(userId, vehicleId, CancellationToken.None);
        }

        public Task<PagedOutput<PersonListItemOutput>> ListAsync(ListPeopleInput input)
        {
            ListPeopleUseCase useCase = new(
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new Repository<User>(Context),
                new FixedQuotaReader(new Repository<FixedQuota>(Context), new Repository<FixedQuotaEntry>(Context)));

            return useCase.ExecuteAsync(userId, input, CancellationToken.None);
        }

        private PersonDetailReader DetailReader()
        {
            PersonDetailReader reader = new(
                new Repository<Person>(Context), new Repository<DriverAssignment>(Context), new Repository<Document>(Context), new Repository<User>(Context));

            return reader;
        }

        private static Vehicle NewVehicle(Guid userId, Guid municipalityId, string plate, VehicleType type, ServiceType service)
        {
            Vehicle vehicle = new()
            {
                UserId = userId,
                Plate = plate,
                Type = type,
                RuntClass = "BUSETA",
                Service = service,
                MakeName = "Chevrolet",
                LineName = "NPR",
                Year = 2020,
                RegistrationMunicipalityId = municipalityId
            };

            return vehicle;
        }
    }
}
