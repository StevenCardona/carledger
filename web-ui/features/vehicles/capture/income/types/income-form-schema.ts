import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  copAmountString,
  isoDateStringNotFuture,
  uuidSelectString,
} from "@/features/vehicles/shared/lib/form-zod";

export const INCOME_PERIOD_OPTIONS = [
  { value: "daily", label: "Diario" },
  { value: "weekly", label: "Semanal" },
  { value: "monthly", label: "Mensual" },
  { value: "contract", label: "Contrato" },
] as const;

const incomePeriods = INCOME_PERIOD_OPTIONS.map((option) => option.value);

export const incomeFormSchema = z.object({
  amount: copAmountString,
  date: isoDateStringNotFuture,
  period: z
    .string()
    .trim()
    .min(1, "Selecciona el periodo.")
    .refine(
      (value) => (incomePeriods as readonly string[]).includes(value),
      "Selecciona un periodo válido.",
    ),
  activityId: uuidSelectString("Selecciona una actividad."),
  description: z.string().max(1000, "Máximo 1000 caracteres.").optional(),
});

export type IncomeFormValues = z.infer<typeof incomeFormSchema>;

export function emptyIncomeFormValues(
  activityId = "",
  date = todayColombiaIsoDate(),
): IncomeFormValues {
  return {
    amount: "",
    date,
    period: "daily",
    activityId,
    description: "",
  };
}
