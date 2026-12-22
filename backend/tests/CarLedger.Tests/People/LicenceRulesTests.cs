using CarLedger.Application.People;
using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.People;

public class LicenceRulesTests
{
    private static readonly DateOnly Today = new(2026, 12, 21);

    [Theory]
    [InlineData(VehicleType.Minibus, ServiceType.Public, null, "B1", false)]
    [InlineData(VehicleType.Minibus, ServiceType.Public, null, "C2", true)]
    [InlineData(VehicleType.Minibus, ServiceType.Private, null, "B2", true)]
    [InlineData(VehicleType.Taxi, ServiceType.Public, null, "C1", true)]
    [InlineData(VehicleType.Car, ServiceType.Private, null, "C1", false)]
    [InlineData(VehicleType.Motorcycle, ServiceType.Private, 110, "A1", true)]
    [InlineData(VehicleType.Motorcycle, ServiceType.Private, 110, "A2", true)]
    [InlineData(VehicleType.Motorcycle, ServiceType.Private, 150, "A1", false)]
    [InlineData(VehicleType.DumpTruck, ServiceType.Public, null, "C1", false)]
    public void Category_FitsTheVehicleTypeAndService(VehicleType type, ServiceType service, int? displacementCc, string held, bool expected)
    {
        List<string> allowed = TestRules.Vehicle.FindLicenceCategories(type, service, displacementCc);

        bool fits = CheckLicenceCategory.Fits([new LicenceCategory { Category = held }], allowed);

        Assert.Equal(expected, fits);
    }

    [Fact]
    public void Category_WithoutRulesOrWithoutTheLicence_HasNothingToCompare()
    {
        List<string> motorTricyclePublic = TestRules.Vehicle.FindLicenceCategories(VehicleType.MotorTricycle, ServiceType.Public, null);
        List<string> taxi = TestRules.Vehicle.FindLicenceCategories(VehicleType.Taxi, ServiceType.Public, null);

        Assert.True(CheckLicenceCategory.Fits([new LicenceCategory { Category = "A1" }], motorTricyclePublic));
        Assert.True(CheckLicenceCategory.Fits([], taxi));
    }

    [Fact]
    public void Warnings_OfAB1DriverInASchoolBuseta_IncludeTheCategory()
    {
        Person driver = new() { FullName = "Pedro", LicenceCategories = [new LicenceCategory { Category = "B1" }] };
        Vehicle buseta = new() { Type = VehicleType.Minibus, Service = ServiceType.Public };

        List<AssignmentWarning> asDriver = BuildAssignmentWarnings.Build(driver, buseta, AssignmentRole.MainDriver, true, TestRules.Vehicle);
        List<AssignmentWarning> asHelper = BuildAssignmentWarnings.Build(driver, buseta, AssignmentRole.Helper, true, TestRules.Vehicle);

        Assert.Equal(["assignment.licence_category", "assignment.driver_elsewhere"], asDriver.Select(warning => warning.Code));
        Assert.Contains("C2", asDriver[0].Detail);
        Assert.Empty(asHelper);
    }

    [Fact]
    public void LicenceState_IsDecidedByTheEarliestExpiry()
    {
        List<LicenceCategory> categories =
        [
            new LicenceCategory { Category = "B1", ExpiryDate = Today.AddYears(5) },
            new LicenceCategory { Category = "C1", ExpiryDate = Today.AddDays(10) }
        ];

        LicenceState with15 = CalculateLicenceState.Calculate(categories, Today, 15);
        LicenceState with5 = CalculateLicenceState.Calculate(categories, Today, 5);
        LicenceState withoutDates = CalculateLicenceState.Calculate([new LicenceCategory { Category = "B1" }], Today, 15);

        Assert.Equal(ObligationStatus.DueSoon, with15.Status);
        Assert.Equal(Today.AddDays(10), with15.NextExpiry);
        Assert.Equal(ObligationStatus.UpToDate, with5.Status);
        Assert.Equal(ObligationStatus.NoData, withoutDates.Status);
    }
}
