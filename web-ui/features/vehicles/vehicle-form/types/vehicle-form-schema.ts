import { z } from "zod";

import { optionalMediaImageFileSchema } from "@/shared/lib/media-file-schema";

/** Accepts seed demo GUIDs (not only RFC variant/version bits). */
const uuidRegex =
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

const optionalUuid = z
  .string()
  .trim()
  .refine((value) => value === "" || uuidRegex.test(value), {
    message: "Selecciona una opción válida.",
  });

const optionalIsoDate = z
  .string()
  .trim()
  .refine((value) => value === "" || /^\d{4}-\d{2}-\d{2}$/.test(value), {
    message: "Usa el formato AAAA-MM-DD.",
  });

const activityTypes = [
  "personal",
  "taxi",
  "platform",
  "contract",
  "cargo",
  "other",
] as const;

const workActivityTypes = [
  "taxi",
  "platform",
  "contract",
  "cargo",
  "other",
] as const;

export const vehicleFormSchema = z
  .object({
    vehicleClassId: z
      .string()
      .min(1, "Selecciona el tipo de vehículo.")
      .regex(uuidRegex, "Selecciona un tipo válido."),
    /** Auto-filled to Particular on create; editable on edit. */
    serviceTypeId: z
      .string()
      .min(1, "Selecciona el tipo de servicio.")
      .regex(uuidRegex, "Selecciona un servicio válido."),
    plate: z
      .string()
      .trim()
      .min(5, "Ingresa la placa.")
      .max(16, "La placa es demasiado larga.")
      .transform((value) => value.toUpperCase()),
    makeId: optionalUuid,
    modelId: optionalUuid,
    customMake: z.string().trim().max(60),
    customModel: z.string().trim().max(60),
    useCustomMakeModel: z.boolean(),
    trimId: optionalUuid,
    modelYear: z
      .string()
      .trim()
      .min(1, "Ingresa el año modelo.")
      .refine((value) => /^\d{4}$/.test(value), { message: "Año inválido." })
      .refine(
        (value) => {
          const year = Number(value);
          const maxYear = new Date().getFullYear() + 1;
          return year >= 1980 && year <= maxYear;
        },
        { message: "Revisa el año del vehículo." },
      ),
    fuelType: z.string().trim().max(40),
    currentOdometer: z
      .string()
      .trim()
      .min(1, "Ingresa el kilometraje.")
      .refine((value) => /^\d+$/.test(value), {
        message: "El kilometraje debe ser un número entero.",
      })
      .refine((value) => {
        const n = Number(value);
        return n >= 0 && n <= 3_000_000;
      }, "El kilometraje debe estar entre 0 y 3.000.000."),
    /** UX-08: Personal | Trabajo. */
    useKind: z.enum(["personal", "work"], {
      message: "Selecciona Personal o Trabajo.",
    }),
    activityType: z.enum(activityTypes, {
      message: "Selecciona el uso.",
    }),
    platformOrClient: z.string().trim().max(200),
    activityStartedOn: z
      .string()
      .min(1, "Ingresa la fecha de inicio.")
      .regex(/^\d{4}-\d{2}-\d{2}$/, "Usa el formato AAAA-MM-DD."),
    vin: z.string().trim().max(32),
    engineNumber: z.string().trim().max(64),
    chassisNumber: z.string().trim().max(64),
    color: z.string().trim().max(64),
    capacity: z
      .string()
      .trim()
      .refine(
        (value) =>
          value === "" || (!Number.isNaN(Number(value)) && Number(value) > 0),
        { message: "Capacidad inválida." },
      ),
    /** UI-only: filters registration city; not sent to the API. */
    registrationDepartmentId: optionalUuid,
    registrationCityId: optionalUuid,
    registrationDate: optionalIsoDate,
    purchaseDate: optionalIsoDate,
    purchasePriceAmount: z
      .string()
      .trim()
      .refine(
        (value) =>
          value === "" || (!Number.isNaN(Number(value)) && Number(value) >= 0),
        { message: "Precio inválido." },
      ),
    photoFile: optionalMediaImageFileSchema,
  })
  .superRefine((values, ctx) => {
    if (values.useKind === "work") {
      if (
        !workActivityTypes.includes(
          values.activityType as (typeof workActivityTypes)[number],
        )
      ) {
        ctx.addIssue({
          code: "custom",
          path: ["activityType"],
          message: "Selecciona en qué trabaja.",
        });
      }
    }
    if (values.useCustomMakeModel) {
      if (!values.customMake.trim()) {
        ctx.addIssue({
          code: "custom",
          path: ["customMake"],
          message: "Escribe la marca.",
        });
      }
      if (!values.customModel.trim()) {
        ctx.addIssue({
          code: "custom",
          path: ["customModel"],
          message: "Escribe el modelo.",
        });
      }
      return;
    }
    if (!values.makeId) {
      ctx.addIssue({
        code: "custom",
        path: ["makeId"],
        message: "Selecciona la marca.",
      });
    }
    if (!values.modelId) {
      ctx.addIssue({
        code: "custom",
        path: ["modelId"],
        message: "Selecciona el modelo.",
      });
    }
  });

export type VehicleFormValues = z.infer<typeof vehicleFormSchema>;

export const FUEL_TYPE_OPTIONS = [
  { value: "gasoline", label: "Gasolina" },
  { value: "diesel", label: "Diésel" },
  { value: "hybrid", label: "Híbrido" },
  { value: "electric", label: "Eléctrico" },
  { value: "gas", label: "Gas" },
] as const;

export const USE_KIND_OPTIONS = [
  { value: "personal", label: "Personal" },
  { value: "work", label: "Trabajo" },
] as const;

export const WORK_ACTIVITY_OPTIONS: readonly {
  value: (typeof workActivityTypes)[number];
  label: string;
}[] = [
  { value: "taxi", label: "Taxi" },
  { value: "platform", label: "Plataforma" },
  { value: "contract", label: "Contrato" },
  { value: "cargo", label: "Carga" },
  { value: "other", label: "Otro" },
] as const;

export const ACTIVITY_TYPE_OPTIONS: readonly {
  value: (typeof activityTypes)[number];
  label: string;
}[] = [
  { value: "personal", label: "Personal" },
  ...WORK_ACTIVITY_OPTIONS,
] as const;

export function emptyVehicleFormValues(): VehicleFormValues {
  const today = new Date();
  const iso = today.toISOString().slice(0, 10);
  return {
    vehicleClassId: "",
    serviceTypeId: "",
    plate: "",
    makeId: "",
    modelId: "",
    customMake: "",
    customModel: "",
    useCustomMakeModel: false,
    trimId: "",
    modelYear: String(today.getFullYear()),
    fuelType: "gasoline",
    currentOdometer: "0",
    useKind: "personal",
    activityType: "personal",
    platformOrClient: "",
    activityStartedOn: iso,
    vin: "",
    engineNumber: "",
    chassisNumber: "",
    color: "",
    capacity: "",
    registrationDepartmentId: "",
    registrationCityId: "",
    registrationDate: "",
    purchaseDate: "",
    purchasePriceAmount: "",
    photoFile: undefined,
  };
}

export function fuelTypeLabel(fuelType: string | null | undefined): string {
  if (!fuelType) {
    return "—";
  }
  const labels: Record<string, string> = {
    gasoline: "Gasolina",
    diesel: "Diésel",
    hybrid: "Híbrido",
    electric: "Eléctrico",
    gas: "Gas",
  };
  return labels[fuelType.toLowerCase()] ?? fuelType;
}

export function useKindFromActivity(
  activityType: string | null | undefined,
): "personal" | "work" {
  return activityType && activityType !== "personal" ? "work" : "personal";
}
