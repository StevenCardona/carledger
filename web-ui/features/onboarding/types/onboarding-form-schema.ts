import { z } from "zod";

/** Accepts catalog/demo GUIDs (not only RFC version/variant nibbles). */
const guidRegex =
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export const onboardingFormSchema = z.object({
  departmentId: z
    .string()
    .min(1, "Selecciona tu departamento.")
    .regex(guidRegex, "Selecciona un departamento válido."),
  cityId: z
    .string()
    .min(1, "Selecciona tu ciudad de residencia.")
    .regex(guidRegex, "Selecciona una ciudad válida."),
  phone: z
    .string()
    .trim()
    .optional()
    .refine(
      (value) => !value || /^[\d\s+\-().]{7,40}$/.test(value),
      { message: "Revisa el formato del teléfono." },
    ),
  dataConsentGranted: z
    .boolean()
    .refine((value) => value === true, {
      message: "Debes aceptar el tratamiento de datos para continuar.",
    }),
  /** C2 — optional; off by default in form defaultValues (design F1-07). */
  consentAggregateGranted: z.boolean(),
});

export type OnboardingFormValues = z.infer<typeof onboardingFormSchema>;
