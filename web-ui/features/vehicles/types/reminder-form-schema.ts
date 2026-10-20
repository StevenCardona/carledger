import { z } from "zod";

export const REMINDER_TYPE_OPTIONS = [
  { value: "soat", label: "SOAT" },
  { value: "technomechanical", label: "Tecnomecánica" },
  { value: "tax", label: "Impuesto" },
  { value: "insurance", label: "Seguro" },
  { value: "oil", label: "Aceite" },
  { value: "other", label: "Otro" },
] as const;

const reminderTypes = REMINDER_TYPE_OPTIONS.map((option) => option.value);

export const reminderFormSchema = z
  .object({
    type: z
      .string()
      .trim()
      .min(1, "Selecciona el tipo.")
      .refine(
        (value) => (reminderTypes as readonly string[]).includes(value),
        "Selecciona un tipo válido.",
      ),
    dueDate: z
      .string()
      .regex(/^(\d{4}-\d{2}-\d{2})?$/, "Fecha inválida.")
      .optional()
      .or(z.literal("")),
    dueOdometer: z.string().optional().or(z.literal("")),
    notes: z.string().max(1000, "Máximo 1000 caracteres.").optional(),
  })
  .superRefine((values, ctx) => {
    const hasDate = Boolean(values.dueDate && values.dueDate.trim());
    const odometerRaw = values.dueOdometer?.trim() ?? "";
    const hasOdometer = odometerRaw.length > 0;
    if (!hasDate && !hasOdometer) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        message: "Indica una fecha o un odómetro.",
        path: ["dueDate"],
      });
    }
    if (hasOdometer) {
      const parsed = Number(odometerRaw.replace(",", "."));
      if (!Number.isFinite(parsed) || parsed < 0 || !Number.isInteger(parsed)) {
        ctx.addIssue({
          code: z.ZodIssueCode.custom,
          message: "El odómetro debe ser un entero ≥ 0.",
          path: ["dueOdometer"],
        });
      }
    }
  });

export type ReminderFormValues = z.infer<typeof reminderFormSchema>;

export function emptyReminderFormValues(): ReminderFormValues {
  return {
    type: "soat",
    dueDate: "",
    dueOdometer: "",
    notes: "",
  };
}
