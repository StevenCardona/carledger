using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.Legal;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Legal;

public class LegalCalculationsTests
{
    private static readonly DateOnly Today = new(2026, 12, 21);

    [Theory]
    [InlineData(VehicleType.Car, ServiceType.Private, "2024-03-15", "2029-03-15")]
    [InlineData(VehicleType.Motorcycle, ServiceType.Private, "2024-03-15", "2026-03-15")]
    [InlineData(VehicleType.Taxi, ServiceType.Public, "2024-03-15", "2026-03-15")]
    public void FirstRtm_IsCountedFromTheRegistrationDate(VehicleType type, ServiceType service, string registered, string expected)
    {
        LegalRule rtm = Rtm(type, service, DateOnly.Parse(registered), out LegalVehicleProfile vehicle);

        DateOnly? firstDueDate = CalculateObligationDueDate.FirstDueDate(rtm, vehicle);

        Assert.Equal(DateOnly.Parse(expected), firstDueDate);
    }

    [Fact]
    public void FirstRtm_OfAPrivateCarRegisteredBeforeTheLaw_HasNoDate()
    {
        LegalRule rtm = Rtm(VehicleType.Car, ServiceType.Private, new DateOnly(2023, 5, 18), out LegalVehicleProfile vehicle);

        DateOnly? firstDueDate = CalculateObligationDueDate.FirstDueDate(rtm, vehicle);

        Assert.Null(firstDueDate);
    }

    [Fact]
    public void NextDueDate_AfterAPayment_IsThePeriodOrTheDateTheUserWrote()
    {
        LegalRule soat = TestRules.Legal.All.Single(rule => rule.Id == "national.soat");
        DateOnly paidOn = new(2026, 12, 1);

        DateOnly? byPeriod = CalculateObligationDueDate.NextDueDateAfterPayment(soat, paidOn, null);
        DateOnly? byUser = CalculateObligationDueDate.NextDueDateAfterPayment(soat, paidOn, new DateOnly(2027, 11, 30));

        Assert.Equal(new DateOnly(2027, 12, 1), byPeriod);
        Assert.Equal(new DateOnly(2027, 11, 30), byUser);
    }

    [Theory]
    [InlineData(15, ObligationStatus.DueSoon)]
    [InlineData(10, ObligationStatus.UpToDate)]
    public void Status_OfASoatDueIn12Days_DependsOnTheAlertLeadDays(int alertLeadDays, ObligationStatus expected)
    {
        ObligationStatus status = CalculateObligationStatus.Calculate(Today.AddDays(12), Today, alertLeadDays);

        Assert.Equal(expected, status);
    }

    [Fact]
    public void Status_IsOverdueAfterTheDueDateAndNoDataWithoutOne()
    {
        Assert.Equal(ObligationStatus.Overdue, CalculateObligationStatus.Calculate(Today.AddDays(-1), Today, 15));
        Assert.Equal(ObligationStatus.NoData, CalculateObligationStatus.Calculate(null, Today, 15));
    }

    [Fact]
    public void MonthlyCost_OfASoatOf447300_Is37000()
    {
        LegalRule soat = TestRules.Legal.All.Single(rule => rule.Id == "national.soat");
        LegalRule tax = TestRules.Legal.All.Single(rule => rule.Id == "national.vehicle-tax");

        decimal? monthlyCost = CalculateLegalMonthlyCost.Calculate(
            [new LegalCostItem(soat, Today.AddMonths(-1), 447_300m), new LegalCostItem(tax, null, null)], Today);

        Assert.Equal(37_000m, monthlyCost);
    }

    [Fact]
    public void MonthlyCost_SpreadsATwoYearPaymentAndIgnoresPaymentsOlderThanAYear()
    {
        LegalRule operationCard = TestRules.Legal.All.Single(rule => rule.Id == "national.operation-card.taxi");
        LegalRule soat = TestRules.Legal.All.Single(rule => rule.Id == "national.soat");

        decimal? monthlyCost = CalculateLegalMonthlyCost.Calculate(
            [new LegalCostItem(operationCard, Today.AddMonths(-2), 240_000m), new LegalCostItem(soat, Today.AddMonths(-13), 447_300m)], Today);

        Assert.Equal(10_000m, monthlyCost);
    }

    [Fact]
    public void MonthlyCost_WithoutAnyKnownCost_IsNoData()
    {
        LegalRule soat = TestRules.Legal.All.Single(rule => rule.Id == "national.soat");

        decimal? monthlyCost = CalculateLegalMonthlyCost.Calculate([new LegalCostItem(soat, null, null)], Today);

        Assert.Null(monthlyCost);
    }

    private static LegalRule Rtm(VehicleType type, ServiceType service, DateOnly registrationDate, out LegalVehicleProfile vehicle)
    {
        VehicleGroup group = TestRules.Vehicle.Types.Single(rule => rule.Code == type).Group;
        Modality modality = service == ServiceType.Public ? Modality.Taxi : Modality.PersonalUse;
        vehicle = new LegalVehicleProfile(type, group, service, modality, 150, 2024, registrationDate, "05", "05001");

        List<LegalRule> rules = ResolveLegalRules.Resolve(TestRules.Legal, vehicle, Today);
        LegalRule rtm = rules.Single(rule => rule.Obligation == ObligationType.TechnicalInspection);

        return rtm;
    }
}
