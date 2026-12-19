/**
 * Locale helpers for Colombian Spanish UI copy.
 */

/**
 * Formats an ISO calendar date (YYYY-MM-DD) for display in es-CO.
 */
export function formatIsoDateEsCO(isoDate: string): string {
  const [year, month, day] = isoDate.split("-").map(Number);
  if (!year || !month || !day) {
    return isoDate;
  }
  return new Intl.DateTimeFormat("es-CO", {
    day: "numeric",
    month: "short",
    year: "numeric",
    timeZone: "UTC",
  }).format(new Date(Date.UTC(year, month - 1, day)));
}

/**
 * Formats a kilometer value with es-CO grouping and a "km" suffix.
 */
export function formatKm(value: number | null | undefined): string {
  if (value === null || value === undefined) {
    return "—";
  }
  return `${new Intl.NumberFormat("es-CO").format(value)} km`;
}
