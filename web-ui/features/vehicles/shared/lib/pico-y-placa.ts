/**
 * Pico y placa helpers for F1-06 (params shape from seed / reference rules).
 */

const WEEKDAY_KEYS = [
  "sunday",
  "monday",
  "tuesday",
  "wednesday",
  "thursday",
  "friday",
  "saturday",
] as const;

export type PicoCirculation =
  | { kind: "circulates"; label: "Hoy circula" }
  | { kind: "restricted"; label: "Hoy no circula" }
  | { kind: "unknown"; label: null };

/**
 * Last numeric digit of a Colombian plate (ignores letters).
 */
export function plateLastDigit(plate: string): string | null {
  const digits = plate.replace(/\D/g, "");
  if (!digits) {
    return null;
  }
  return digits[digits.length - 1] ?? null;
}

/**
 * Weekday key in America/Bogota (monday…sunday).
 */
export function colombiaWeekdayKey(date = new Date()): string {
  const parts = new Intl.DateTimeFormat("en-US", {
    timeZone: "America/Bogota",
    weekday: "long",
  }).formatToParts(date);
  const weekday = parts.find((part) => part.type === "weekday")?.value ?? "";
  return weekday.toLowerCase();
}

function asDaysMap(params: unknown): Record<string, string[]> | null {
  if (!params || typeof params !== "object") {
    return null;
  }
  const days = (params as { days?: unknown }).days;
  if (!days || typeof days !== "object") {
    return null;
  }
  const result: Record<string, string[]> = {};
  for (const [key, value] of Object.entries(days)) {
    if (Array.isArray(value)) {
      result[key.toLowerCase()] = value.map(String);
    }
  }
  return result;
}

/**
 * Resolves circulation chip from a pico_y_placa rule params object.
 * Returns null label when the rule cannot be evaluated (no digit / no day map).
 */
export function resolvePicoYPlacaCirculation(
  plate: string,
  params: unknown,
  date = new Date(),
): PicoCirculation {
  const digit = plateLastDigit(plate);
  const days = asDaysMap(params);
  if (!digit || !days) {
    return { kind: "unknown", label: null };
  }

  const weekday = colombiaWeekdayKey(date);
  const restricted = days[weekday] ?? days[WEEKDAY_KEYS[date.getDay()]] ?? [];
  if (restricted.map(String).includes(digit)) {
    return { kind: "restricted", label: "Hoy no circula" };
  }
  return { kind: "circulates", label: "Hoy circula" };
}
