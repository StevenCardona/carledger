import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  copAmountString,
  isoDateString,
  odometerString,
  uuidSelectString,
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

export const expenseFormSchema = z.object({
  categoryId: uuidSelectString("Selecciona una categoría."),
  amount: copAmountString,
  date: isoDateString,
  odometer: odometerString,
  description: z.string().max(1000, "Máximo 1000 caracteres.").optional(),
  receiptFile: optionalMediaImageFileSchema,
});

export type ExpenseFormValues = z.infer<typeof expenseFormSchema>;

export function emptyExpenseFormValues(
  odometer = 0,
  date = todayColombiaIsoDate(),
): ExpenseFormValues {
  return {
    categoryId: "",
    amount: "",
    date,
    odometer: String(odometer),
    description: "",
    receiptFile: undefined,
  };
}
