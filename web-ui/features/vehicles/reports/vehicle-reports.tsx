"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { useQueryState } from "nuqs";

import { useVehicles } from "@/features/vehicles/hooks/use-vehicles";
import {
  reportMonthParser,
  reportPeriodModeParser,
  reportVehicleIdParser,
  reportYearParser,
} from "@/features/vehicles/reports/constants/report-query-parsers";
import { useVehiclePeriodExpenses } from "@/features/vehicles/reports/hooks/use-vehicle-period-expenses";
import { useVehiclePeriodIncomes } from "@/features/vehicles/reports/hooks/use-vehicle-period-incomes";
import { useVehicleSummary } from "@/features/vehicles/reports/hooks/use-vehicle-summary";
import { buildCategoryBreakdown } from "@/features/vehicles/reports/lib/category-breakdown";
import {
  colombiaParts,
  formatPeriodLabel,
  resolveReportRange,
  type ReportPeriodMode,
} from "@/features/vehicles/reports/lib/colombia-period";
import {
  VehicleReportsView,
  type VehicleReportsStatus,
} from "@/features/vehicles/reports/vehicle-reports.view";

/**
 * Smart reports screen: vehicle + period selectors wired to summary and lists.
 */
export function VehicleReports(): JSX.Element {
  const [vehicleId, setVehicleId] = useQueryState(
    "vehicleId",
    reportVehicleIdParser,
  );
  const [periodMode, setPeriodMode] = useQueryState(
    "period",
    reportPeriodModeParser,
  );
  const [year, setYear] = useQueryState("year", reportYearParser);
  const [month, setMonth] = useQueryState("month", reportMonthParser);

  const [status, setStatus] = useState<VehicleReportsStatus>("loading");
  const [retryTick, setRetryTick] = useState(0);

  const vehiclesQuery = useVehicles(true);
  const vehicles = vehiclesQuery.data ?? [];

  const selectedVehicleId = useMemo(() => {
    if (vehicleId && vehicles.some((item) => item.id === vehicleId)) {
      return vehicleId;
    }
    return vehicles[0]?.id ?? null;
  }, [vehicleId, vehicles]);

  useEffect(() => {
    if (!selectedVehicleId) {
      return;
    }
    if (vehicleId !== selectedVehicleId) {
      void setVehicleId(selectedVehicleId);
    }
  }, [selectedVehicleId, setVehicleId, vehicleId]);

  const safeMonth = month >= 1 && month <= 12 ? month : colombiaParts().month;
  const range = resolveReportRange(periodMode, year, safeMonth);
  const periodLabel = formatPeriodLabel(periodMode, year, safeMonth);

  const yearOptions = useMemo(() => {
    const currentYear = colombiaParts().year;
    return [currentYear, currentYear - 1, currentYear - 2, currentYear - 3];
  }, []);

  const summaryQuery = useVehicleSummary(
    selectedVehicleId,
    range.from,
    range.to,
    Boolean(selectedVehicleId),
  );
  const expensesQuery = useVehiclePeriodExpenses(
    selectedVehicleId,
    range.from,
    range.to,
    Boolean(selectedVehicleId),
  );
  const incomesQuery = useVehiclePeriodIncomes(
    selectedVehicleId,
    range.from,
    range.to,
    Boolean(selectedVehicleId),
  );

  const expenses = expensesQuery.data ?? [];
  const incomes = incomesQuery.data ?? [];
  const summary = summaryQuery.data ?? null;

  const { months: categoryMonths, legend: categoryLegend } = useMemo(
    () => buildCategoryBreakdown(expenses, periodLabel),
    [expenses, periodLabel],
  );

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

    const periodLoading =
      summaryQuery.isLoading ||
      expensesQuery.isLoading ||
      incomesQuery.isLoading;
    if (periodLoading) {
      setStatus("loading");
      return;
    }

    if (
      summaryQuery.isError ||
      expensesQuery.isError ||
      incomesQuery.isError
    ) {
      setStatus(retryTick === 0 ? "error_retry" : "error");
      return;
    }

    const hasMovements = expenses.length > 0 || incomes.length > 0;
    setStatus(hasMovements ? "success" : "empty_period");
  }, [
    expenses.length,
    expensesQuery.isError,
    expensesQuery.isLoading,
    incomes.length,
    incomesQuery.isError,
    incomesQuery.isLoading,
    retryTick,
    summaryQuery.isError,
    summaryQuery.isLoading,
    vehicles.length,
    vehiclesQuery.isError,
    vehiclesQuery.isLoading,
  ]);

  const handleRetry = (): void => {
    setRetryTick((value) => value + 1);
    void vehiclesQuery.refetch();
    void summaryQuery.refetch();
    void expensesQuery.refetch();
    void incomesQuery.refetch();
  };

  return (
    <VehicleReportsView
      status={status}
      vehicles={vehicles}
      selectedVehicleId={selectedVehicleId}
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
      expenses={expenses}
      incomes={incomes}
      categoryMonths={categoryMonths}
      categoryLegend={categoryLegend}
      onRetry={handleRetry}
    />
  );
}
