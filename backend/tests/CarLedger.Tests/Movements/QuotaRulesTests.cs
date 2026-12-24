using CarLedger.Application.Movements.Rules;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Tests.Movements;

public class QuotaRulesTests
{
    private const WeekDays MondayToSaturday = WeekDays.Monday | WeekDays.Tuesday | WeekDays.Wednesday
        | WeekDays.Thursday | WeekDays.Friday | WeekDays.Saturday;

    [Fact]
    public void DailyMondayToSaturday_OnThe10th_WithOneNotPaidAndOneNotApplicable_Paid6AndOwes1()
    {
        // November 2026 starts on a Sunday: from the 1st to the 10th there are 8 days from Monday to Saturday.
        QuotaPlan plan = new(QuotaFrequency.Daily, MondayToSaturday, new DateOnly(2026, 11, 1), null, null, 90_000m);
        List<QuotaEvent> events =
        [
            Event(new DateOnly(2026, 11, 3), QuotaEntryType.NotPaid, 90_000m),
            Event(new DateOnly(2026, 11, 4), QuotaEntryType.NotApplicable, null)
        ];

        QuotaStanding standing = CalculateQuotaStanding.On(plan, events, new DateOnly(2026, 11, 10));

        Assert.Equal(6 * 90_000m, standing.PaidBetween(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 10)));
        Assert.Equal(90_000m, standing.Balance);
        Assert.Equal(7, standing.QuotasCounted);
        Assert.Equal([new DateOnly(2026, 11, 3)], standing.OwedDates);
    }

    [Fact]
    public void MonthlyOutgoingQuota_CountsAsPaidEachMonth_WithoutAnyEntry()
    {
        QuotaPlan plan = new(QuotaFrequency.Monthly, MondayToSaturday, new DateOnly(2026, 9, 15), null, null, 250_000m);

        QuotaStanding standing = CalculateQuotaStanding.On(plan, [], new DateOnly(2026, 12, 20));

        Assert.Equal(250_000m, standing.PaidBetween(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31)));
        Assert.Equal(250_000m, standing.PaidBetween(new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 31)));
        Assert.Equal(4, standing.QuotasCounted);
        Assert.Equal(0, standing.Balance);
    }

    [Fact]
    public void AmountChangedFromADate_KeepsEarlierPeriodsAtTheOldAmount()
    {
        QuotaPlan plan = new(QuotaFrequency.Weekly, MondayToSaturday, new DateOnly(2026, 11, 2), null, null, 100_000m);
        List<QuotaEvent> events = [Event(new DateOnly(2026, 11, 16), QuotaEntryType.AmountChange, 120_000m)];

        QuotaStanding standing = CalculateQuotaStanding.On(plan, events, new DateOnly(2026, 11, 30));

        Assert.Equal([100_000m, 100_000m, 120_000m, 120_000m, 120_000m], standing.Periods.Select(period => period.Amount));
        Assert.Equal(120_000m, standing.CurrentAmount);
    }

    [Fact]
    public void PausedDays_AreNotDueNorCounted()
    {
        QuotaPlan plan = new(QuotaFrequency.Daily, MondayToSaturday, new DateOnly(2026, 11, 2), null, null, 90_000m);
        List<QuotaEvent> events =
        [
            Event(new DateOnly(2026, 11, 5), QuotaEntryType.Pause, null),
            Event(new DateOnly(2026, 11, 9), QuotaEntryType.Resume, null)
        ];

        QuotaStanding standing = CalculateQuotaStanding.On(plan, events, new DateOnly(2026, 11, 10));

        Assert.Equal(5, standing.QuotasCounted);
        Assert.Equal(3, standing.Periods.Count(period => period.State == QuotaPeriodState.Paused));
    }

    [Fact]
    public void PartialPayment_LeavesTheRestOwed_AndAPaymentOfDebtClearsIt()
    {
        QuotaPlan plan = new(QuotaFrequency.Daily, MondayToSaturday, new DateOnly(2026, 11, 2), null, null, 90_000m);
        List<QuotaEvent> partial = [Event(new DateOnly(2026, 11, 3), QuotaEntryType.PartialPayment, 50_000m)];
        List<QuotaEvent> paidBack = [.. partial, Event(new DateOnly(2026, 11, 6), QuotaEntryType.DebtPayment, 40_000m)];

        QuotaStanding owing = CalculateQuotaStanding.On(plan, partial, new DateOnly(2026, 11, 7));
        QuotaStanding settled = CalculateQuotaStanding.On(plan, paidBack, new DateOnly(2026, 11, 7));

        Assert.Equal(40_000m, owing.Balance);
        Assert.Equal(0, settled.Balance);
        Assert.Empty(settled.OwedDates);
        Assert.Equal(6 * 90_000m, settled.PaidBetween(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30)));
    }

    [Fact]
    public void Forgiveness_LowersTheBalance_OldestOwedFirst()
    {
        QuotaPlan plan = new(QuotaFrequency.Daily, MondayToSaturday, new DateOnly(2026, 11, 2), null, null, 90_000m);
        List<QuotaEvent> events =
        [
            Event(new DateOnly(2026, 11, 2), QuotaEntryType.NotPaid, 90_000m),
            Event(new DateOnly(2026, 11, 3), QuotaEntryType.NotPaid, 90_000m),
            Event(new DateOnly(2026, 11, 4), QuotaEntryType.Forgiveness, 90_000m)
        ];

        QuotaStanding standing = CalculateQuotaStanding.On(plan, events, new DateOnly(2026, 11, 5));

        Assert.Equal(90_000m, standing.Balance);
        Assert.Equal([new DateOnly(2026, 11, 3)], standing.OwedDates);
    }

    [Fact]
    public void WithATotal_StopsAtTheLastQuota()
    {
        QuotaPlan plan = new(QuotaFrequency.Monthly, MondayToSaturday, new DateOnly(2026, 8, 1), null, 3, 500_000m);

        QuotaStanding standing = CalculateQuotaStanding.On(plan, [], new DateOnly(2026, 12, 20));

        Assert.Equal(3, standing.QuotasCounted);
        Assert.True(standing.IsComplete);
        Assert.Equal(3, standing.Periods.Count);
    }

    [Fact]
    public void DueDates_MonthlyOnThe31st_UseTheMonthsLastDay_AndBiweeklyEvery14Days()
    {
        QuotaPlan monthly = new(QuotaFrequency.Monthly, MondayToSaturday, new DateOnly(2026, 1, 31), null, null, 1m);
        QuotaPlan biweekly = new(QuotaFrequency.Biweekly, MondayToSaturday, new DateOnly(2026, 11, 2), null, null, 1m);

        List<DateOnly> monthlyDates = CalculateQuotaDueDates.Until(monthly, new DateOnly(2026, 3, 31));
        List<DateOnly> biweeklyDates = CalculateQuotaDueDates.Until(biweekly, new DateOnly(2026, 11, 30));

        Assert.Equal([new DateOnly(2026, 1, 31), new DateOnly(2026, 2, 28), new DateOnly(2026, 3, 31)], monthlyDates);
        Assert.Equal([new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 30)], biweeklyDates);
    }

    [Fact]
    public void EndedQuota_HasNoPeriodsAfterItsEnd()
    {
        QuotaPlan plan = new(QuotaFrequency.Weekly, MondayToSaturday, new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 10), null, 100_000m);

        QuotaStanding standing = CalculateQuotaStanding.On(plan, [], new DateOnly(2026, 12, 20));

        Assert.Equal(2, standing.QuotasCounted);
    }

    [Fact]
    public void MonthlyResult_TaxiShowsProfitOrLoss_PersonalCarWithIncomeShowsNetCost()
    {
        VehicleUse taxi = CalculateMonthlyResult.UseOf(Modality.Taxi);
        VehicleUse personalCar = CalculateMonthlyResult.UseOf(Modality.PersonalUse);

        MonthlyResult profit = CalculateMonthlyResult.For(taxi, 3_000_000m, 2_000_000m);
        MonthlyResult loss = CalculateMonthlyResult.For(taxi, 1_000_000m, 1_500_000m);
        MonthlyResult netCost = CalculateMonthlyResult.For(personalCar, 200_000m, 1_000_000m);
        MonthlyResult none = CalculateMonthlyResult.For(personalCar, 0m, 1_000_000m);

        Assert.Equal((MonthlyResultKind.Profit, 1_000_000m), (profit.Kind, profit.Amount));
        Assert.Equal((MonthlyResultKind.Loss, 500_000m), (loss.Kind, loss.Amount));
        Assert.Equal((MonthlyResultKind.NetCost, 800_000m), (netCost.Kind, netCost.Amount));
        Assert.Equal(-800_000m, netCost.LeftOver);
        Assert.Equal(MonthlyResultKind.None, none.Kind);
    }

    private static QuotaEvent Event(DateOnly date, QuotaEntryType type, decimal? amount)
    {
        QuotaEvent quotaEvent = new(Guid.NewGuid(), date, type, amount, DateTimeOffset.UtcNow);

        return quotaEvent;
    }
}
