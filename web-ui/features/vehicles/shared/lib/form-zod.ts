import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";

/** Positive COP amount typed as a decimal string. */
export const copAmountString = z
  .string()
  .trim()
  .min(1, "Ingresa el monto.")
  .refine((value) => {
    const parsed = Number(value.replace(",", "."));
    return Number.isFinite(parsed) && parsed > 0;
  }, "El monto debe ser mayor que 0.");

/** Non-negative COP amount (e.g. estimated recurring cost). */
export const copAmountStringNonNegative = z
  .string()
  .trim()
  .min(1, "Ingresa el monto estimado.")
  .refine((value) => {
    const parsed = Number(value.replace(",", "."));
    return Number.isFinite(parsed) && parsed >= 0;
  }, "El monto debe ser ≥ 0.");

/** ISO calendar date YYYY-MM-DD. */
export const isoDateString = z
  .string()
  .min(1, "Ingresa la fecha.")
  .regex(/^\d{4}-\d{2}-\d{2}$/, "Fecha inválida.");

/** ISO date that must not be after today in America/Bogota. */
export const isoDateStringNotFuture = isoDateString.refine(
  (value) => value <= todayColombiaIsoDate(),
  "La fecha no puede ser futura.",
);

/** Whole-kilometer odometer as a string. */
export const odometerString = z
  .string()
  .trim()
  .min(1, "Ingresa el odómetro.")
  .refine((value) => {
    const parsed = Number(value);
    return Number.isInteger(parsed) && parsed >= 0;
  }, "El odómetro debe ser un número entero mayor o igual a 0.");

/** UUID v4-ish string for selects backed by catalog/API ids. */
export function uuidSelectString(message: string): z.ZodString {
  return z
    .string()
    .trim()
    .min(1, message)
    .regex(
      /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i,
      message,
    );
}
