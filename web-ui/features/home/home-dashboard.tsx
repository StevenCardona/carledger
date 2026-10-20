"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { useQueries, useQuery } from "@tanstack/react-query";
import { useQueryState } from "nuqs";

import {
  HOME_FLEET_SCOPE,
  homeMonthParser,
  homePeriodModeParser,
  homeVehicleIdParser,
  homeYearParser,
} from "@/features/home/constants/home-query-parsers";
import { useVehiclePeriodExpenses } from "@/features/home/hooks/use-vehicle-period-expenses";
import { useVehiclePeriodIncomes } from "@/features/home/hooks/use-vehicle-period-incomes";
import {
  buildCategoryBreakdown,
  buildMonthlyCategoryBreakdown,
} from "@/features/home/lib/category-breakdown";
import {
  formatPercentDelta,
  resolvePreviousReportRange,
} from "@/features/home/lib/period-compare";
import {
  HomeDashboardView,
  type HomeDashboardStatus,
  type IFleetVehicleRow,
} from "@/features/home/home-dashboard.view";
import { getVehicleReminders } from "@/features/vehicles/shared/api/get-vehicle-reminders";
import { getVehicleSummary } from "@/features/vehicles/shared/api/get-vehicle-summary";
import { getVehicleExpenses } from "@/features/vehicles/shared/api/get-vehicle-expenses";
import { getVehicleIncomes } from "@/features/vehicles/shared/api/get-vehicle-incomes";
import {
  VEHICLE_EXPENSES_QUERY_KEY,
  VEHICLE_INCOMES_QUERY_KEY,
  VEHICLE_REMINDERS_QUERY_KEY,
  VEHICLE_SUMMARY_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { useVehicles } from "@/features/vehicles/shared/hooks/use-vehicles";
import { mapReminderToRow } from "@/features/vehicles/shared/lib/map-reminder-to-row";
import {
  colombiaParts,
  formatPeriodLabel,
  resolveReportRange,
  type ReportPeriodMode,
} from "@/features/vehicles/shared/lib/colombia-period";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import type { IVehicleSummaryApiItem } from "@/features/vehicles/shared/types/vehicle-summary";
import { APP_ROUTES } from "@/shared/layout/navigation";

function emptySummary(
  from: string,
  to: string,
  currency = "COP",
): IVehicleSummaryApiItem {
  return {
    from,
    to,
    totalExpenses: 0,
    totalIncomes: 0,
    profit: 0,
    currency,
    kmDriven: 0,
    costPerKm: null,
    fuelConsumptionKmPerGallon: null,
  };
}

function aggregateSummaries(
  items: readonly IVehicleSummaryApiItem[],
  from: string,
  to: string,
): IVehicleSummaryApiItem {
  if (items.length === 0) {
    return emptySummary(from, to);
  }
  const totalExpenses = items.reduce((sum, item) => sum + item.totalExpenses, 0);
  const totalIncomes = items.reduce((sum, item) => sum + item.totalIncomes, 0);
  const kmDriven = items.reduce((sum, item) => sum + item.kmDriven, 0);
  const fuelWeighted = items.reduce(
    (acc, item) => {
      if (
        item.fuelConsumptionKmPerGallon != null &&
        item.kmDriven > 0
      ) {
        return {
          weighted: acc.weighted + item.fuelConsumptionKmPerGallon * item.kmDriven,
          km: acc.km + item.kmDriven,
        };
      }
      return acc;
    },
    { weighted: 0, km: 0 },
  );
  return {
    from,
    to,
    totalExpenses,
    totalIncomes,
    profit: totalIncomes - totalExpenses,
    currency: items[0]?.currency ?? "COP",
    kmDriven,
    costPerKm: kmDriven > 0 ? totalExpenses / kmDriven : null,
    fuelConsumptionKmPerGallon:
      fuelWeighted.km > 0 ? fuelWeighted.weighted / fuelWeighted.km : null,
  };
}

/**
 * Smart home dashboard: fleet or single vehicle control view.
 */
export function HomeDashboard(): JSX.Element {
  const [vehicleId, setVehicleId] = useQueryState(
    "vehicleId",
    homeVehicleIdParser,
  );
  const [periodMode, setPeriodMode] = useQueryState(
    "period",
    homePeriodModeParser,
  );
  const [year, setYear] = useQueryState("year", homeYearParser);
  const [month, setMonth] = useQueryState("month", homeMonthParser);

  const [status, setStatus] = useState<HomeDashboardStatus>("loading");
  const [retryTick, setRetryTick] = useState(0);

  const vehiclesQuery = useVehicles(true);
  const vehicles = vehiclesQuery.data ?? [];

  useEffect(() => {
    if (vehiclesQuery.isLoading) {
      return;
    }
    if (vehicles.length === 0) {
      return;
    }
    const validSingle = vehicles.some((item) => item.id === vehicleId);
    if (!validSingle && vehicleId !== HOME_FLEET_SCOPE) {
      void setVehicleId(HOME_FLEET_SCOPE);
    }
  }, [setVehicleId, vehicleId, vehicles, vehiclesQuery.isLoading]);

  const selectedScope = useMemo(() => {
    if (vehicleId === HOME_FLEET_SCOPE) {
      return HOME_FLEET_SCOPE;
    }
    if (vehicles.some((item) => item.id === vehicleId)) {
      return vehicleId;
    }
    return HOME_FLEET_SCOPE;
  }, [vehicleId, vehicles]);

  const fleetMode = selectedScope === HOME_FLEET_SCOPE;
  const singleVehicleId = fleetMode ? null : selectedScope;

  const safeMonth = month >= 1 && month <= 12 ? month : colombiaParts().month;
  const range = resolveReportRange(periodMode, year, safeMonth);
  const previousRange = resolvePreviousReportRange(periodMode, year, safeMonth);
  const periodLabel = formatPeriodLabel(periodMode, year, safeMonth);

  const yearOptions = useMemo(() => {
    const currentYear = colombiaParts().year;
    return [currentYear, currentYear - 1, currentYear - 2, currentYear - 3];
  }, []);

  const vehicleIds = useMemo(
    () => (fleetMode ? vehicles.map((item) => item.id) : []),
    [fleetMode, vehicles],
  );

  const fleetSummaryQueries = useQueries({
    queries: vehicleIds.map((id) => ({
      queryKey: [...VEHICLE_SUMMARY_QUERY_KEY, id, range.from, range.to],
      enabled: fleetMode && vehicles.length > 0,
      queryFn: () => getVehicleSummary(id, range),
    })),
  });

  const fleetPrevSummaryQueries = useQueries({
    queries: vehicleIds.map((id) => ({
      queryKey: [
        ...VEHICLE_SUMMARY_QUERY_KEY,
        id,
        previousRange.from,
        previousRange.to,
      ],
      enabled: fleetMode && vehicles.length > 0,
      queryFn: () => getVehicleSummary(id, previousRange),
    })),
  });

  const fleetExpenseQueries = useQueries({
    queries: vehicleIds.map((id) => ({
      queryKey: [...VEHICLE_EXPENSES_QUERY_KEY, id, range.from, range.to],
      enabled: fleetMode && vehicles.length > 0,
      queryFn: () => getVehicleExpenses(id, range),
    })),
  });

  const fleetIncomeQueries = useQueries({
    queries: vehicleIds.map((id) => ({
      queryKey: [...VEHICLE_INCOMES_QUERY_KEY, id, range.from, range.to],
      enabled: fleetMode && vehicles.length > 0,
      queryFn: () => getVehicleIncomes(id, range),
    })),
  });

  const fleetReminderQueries = useQueries({
    queries: vehicleIds.map((id) => ({
      queryKey: [...VEHICLE_REMINDERS_QUERY_KEY, id],
      enabled: fleetMode && vehicles.length > 0,
      queryFn: () => getVehicleReminders(id),
    })),
  });

  const singleSummaryQuery = useQuery({
    queryKey: [
      ...VEHICLE_SUMMARY_QUERY_KEY,
      singleVehicleId,
      range.from,
      range.to,
    ],
    enabled: !fleetMode && Boolean(singleVehicleId),
    queryFn: () => getVehicleSummary(singleVehicleId!, range),
  });

  const singlePrevSummaryQuery = useQuery({
    queryKey: [
      ...VEHICLE_SUMMARY_QUERY_KEY,
      singleVehicleId,
      previousRange.from,
      previousRange.to,
    ],
    enabled: !fleetMode && Boolean(singleVehicleId),
    queryFn: () => getVehicleSummary(singleVehicleId!, previousRange),
  });

  const singleExpensesQuery = useVehiclePeriodExpenses(
    singleVehicleId,
    range.from,
    range.to,
    !fleetMode,
  );
  const singleIncomesQuery = useVehiclePeriodIncomes(
    singleVehicleId,
    range.from,
    range.to,
    !fleetMode,
  );

  const singleRemindersQuery = useQuery({
    queryKey: [...VEHICLE_REMINDERS_QUERY_KEY, singleVehicleId],
    enabled: !fleetMode && Boolean(singleVehicleId),
    queryFn: () => getVehicleReminders(singleVehicleId!),
  });

  const vehicleById = useMemo(() => {
    const map = new Map(vehicles.map((item) => [item.id, item]));
    return map;
  }, [vehicles]);

  const summary = useMemo((): IVehicleSummaryApiItem | null => {
    if (fleetMode) {
      if (fleetSummaryQueries.some((query) => query.isLoading)) {
        return null;
      }
      const items = fleetSummaryQueries
        .map((query) => query.data)
        .filter((item): item is IVehicleSummaryApiItem => Boolean(item));
      return aggregateSummaries(items, range.from, range.to);
    }
    return singleSummaryQuery.data ?? null;
  }, [fleetMode, fleetSummaryQueries, range.from, range.to, singleSummaryQuery.data]);

  const previousSummary = useMemo((): IVehicleSummaryApiItem | null => {
    if (fleetMode) {
      if (fleetPrevSummaryQueries.some((query) => query.isLoading)) {
        return null;
      }
      const items = fleetPrevSummaryQueries
        .map((query) => query.data)
        .filter((item): item is IVehicleSummaryApiItem => Boolean(item));
      return aggregateSummaries(items, previousRange.from, previousRange.to);
    }
    return singlePrevSummaryQuery.data ?? null;
  }, [
    fleetMode,
    fleetPrevSummaryQueries,
    previousRange.from,
    previousRange.to,
    singlePrevSummaryQuery.data,
  ]);

  const expenses = useMemo((): IVehicleExpenseApiItem[] => {
    if (fleetMode) {
      return fleetExpenseQueries
        .flatMap((query) => query.data ?? [])
        .sort((a, b) => b.date.localeCompare(a.date));
    }
    return [...(singleExpensesQuery.data ?? [])].sort((a, b) =>
      b.date.localeCompare(a.date),
    );
  }, [fleetExpenseQueries, fleetMode, singleExpensesQuery.data]);

  const incomes = useMemo((): IVehicleIncomeApiItem[] => {
    if (fleetMode) {
      return fleetIncomeQueries
        .flatMap((query) => query.data ?? [])
        .sort((a, b) => b.date.localeCompare(a.date));
    }
    return [...(singleIncomesQuery.data ?? [])].sort((a, b) =>
      b.date.localeCompare(a.date),
    );
  }, [fleetIncomeQueries, fleetMode, singleIncomesQuery.data]);

  const fleetRows = useMemo((): IFleetVehicleRow[] => {
    if (!fleetMode) {
      return [];
    }
    return vehicles
      .map((vehicle, index) => {
        const item = fleetSummaryQueries[index]?.data;
        if (!item) {
          return null;
        }
        return {
          vehicleId: vehicle.id,
          displayName: vehicle.displayName,
          plate: vehicle.plate,
          totalExpenses: item.totalExpenses,
          totalIncomes: item.totalIncomes,
          profit: item.profit,
          kmDriven: item.kmDriven,
          costPerKm: item.costPerKm,
          currency: item.currency,
        };
      })
      .filter((row): row is IFleetVehicleRow => Boolean(row))
      .sort((a, b) => b.profit - a.profit);
  }, [fleetMode, fleetSummaryQueries, vehicles]);

  const reminders = useMemo(() => {
    if (fleetMode) {
      return fleetReminderQueries
        .flatMap((query, index) => {
          const vehicle = vehicles[index];
          if (!vehicle || !query.data) {
            return [];
          }
          return query.data
            .filter((item) => item.status === "pending")
            .map((item) =>
              mapReminderToRow(item, vehicle.currentOdometer, {
                actionLabel: vehicle.plate,
                actionHref: `/vehicles/${vehicle.id}/reminders`,
              }),
            );
        })
        .slice(0, 8);
    }
    const vehicle = vehicles.find((item) => item.id === singleVehicleId);
    return (singleRemindersQuery.data ?? [])
      .filter((item) => item.status === "pending")
      .slice(0, 8)
      .map((item) =>
        mapReminderToRow(item, vehicle?.currentOdometer ?? 0, {
          actionLabel: "Ver",
          actionHref: singleVehicleId
            ? `/vehicles/${singleVehicleId}/reminders`
            : APP_ROUTES.vehicles,
        }),
      );
  }, [
    fleetMode,
    fleetReminderQueries,
    singleRemindersQuery.data,
    singleVehicleId,
    vehicles,
  ]);

  const categoryModel = useMemo(() => {
    if (periodMode === "year") {
      return buildMonthlyCategoryBreakdown(expenses, year);
    }
    return buildCategoryBreakdown(expenses, periodLabel);
  }, [expenses, periodLabel, periodMode, year]);

  const expenseDeltaLabel =
    summary && previousSummary
      ? formatPercentDelta(
          summary.totalExpenses,
          previousSummary.totalExpenses,
        )
      : null;
  const incomeDeltaLabel =
    summary && previousSummary
      ? formatPercentDelta(summary.totalIncomes, previousSummary.totalIncomes)
      : null;
  const profitDeltaLabel =
    summary && previousSummary
      ? formatPercentDelta(summary.profit, previousSummary.profit)
      : null;

  const periodLoading = fleetMode
    ? fleetSummaryQueries.some((query) => query.isLoading) ||
      fleetExpenseQueries.some((query) => query.isLoading) ||
      fleetIncomeQueries.some((query) => query.isLoading)
    : singleSummaryQuery.isLoading ||
      singleExpensesQuery.isLoading ||
      singleIncomesQuery.isLoading;

  const periodError = fleetMode
    ? fleetSummaryQueries.some((query) => query.isError) ||
      fleetExpenseQueries.some((query) => query.isError) ||
      fleetIncomeQueries.some((query) => query.isError)
    : singleSummaryQuery.isError ||
      singleExpensesQuery.isError ||
      singleIncomesQuery.isError;

  useEffect(() => {
    if (vehiclesQuery.isLoading) {
      setStatus("loading");
      return;
    }

    if (vehiclesQuery.isError) {
      setStatus(retryTick === 0 ? "error_retry" : "error");
      return;
    }

    if (vehicles.length === 0) {
      setStatus("empty_vehicles");
      return;
    }

    if (periodLoading) {
      setStatus("loading");
      return;
    }

    if (periodError) {
      setStatus(retryTick === 0 ? "error_retry" : "error");
      return;
    }

    const hasMovements = expenses.length > 0 || incomes.length > 0;
    setStatus(hasMovements ? "success" : "empty_period");
  }, [
    expenses.length,
    incomes.length,
    periodError,
    periodLoading,
    retryTick,
    vehicles.length,
    vehiclesQuery.isError,
    vehiclesQuery.isLoading,
  ]);

  const handleRetry = (): void => {
    setRetryTick((value) => value + 1);
    void vehiclesQuery.refetch();
    if (fleetMode) {
      for (const query of fleetSummaryQueries) {
        void query.refetch();
      }
      for (const query of fleetExpenseQueries) {
        void query.refetch();
      }
      for (const query of fleetIncomeQueries) {
        void query.refetch();
      }
      for (const query of fleetReminderQueries) {
        void query.refetch();
      }
    } else {
      void singleSummaryQuery.refetch();
      void singlePrevSummaryQuery.refetch();
      void singleExpensesQuery.refetch();
      void singleIncomesQuery.refetch();
      void singleRemindersQuery.refetch();
    }
  };

  return (
    <HomeDashboardView
      status={status}
      vehicles={vehicles}
      selectedVehicleId={selectedScope}
      isFleet={fleetMode}
      onVehicleChange={(id) => {
        void setVehicleId(id);
      }}
      periodMode={periodMode}
      onPeriodModeChange={(mode: ReportPeriodMode) => {
        void setPeriodMode(mode);
      }}
      year={year}
      month={safeMonth}
      onYearChange={(nextYear) => {
        void setYear(nextYear);
      }}
      onMonthChange={(nextMonth) => {
        void setMonth(nextMonth);
      }}
      periodLabel={periodLabel}
      yearOptions={yearOptions}
      summary={summary}
      expenseDeltaLabel={expenseDeltaLabel}
      incomeDeltaLabel={incomeDeltaLabel}
      profitDeltaLabel={profitDeltaLabel}
      fleetRows={fleetRows}
      expenses={expenses}
      incomes={incomes}
      expenseVehicleLabel={(expense) =>
        fleetMode
          ? vehicleById.get(expense.vehicleId)?.plate ?? null
          : null
      }
      incomeVehicleLabel={(income) =>
        fleetMode
          ? vehicleById.get(income.vehicleId)?.plate ?? null
          : null
      }
      categoryMonths={categoryModel.months}
      categoryLegend={categoryModel.legend}
      categoryShares={categoryModel.shares}
      reminders={reminders}
      onRetry={handleRetry}
    />
  );
}
