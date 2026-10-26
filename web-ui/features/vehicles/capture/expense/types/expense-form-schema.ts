import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  copAmountString,
  isoDateStringNotFuture,
  optionalOdometerString,
} from "@/features/vehicles/shared/lib/form-zod";
import {
  MEDIA_IMAGE_FILE_ERROR,
  MEDIA_IMAGE_MAX_BYTES,
  optionalMediaImageFileSchema,
} from "@/shared/lib/media-file-schema";

/** @deprecated Prefer MEDIA_IMAGE_MAX_BYTES */
export const RECEIPT_MAX_BYTES = MEDIA_IMAGE_MAX_BYTES;

/** @deprecated Prefer MEDIA_IMAGE_FILE_ERROR */
export const RECEIPT_FILE_ERROR = MEDIA_IMAGE_FILE_ERROR;

const CONCEPTS_REQUIRING_KM = new Set([
  "oil_change",
  "maintenance_general",
]);

export const expenseFormSchema = z
  .object({
    conceptCode: z.string().trim().min(1, "Selecciona qué fue."),
    amount: copAmountString,
    date: isoDateStringNotFuture,
    odometer: optionalOdometerString,
    description: z.string().max(120, "Máximo 120 caracteres.").optional(),
    providerName: z.string().max(120).optional(),
    notes: z.string().max(500).optional(),
    receiptFile: optionalMediaImageFileSchema,
  })
  .superRefine((values, ctx) => {
    if (CONCEPTS_REQUIRING_KM.has(values.conceptCode) && !values.odometer.trim()) {
      ctx.addIssue({
        code: "custom",
        path: ["odometer"],
        message: "Ingresa el kilometraje.",
      });
    }
    if (
      values.conceptCode === "other" &&
      !(values.description?.trim())
    ) {
      ctx.addIssue({
        code: "custom",
        path: ["description"],
        message: "Describe el gasto.",
      });
    }
  });

export type ExpenseFormValues = z.infer<typeof expenseFormSchema>;

export function expenseNeedsOdometer(conceptCode: string): boolean {
  return CONCEPTS_REQUIRING_KM.has(conceptCode);
}

export function emptyExpenseFormValues(
  odometer = 0,
  date = todayColombiaIsoDate(),
): ExpenseFormValues {
  return {
    conceptCode: "",
    amount: "",
    date,
    odometer: String(odometer),
    description: "",
    providerName: "",
    notes: "",
    receiptFile: undefined,
  };
}
