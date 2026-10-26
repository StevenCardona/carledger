import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  copAmountString,
  isoDateStringNotFuture,
  odometerString,
} from "@/features/vehicles/shared/lib/form-zod";

export const FUEL_LOG_TYPES = [
  "corriente",
  "extra",
  "diesel",
  "gas",
] as const;

export type FuelLogType = (typeof FUEL_LOG_TYPES)[number];

export const FUEL_LOG_TYPE_OPTIONS: ReadonlyArray<{
  value: FuelLogType;
  label: string;
}> = [
  { value: "corriente", label: "Corriente" },
  { value: "extra", label: "Extra" },
  { value: "diesel", label: "Diésel" },
  { value: "gas", label: "Gas" },
];

export const fuelFormSchema = z.object({
  amount: copAmountString,
  gallons: z
    .string()
    .trim()
    .min(1, "Revisa los galones.")
    .refine((value) => {
      const parsed = Number(value.replace(",", "."));
      return Number.isFinite(parsed) && parsed >= 0.1 && parsed <= 300;
    }, "Revisa los galones."),
  date: isoDateStringNotFuture,
  odometer: odometerString,
  fuelType: z.enum(FUEL_LOG_TYPES, {
    message: "Selecciona el tipo de combustible.",
  }),
  isFullTank: z.boolean(),
  stationName: z.string().max(120).optional(),
  /** Linked fuel_station provider when chosen from autocomplete. */
  stationProviderId: z.string().trim().optional(),
});

export type FuelFormValues = z.infer<typeof fuelFormSchema>;

/**
 * Maps vehicle catalog fuel type to the closed fuel-log set.
 */
export function mapVehicleFuelTypeToLogType(
  fuelType: string | null | undefined,
): FuelLogType {
  if (!fuelType) {
    return "corriente";
  }
  const normalized = fuelType.trim().toLowerCase();
  if (normalized === "diesel") {
    return "diesel";
  }
  if (normalized === "gas") {
    return "gas";
  }
  if (
    normalized === "corriente" ||
    normalized === "extra" ||
    normalized === "gasoline" ||
    normalized === "gasolina"
  ) {
    return normalized === "extra" ? "extra" : "corriente";
  }
  return "corriente";
}

/**
 * Derived price per gallon from total / gallons.
 */
export function computePricePerGallon(
  amount: string,
  gallons: string,
): number | null {
  const a = Number(amount.replace(",", "."));
  const g = Number(gallons.replace(",", "."));
  if (!Number.isFinite(a) || !Number.isFinite(g) || a <= 0 || g <= 0) {
    return null;
  }
  return Math.round((a / g) * 100) / 100;
}

export function emptyFuelFormValues(
  odometer = 0,
  fuelType: FuelLogType = "corriente",
  date = todayColombiaIsoDate(),
): FuelFormValues {
  return {
    amount: "",
    gallons: "",
    date,
    odometer: String(odometer),
    fuelType,
    isFullTank: true,
    stationName: "",
    stationProviderId: "",
  };
}
