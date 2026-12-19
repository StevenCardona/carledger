import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  copAmountStringNonNegative,
  isoDateString,
} from "@/features/vehicles/shared/lib/form-zod";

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
  estimatedAmount: copAmountStringNonNegative,
  dueDate: isoDateString,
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
  dueDate = todayColombiaIsoDate(),
): RecurringCostFormValues {
  return {
    category: "soat",
    estimatedAmount: "",
    dueDate,
    frequency: "yearly",
  };
}
