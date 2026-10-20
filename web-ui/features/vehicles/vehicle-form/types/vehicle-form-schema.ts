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

export const vehicleFormSchema = z.object({
  vehicleClassId: z
    .string()
    .min(1, "Selecciona el tipo de vehículo.")
    .regex(uuidRegex, "Selecciona un tipo válido."),
  serviceTypeId: z
    .string()
    .min(1, "Selecciona el tipo de servicio.")
    .regex(uuidRegex, "Selecciona un servicio válido."),
  plate: z
    .string()
    .trim()
    .min(5, "Ingresa la placa.")
    .max(16, "La placa es demasiado larga."),
  makeId: z
    .string()
    .min(1, "Selecciona la marca.")
    .regex(uuidRegex, "Selecciona una marca válida."),
  modelId: z
    .string()
    .min(1, "Selecciona el modelo.")
    .regex(uuidRegex, "Selecciona un modelo válido."),
  trimId: optionalUuid,
  modelYear: z
    .string()
    .trim()
    .min(1, "Ingresa el año modelo.")
    .refine((value) => /^\d{4}$/.test(value), { message: "Año inválido." })
    .refine(
      (value) => {
        const year = Number(value);
        return year >= 1900 && year <= 2100;
      },
      { message: "Año inválido." },
    ),
  fuelType: z
    .string()
    .trim()
    .min(1, "Selecciona el combustible.")
    .max(40),
  currentOdometer: z
    .string()
    .trim()
    .min(1, "Ingresa el odómetro.")
    .refine((value) => /^\d+$/.test(value), {
      message: "El odómetro debe ser un número entero.",
    }),
  activityType: z.enum(activityTypes, {
    message: "Selecciona la actividad.",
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
      (value) => value === "" || (!Number.isNaN(Number(value)) && Number(value) > 0),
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
});

export type VehicleFormValues = z.infer<typeof vehicleFormSchema>;

export const VEHICLE_FORM_STEPS = [
  { id: "type", label: "Tipo" },
  { id: "specs", label: "Ficha" },
  { id: "legal", label: "Legal" },
] as const;

export type VehicleFormStepId = (typeof VEHICLE_FORM_STEPS)[number]["id"];

export const VEHICLE_FORM_STEP_FIELDS: Record<
  VehicleFormStepId,
  readonly (keyof VehicleFormValues)[]
> = {
  type: ["vehicleClassId", "serviceTypeId"],
  specs: [
    "plate",
    "makeId",
    "modelId",
    "trimId",
    "modelYear",
    "fuelType",
    "currentOdometer",
    "activityType",
    "activityStartedOn",
    "platformOrClient",
  ],
  legal: [
    "color",
    "registrationDepartmentId",
    "registrationCityId",
    "purchaseDate",
    "purchasePriceAmount",
    "photoFile",
  ],
};

export const FUEL_TYPE_OPTIONS = [
  { value: "gasoline", label: "Gasolina" },
  { value: "diesel", label: "Diésel" },
  { value: "hybrid", label: "Híbrido" },
  { value: "electric", label: "Eléctrico" },
  { value: "gas", label: "Gas" },
] as const;

export const ACTIVITY_TYPE_OPTIONS: readonly {
  value: (typeof activityTypes)[number];
  label: string;
}[] = [
  { value: "personal", label: "Particular / personal" },
  { value: "taxi", label: "Taxi" },
  { value: "platform", label: "Plataforma" },
  { value: "contract", label: "Contrato" },
  { value: "cargo", label: "Carga" },
  { value: "other", label: "Otro" },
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
    trimId: "",
    modelYear: String(today.getFullYear()),
    fuelType: "",
    currentOdometer: "0",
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
