using CarLedger.Application.Legal.Rules;
using CarLedger.Models.Legal;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Legal;

/// <summary>
/// Fixtures per city and modality against the real rule files (normativa §2 matrix).
/// </summary>
public class ResolveLegalRulesTests
{
    private static readonly DateOnly Today = new(2026, 12, 21);

    [Fact]
    public void AMotorcycleInBarranquilla_HasSoatRtmAndVehicleTax()
    {
        LegalVehicleProfile moto = Profile(VehicleType.Motorcycle, ServiceType.Private, Modality.PersonalUse, "08", "08001", displacementCc: 150);

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, moto, Today);

        Assert.Equal([ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.VehicleTax], Types(rules));
        Assert.Equal("national.rtm.motorcycle", rules.Single(rule => rule.Obligation == ObligationType.TechnicalInspection).Id);
    }

    [Fact]
    public void AMotorcycleUpTo125Cc_DoesNotPayVehicleTax()
    {
        LegalVehicleProfile moto = Profile(VehicleType.Motorcycle, ServiceType.Private, Modality.Delivery, "08", "08001", displacementCc: 125);

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, moto, Today);

        Assert.DoesNotContain(ObligationType.VehicleTax, Types(rules));
    }

    [Fact]
    public void APrivateCarInMedellin_HasSoatRtmAndVehicleTax()
    {
        LegalVehicleProfile car = Profile(VehicleType.Car, ServiceType.Private, Modality.PersonalUse, "05", "05001");

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, car, Today);

        Assert.Equal([ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.VehicleTax], Types(rules));
        Assert.Equal("national.rtm.private", rules.Single(rule => rule.Obligation == ObligationType.TechnicalInspection).Id);
    }

    [Fact]
    public void ATaxiInBogota_HasTrafficLightsPoliciesAndATwoYearOperationCard_ButNoVehicleTax()
    {
        LegalVehicleProfile taxi = Profile(VehicleType.Taxi, ServiceType.Public, Modality.Taxi, "11", "11001");

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, taxi, Today);

        Assert.Equal(
            [ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.TrafficLights, ObligationType.LiabilityPolicies, ObligationType.OperationCard],
            Types(rules));
        LegalRule operationCard = rules.Single(rule => rule.Obligation == ObligationType.OperationCard);
        Assert.Equal(24, operationCard.Effect.PeriodMonths);
        Assert.Equal(JurisdictionLevel.Municipality, rules.Single(rule => rule.Obligation == ObligationType.TrafficLights).Jurisdiction.Level);
    }

    [Fact]
    public void ATaxiInMedellin_PaysTheCirculationTax()
    {
        LegalVehicleProfile taxi = Profile(VehicleType.Taxi, ServiceType.Public, Modality.Taxi, "05", "05001");

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, taxi, Today);

        Assert.Contains(ObligationType.CirculationTax, Types(rules));
        Assert.DoesNotContain(ObligationType.TrafficLights, Types(rules));
    }

    [Fact]
    public void ASchoolBusetaInCali_HasPoliciesOperationCardAndPreventiveReview()
    {
        LegalVehicleProfile buseta = Profile(VehicleType.Minibus, ServiceType.Public, Modality.SpecialSchool, "76", "76001");

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, buseta, Today);

        Assert.Equal(
            [ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.LiabilityPolicies, ObligationType.OperationCard, ObligationType.PreventiveReview],
            Types(rules));
        Assert.Null(rules.Single(rule => rule.Obligation == ObligationType.OperationCard).Effect.PeriodMonths);
    }

    [Fact]
    public void ADumpTruckInBogota_HasTrafficLightsAndVehicleTaxWhenPrivate()
    {
        LegalVehicleProfile privateTruck = Profile(VehicleType.DumpTruck, ServiceType.Private, Modality.OwnCargo, "11", "11001");
        LegalVehicleProfile publicTruck = Profile(VehicleType.DumpTruck, ServiceType.Public, Modality.PublicCargo, "11", "11001");

        List<LegalRule> privateRules = ResolveLegalRules.Resolve(TestRules.Legal, privateTruck, Today);
        List<LegalRule> publicRules = ResolveLegalRules.Resolve(TestRules.Legal, publicTruck, Today);

        Assert.Equal([ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.VehicleTax, ObligationType.TrafficLights], Types(privateRules));
        Assert.Equal([ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.TrafficLights], Types(publicRules));
    }

    [Theory]
    [InlineData("2019-06-01", "national.useful-life.collective.law-2198")]
    [InlineData("2022-06-01", "national.useful-life.collective")]
    public void ACollective_GetsFourMoreYearsOfUsefulLifeWhenRegisteredBefore2021(string registrationDate, string expectedRuleId)
    {
        LegalVehicleProfile collective = Profile(
            VehicleType.Bus, ServiceType.Public, Modality.UrbanCollective, "11", "11001", registrationDate: DateOnly.Parse(registrationDate));

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, collective, Today);

        Assert.Equal(expectedRuleId, rules.Single(rule => rule.Obligation == ObligationType.UsefulLife).Id);
    }

    [Fact]
    public void ARuleInForceFromTomorrow_ChangesNothingToday()
    {
        LegalJurisdiction national = new() { Level = JurisdictionLevel.National, Name = "Colombia" };
        LegalRule current = new() { Id = "soat.current", Obligation = ObligationType.Soat, Jurisdiction = national };
        LegalRule next = new() { Id = "soat.next", Obligation = ObligationType.Soat, ValidFrom = Today.AddDays(1), Jurisdiction = national };
        LegalRules rules = new() { All = [next, current] };
        LegalVehicleProfile car = Profile(VehicleType.Car, ServiceType.Private, Modality.PersonalUse, "05", "05001");

        LegalRule today = Assert.Single(ResolveLegalRules.Resolve(rules, car, Today));
        LegalRule tomorrow = Assert.Single(ResolveLegalRules.Resolve(rules, car, Today.AddDays(1)));

        Assert.Equal("soat.current", today.Id);
        Assert.Equal("soat.next", tomorrow.Id);
    }

    private static List<ObligationType> Types(List<LegalRule> rules)
    {
        List<ObligationType> types = rules.Select(rule => rule.Obligation).ToList();

        return types;
    }

    private static LegalVehicleProfile Profile(
        VehicleType type,
        ServiceType service,
        Modality modality,
        string departmentDaneCode,
        string municipalityDaneCode,
        int? displacementCc = null,
        DateOnly? registrationDate = null)
    {
        VehicleGroup group = TestRules.Vehicle.Types.Single(rule => rule.Code == type).Group;
        LegalVehicleProfile profile = new(
            type, group, service, modality, displacementCc, 2020, registrationDate, departmentDaneCode, municipalityDaneCode);

        return profile;
    }
}
