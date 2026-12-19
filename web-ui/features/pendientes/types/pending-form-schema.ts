import { z } from "zod";

import {
  isoDateString,
  optionalOdometerString,
} from "@/features/vehicles/shared/lib/form-zod";

const DOCUMENT_CONCEPTS = new Set([
  "soat",
  "tecnomecanica",
  "vehicle_tax",
  "insurance",
]);

export const PENDING_CONCEPT_OPTIONS = [
  { code: "soat", label: "SOAT" },
  { code: "tecnomecanica", label: "Tecnomecánica" },
  { code: "vehicle_tax", label: "Impuesto vehicular" },
  { code: "insurance", label: "Seguro" },
  { code: "oil_change", label: "Cambio de aceite" },
  { code: "other", label: "Otro" },
] as const;

export const pendingFormSchema = z
  .object({
    vehicleId: z.string().uuid("Selecciona un vehículo."),
    conceptCode: z.string().min(1, "Selecciona qué es."),
    title: z.string().max(80).optional(),
    dueDate: z
      .string()
      .trim()
      .refine(
        (value) => value === "" || /^\d{4}-\d{2}-\d{2}$/.test(value),
        "Fecha inválida.",
      ),
    dueOdometerKm: optionalOdometerString,
    estimatedAmount: z
      .string()
      .trim()
      .refine(
        (value) =>
          value === "" ||
          (Number.isFinite(Number(value.replace(",", "."))) &&
            Number(value.replace(",", ".")) >= 0),
        "Monto inválido.",
      ),
    repeatEveryMonths: z.string().optional(),
    repeatEveryKm: z.string().optional(),
    notifyDaysBefore: z.string().optional(),
    notifyKmBefore: z.string().optional(),
  })
  .superRefine((values, ctx) => {
    if (values.conceptCode === "other" && !values.title?.trim()) {
      ctx.addIssue({
        code: "custom",
        path: ["title"],
        message: "¿Cómo se llama?",
      });
    }
    const hasDate = Boolean(values.dueDate.trim());
    const hasKm = Boolean(values.dueOdometerKm.trim());
    if (!hasDate && !hasKm) {
      ctx.addIssue({
        code: "custom",
        path: ["dueDate"],
        message: "Indica una fecha o un kilometraje.",
      });
    }
    if (DOCUMENT_CONCEPTS.has(values.conceptCode) && !hasDate) {
      ctx.addIssue({
        code: "custom",
        path: ["dueDate"],
        message: "Indica la fecha de vencimiento.",
      });
    }
  });

export type PendingFormValues = z.infer<typeof pendingFormSchema>;

export function isDocumentConcept(code: string): boolean {
  return DOCUMENT_CONCEPTS.has(code);
}

export function emptyPendingFormValues(
  vehicleId = "",
): PendingFormValues {
  return {
    vehicleId,
    conceptCode: "",
    title: "",
    dueDate: "",
    dueOdometerKm: "",
    estimatedAmount: "",
    repeatEveryMonths: "",
    repeatEveryKm: "",
    notifyDaysBefore: "30",
    notifyKmBefore: "500",
  };
}

export { isoDateString };
