import { z } from "zod";

const RECEIPT_ALLOWED_TYPES = new Set([
  "image/jpeg",
  "image/png",
  "image/webp",
]);

/** Max receipt photo size for expense capture (web UI). */
export const RECEIPT_MAX_BYTES = 2 * 1024 * 1024;

export const RECEIPT_FILE_ERROR =
  "Solo fotos JPG, PNG o WebP, de hasta 2 MB.";

function receiptFileFromValue(value: unknown): File | null {
  if (value == null) {
    return null;
  }
  if (typeof FileList !== "undefined" && value instanceof FileList) {
    return value[0] ?? null;
  }
  if (typeof File !== "undefined" && value instanceof File) {
    return value;
  }
  return null;
}

const receiptFileSchema = z
  .any()
  .optional()
  .superRefine((value, ctx) => {
    const file = receiptFileFromValue(value);
    if (!file) {
      return;
    }
    if (!RECEIPT_ALLOWED_TYPES.has(file.type) || file.size > RECEIPT_MAX_BYTES) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        message: RECEIPT_FILE_ERROR,
      });
    }
  });

export const expenseFormSchema = z.object({
  categoryId: z
    .string()
    .trim()
    .min(1, "Selecciona una categoría.")
    .regex(
      /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i,
      "Selecciona una categoría.",
    ),
  amount: z
    .string()
    .trim()
    .min(1, "Ingresa el monto.")
    .refine((value) => {
      const parsed = Number(value.replace(",", "."));
      return Number.isFinite(parsed) && parsed > 0;
    }, "El monto debe ser mayor que 0."),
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
  description: z.string().max(1000, "Máximo 1000 caracteres.").optional(),
  receiptFile: receiptFileSchema,
});

export type ExpenseFormValues = z.infer<typeof expenseFormSchema>;

export function emptyExpenseFormValues(
  odometer = 0,
  date = todayIsoDate(),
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

function todayIsoDate(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, "0");
  const day = String(now.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}
