import { z } from "zod";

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
  gallons: z
    .string()
    .trim()
    .min(1, "Ingresa los galones.")
    .refine((value) => {
      const parsed = Number(value.replace(",", "."));
      return Number.isFinite(parsed) && parsed > 0;
    }, "Los galones deben ser mayores que 0."),
  pricePerGallon: z
    .string()
    .trim()
    .min(1, "Ingresa el precio por galón.")
    .refine((value) => {
      const parsed = Number(value.replace(",", "."));
      return Number.isFinite(parsed) && parsed > 0;
    }, "El precio debe ser mayor que 0."),
  date: z
    .string()
    .min(1, "Ingresa la fecha.")
    .regex(/^\d{4}-\d{2}-\d{2}$/, "Fecha inválida."),
  odometer: z
    .string()
    .trim()
    .min(1, "Ingresa el odómetro.")
    .refine((value) => {
      const parsed = Number(value);
      return Number.isInteger(parsed) && parsed >= 0;
    }, "El odómetro debe ser un número entero mayor o igual a 0."),
  fuelType: z.enum(FUEL_LOG_TYPES, {
    message: "Selecciona el tipo de combustible.",
  }),
  isFullTank: z.boolean(),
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
 * Client preview of fuel expense amount (matches server AwayFromZero, 2 decimals).
 */
export function computeFuelAmountPreview(
  gallons: string,
  pricePerGallon: string,
): number | null {
  const g = Number(gallons.replace(",", "."));
  const p = Number(pricePerGallon.replace(",", "."));
  if (!Number.isFinite(g) || !Number.isFinite(p) || g <= 0 || p <= 0) {
    return null;
  }
  return Math.round(g * p * 100) / 100;
}

export function emptyFuelFormValues(
  odometer = 0,
  fuelType: FuelLogType = "corriente",
  date = todayIsoDate(),
): FuelFormValues {
  return {
    gallons: "",
    pricePerGallon: "",
    date,
    odometer: String(odometer),
    fuelType,
    isFullTank: true,
  };
}

function todayIsoDate(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, "0");
  const day = String(now.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}
