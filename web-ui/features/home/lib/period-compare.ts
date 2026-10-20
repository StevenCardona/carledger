import type { ReportPeriodMode } from "@/features/vehicles/shared/lib/colombia-period";
import {
  resolveReportRange,
  type IDateRange,
} from "@/features/vehicles/shared/lib/colombia-period";

/**
 * Previous calendar month or year for KPI deltas.
 */
export function resolvePreviousReportRange(
  mode: ReportPeriodMode,
  year: number,
  month: number,
): IDateRange {
  if (mode === "year") {
    return resolveReportRange("year", year - 1, 1);
  }
  if (month <= 1) {
    return resolveReportRange("month", year - 1, 12);
  }
  return resolveReportRange("month", year, month - 1);
}

/**
 * Percent change label for MetricCard footer (null if prior is zero).
 */
export function formatPercentDelta(
  current: number,
  previous: number,
): string | null {
  if (previous === 0) {
    if (current === 0) {
      return null;
    }
    return "Nuevo vs periodo anterior";
  }
  const delta = ((current - previous) / Math.abs(previous)) * 100;
  const rounded = Math.round(delta);
  const sign = rounded > 0 ? "+" : "";
  return `${sign}${rounded}% vs periodo anterior`;
}
