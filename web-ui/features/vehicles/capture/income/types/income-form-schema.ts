import { z } from "zod";

export const INCOME_PERIOD_OPTIONS = [
  { value: "daily", label: "Diario" },
  { value: "weekly", label: "Semanal" },
  { value: "monthly", label: "Mensual" },
  { value: "contract", label: "Contrato" },
] as const;

const incomePeriods = INCOME_PERIOD_OPTIONS.map((option) => option.value);

export const incomeFormSchema = z.object({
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
    .regex(/^\d{4}-\d{2}-\d{2}$/, "Fecha inválida.")
    .refine((value) => value <= todayIsoDate(), "La fecha no puede ser futura."),
  period: z
    .string()
    .trim()
    .min(1, "Selecciona el periodo.")
    .refine(
      (value) => (incomePeriods as readonly string[]).includes(value),
      "Selecciona un periodo válido.",
    ),
  activityId: z
    .string()
    .trim()
    .min(1, "Selecciona una actividad.")
    .regex(
      /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i,
      "Selecciona una actividad.",
    ),
  description: z.string().max(1000, "Máximo 1000 caracteres.").optional(),
});

export type IncomeFormValues = z.infer<typeof incomeFormSchema>;

export function emptyIncomeFormValues(
  activityId = "",
  date = todayIsoDate(),
): IncomeFormValues {
  return {
    amount: "",
    date,
    period: "daily",
    activityId,
    description: "",
  };
}

function todayIsoDate(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, "0");
  const day = String(now.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}
