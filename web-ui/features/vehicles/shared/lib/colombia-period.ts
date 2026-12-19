/**
 * Calendar helpers for America/Bogota (UTC−5, no DST).
 */

export type ReportPeriodMode = "month" | "year";

export interface IDateRange {
  from: string;
  to: string;
}

export interface IColombiaParts {
  year: number;
  month: number;
  day: number;
}

function pad2(value: number): string {
  return String(value).padStart(2, "0");
}

/**
 * Returns year/month/day in America/Bogota for the given instant.
 */
export function colombiaParts(date: Date = new Date()): IColombiaParts {
  const formatted = new Intl.DateTimeFormat("en-CA", {
    timeZone: "America/Bogota",
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  }).format(date);
  const [year, month, day] = formatted.split("-").map(Number);
  return { year, month, day };
}

/**
 * Today's calendar date (YYYY-MM-DD) in America/Bogota.
 */
export function todayColombiaIsoDate(date: Date = new Date()): string {
  const { year, month, day } = colombiaParts(date);
  return `${year}-${pad2(month)}-${pad2(day)}`;
}

/**
 * Inclusive calendar month range (YYYY-MM-DD).
 */
export function monthRange(year: number, month: number): IDateRange {
  const lastDay = new Date(Date.UTC(year, month, 0)).getUTCDate();
  return {
    from: `${year}-${pad2(month)}-01`,
    to: `${year}-${pad2(month)}-${pad2(lastDay)}`,
  };
}

/**
 * Inclusive calendar year range (YYYY-MM-DD).
 */
export function yearRange(year: number): IDateRange {
  return {
    from: `${year}-01-01`,
    to: `${year}-12-31`,
  };
}

/**
 * Resolves from/to for the reports selectors.
 */
export function resolveReportRange(
  mode: ReportPeriodMode,
  year: number,
  month: number,
): IDateRange {
  return mode === "year" ? yearRange(year) : monthRange(year, month);
}

/**
 * Spanish label for the selected period.
 */
export function formatPeriodLabel(
  mode: ReportPeriodMode,
  year: number,
  month: number,
): string {
  if (mode === "year") {
    return String(year);
  }
  const label = new Intl.DateTimeFormat("es-CO", {
    month: "long",
    year: "numeric",
    timeZone: "UTC",
  }).format(new Date(Date.UTC(year, month - 1, 1)));
  return label.charAt(0).toUpperCase() + label.slice(1);
}
