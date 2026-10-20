import { z } from "zod";

const uuidRegex =
  /^[0-9a-f]{8}-[0-9a-f]{4}-[1-5][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i;

export const onboardingFormSchema = z.object({
  cityId: z
    .string()
    .min(1, "Selecciona tu ciudad de residencia.")
    .regex(uuidRegex, "Selecciona una ciudad válida."),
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
});

export type OnboardingFormValues = z.infer<typeof onboardingFormSchema>;
