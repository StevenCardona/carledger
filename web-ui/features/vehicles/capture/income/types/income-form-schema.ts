import { z } from "zod";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  copAmountString,
  isoDateStringNotFuture,
} from "@/features/vehicles/shared/lib/form-zod";
import { INCOME_SCHEDULE_FREQUENCY_OPTIONS } from "@/features/vehicles/shared/types/income-schedule";

export const INCOME_DESCRIPTION_SUGGESTIONS = [
  "Trabajo o viaje",
  "Alquiler",
  "Favor",
  "Otro",
] as const;

/** Labels for legacy period codes (never show raw `daily` etc.). */
export const INCOME_PERIOD_OPTIONS = [
  { value: "daily", label: "Diario" },
  { value: "weekly", label: "Semanal" },
  { value: "monthly", label: "Mensual" },
  { value: "contract", label: "Contrato" },
] as const;

export const INCOME_REPEAT_FREQUENCY_OPTIONS =
  INCOME_SCHEDULE_FREQUENCY_OPTIONS;

export const incomeFormSchema = z
  .object({
    amount: copAmountString,
    date: isoDateStringNotFuture,
    description: z.string().max(200, "Máximo 200 caracteres.").optional(),
    repeats: z.boolean(),
    frequency: z.enum(["daily", "weekly", "monthly"]),
    endsOn: z.string().optional(),
  })
  .superRefine((values, ctx) => {
    if (!values.repeats) {
      return;
    }
    if (values.endsOn && values.endsOn.trim() && values.endsOn < values.date) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        path: ["endsOn"],
        message: "La fecha «Hasta» no puede ser anterior al inicio.",
      });
    }
  });

export type IncomeFormValues = z.infer<typeof incomeFormSchema>;

export function emptyIncomeFormValues(
  date = todayColombiaIsoDate(),
): IncomeFormValues {
  return {
    amount: "",
    date,
    description: "",
    repeats: false,
    frequency: "daily",
    endsOn: "",
  };
}
