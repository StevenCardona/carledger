import { z } from "zod";

export const RECURRING_COST_CATEGORY_OPTIONS = [
  { value: "soat", label: "SOAT" },
  { value: "technomechanical", label: "Tecnomecánica" },
  { value: "tax", label: "Impuesto" },
  { value: "insurance", label: "Seguro" },
] as const;

export const RECURRING_COST_FREQUENCY_OPTIONS = [
  { value: "yearly", label: "Anual" },
  { value: "monthly", label: "Mensual" },
  { value: "once", label: "Única vez" },
] as const;

const categories = RECURRING_COST_CATEGORY_OPTIONS.map((o) => o.value);
const frequencies = RECURRING_COST_FREQUENCY_OPTIONS.map((o) => o.value);

export const recurringCostFormSchema = z.object({
  category: z
    .string()
    .trim()
    .min(1, "Selecciona la categoría.")
    .refine(
      (value) => (categories as readonly string[]).includes(value),
      "Selecciona una categoría válida.",
    ),
  estimatedAmount: z
    .string()
    .trim()
    .min(1, "Ingresa el monto estimado.")
    .refine((value) => {
      const parsed = Number(value.replace(",", "."));
      return Number.isFinite(parsed) && parsed >= 0;
    }, "El monto debe ser ≥ 0."),
  dueDate: z
    .string()
    .min(1, "Ingresa la fecha.")
    .regex(/^\d{4}-\d{2}-\d{2}$/, "Fecha inválida."),
  frequency: z
    .string()
    .trim()
    .min(1, "Selecciona la frecuencia.")
    .refine(
      (value) => (frequencies as readonly string[]).includes(value),
      "Selecciona una frecuencia válida.",
    ),
});

export type RecurringCostFormValues = z.infer<typeof recurringCostFormSchema>;

export function emptyRecurringCostFormValues(
  dueDate = todayIsoDate(),
): RecurringCostFormValues {
  return {
    category: "soat",
    estimatedAmount: "",
    dueDate,
    frequency: "yearly",
  };
}

function todayIsoDate(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, "0");
  const day = String(now.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}
