"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { useQuery } from "@tanstack/react-query";
import { useQueryState } from "nuqs";
import Link from "next/link";

import { getDashboard } from "@/features/home/api/get-dashboard";
import {
  HOME_FLEET_SCOPE,
  homeMonthParser,
  homePeriodModeParser,
  homeVehicleIdParser,
  homeYearParser,
} from "@/features/home/constants/home-query-parsers";
import {
  expensesComparisonPhrase,
  incomesComparisonPhrase,
  resultComparisonPhrase,
} from "@/features/home/lib/comparison-phrases";
import { HomeDashboardView } from "@/features/home/home-dashboard.view";
import { useUpcomingPendingItems } from "@/features/pendientes/hooks/use-upcoming-pending-items";
import { getMovements } from "@/features/vehicles/shared/api/get-movements";
import {
  DASHBOARD_QUERY_KEY,
  MOVEMENTS_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { useVehicles } from "@/features/vehicles/shared/hooks/use-vehicles";
import { mapPendingItemToRow } from "@/features/vehicles/shared/lib/map-pending-item";
import {
  colombiaParts,
  formatPeriodLabel,
} from "@/features/vehicles/shared/lib/colombia-period";
import { APP_ROUTES } from "@/shared/layout/navigation";

/**
 * Smart home dashboard powered by GET /dashboard (DB-01…DB-10).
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

  const vehiclesQuery = useVehicles(true);
  const vehicles = vehiclesQuery.data ?? [];

  useEffect(() => {
    if (vehiclesQuery.isLoading || vehicles.length === 0) {
      return;
    }
    const validSingle = vehicles.some((item) => item.id === vehicleId);
    if (!validSingle && vehicleId !== HOME_FLEET_SCOPE) {
      void setVehicleId(HOME_FLEET_SCOPE);
    }
  }, [setVehicleId, vehicleId, vehicles, vehiclesQuery.isLoading]);

  const scopeVehicleId =
    vehicleId === HOME_FLEET_SCOPE ? null : vehicleId || null;

  const today = colombiaParts();
  const canGoNext =
    periodMode === "year"
      ? year < today.year
      : year < today.year || (year === today.year && month < today.month);

  const dashboardQuery = useQuery({
    queryKey: [
      ...DASHBOARD_QUERY_KEY,
      scopeVehicleId ?? "all",
      periodMode,
      year,
      month,
    ],
    queryFn: () =>
      getDashboard({
        vehicleId: scopeVehicleId,
        period: periodMode,
        year,
        month: periodMode === "month" ? month : undefined,
      }),
    enabled: !vehiclesQuery.isLoading,
  });

  const movementsQuery = useQuery({
    queryKey: [
      ...MOVEMENTS_QUERY_KEY,
      "home",
      scopeVehicleId ?? "all",
      periodMode,
      year,
      month,
    ],
    queryFn: () =>
      getMovements({
        vehicleId: scopeVehicleId,
        from: dashboardQuery.data?.period.from,
        to: dashboardQuery.data?.period.to,
        limit: 7,
      }),
    enabled: Boolean(dashboardQuery.data),
  });

  const upcomingQuery = useUpcomingPendingItems(scopeVehicleId, 3, true);

  const [retryTick, setRetryTick] = useState(0);
  useEffect(() => {
    if (retryTick === 0) {
      return;
    }
    void dashboardQuery.refetch();
    void movementsQuery.refetch();
    void upcomingQuery.refetch();
    void vehiclesQuery.refetch();
  }, [retryTick]); // eslint-disable-line react-hooks/exhaustive-deps

  const periodLabel = formatPeriodLabel(periodMode, year, month);

  const pendingRows = useMemo(
    () =>
      (upcomingQuery.data ?? []).map((item) => {
        const row = mapPendingItemToRow(item);
        return {
          id: row.id,
          title: row.title,
          vehicleLabel: row.vehicleLabel,
          dueLabel: row.dueLabel,
          statusLabel: row.statusLabel,
          urgency: row.urgency,
        };
      }),
    [upcomingQuery.data],
  );

  const yearOptions = useMemo(() => {
    const years: number[] = [];
    for (let y = today.year; y >= today.year - 5; y -= 1) {
      years.push(y);
    }
    return years;
  }, [today.year]);

  const status = useMemo(() => {
    if (vehiclesQuery.isLoading || dashboardQuery.isLoading) {
      return "loading" as const;
    }
    if (vehicles.length === 0) {
      return "empty_vehicles" as const;
    }
    if (vehiclesQuery.isError || dashboardQuery.isError) {
      return "error" as const;
    }
    const totals = dashboardQuery.data?.totals;
    if (
      totals &&
      totals.expenses === 0 &&
      totals.incomes === 0 &&
      totals.kmTotal === 0
    ) {
      return "empty_period" as const;
    }
    return "success" as const;
  }, [
    dashboardQuery.data?.totals,
    dashboardQuery.isError,
    dashboardQuery.isLoading,
    vehicles.length,
    vehiclesQuery.isError,
    vehiclesQuery.isLoading,
  ]);

  const dashboard = dashboardQuery.data;
  const comparison = dashboard?.totals.comparison;
  const expenseDelta =
    comparison?.available === true
      ? expensesComparisonPhrase(
          comparison.expensesDelta,
          comparison.previousLabel,
        )
      : null;
  const incomeDelta =
    comparison?.available === true
      ? incomesComparisonPhrase(
          comparison.incomesDelta,
          comparison.previousLabel,
        )
      : null;
  const resultDelta =
    comparison?.available === true
      ? resultComparisonPhrase(
          dashboard?.totals.resultKind,
          comparison.resultDelta,
          comparison.previousLabel,
        )
      : null;

  function shiftPeriod(delta: number): void {
    if (periodMode === "year") {
      const next = year + delta;
      if (next > today.year) {
        return;
      }
      void setYear(next);
      return;
    }
    let nextMonth = month + delta;
    let nextYear = year;
    if (nextMonth < 1) {
      nextMonth = 12;
      nextYear -= 1;
    } else if (nextMonth > 12) {
      nextMonth = 1;
      nextYear += 1;
    }
    if (
      nextYear > today.year ||
      (nextYear === today.year && nextMonth > today.month)
    ) {
      return;
    }
    void setYear(nextYear);
    void setMonth(nextMonth);
  }

  return (
    <HomeDashboardView
      status={status}
      vehicles={vehicles}
      selectedVehicleId={vehicleId}
      onVehicleChange={(next) => {
        void setVehicleId(next);
      }}
      periodMode={periodMode}
      onPeriodModeChange={(mode) => {
        void setPeriodMode(mode);
      }}
      periodLabel={periodLabel}
      onPrevPeriod={() => shiftPeriod(-1)}
      onNextPeriod={() => shiftPeriod(1)}
      canGoNext={canGoNext}
      year={year}
      month={month}
      yearOptions={yearOptions}
      onYearChange={(next) => {
        void setYear(next);
      }}
      onMonthChange={(next) => {
        void setMonth(next);
      }}
      dashboard={dashboard ?? null}
      expenseDeltaLabel={expenseDelta}
      incomeDeltaLabel={incomeDelta}
      resultDeltaLabel={resultDelta}
      movements={movementsQuery.data?.items ?? []}
      pendingRows={pendingRows}
      pendientesHref={
        scopeVehicleId
          ? `${APP_ROUTES.pendientes}?vehicleId=${scopeVehicleId}`
          : APP_ROUTES.pendientes
      }
      vehiclesHref={APP_ROUTES.vehicles}
      onRetry={() => setRetryTick((tick) => tick + 1)}
      addVehicleHref={APP_ROUTES.vehicleNew}
      emptyVehiclesCta={
        <Link
          href={APP_ROUTES.vehicleNew}
          className="inline-flex min-h-11 items-center justify-center rounded-xl bg-primary px-4 text-sm font-semibold text-primary-foreground"
        >
          Agregar vehículo
        </Link>
      }
    />
  );
}
