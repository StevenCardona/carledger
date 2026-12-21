import { z } from 'zod'
import { alertLeadDayOptions } from '../constants/alertLeadDayOptions'
import { fullNameSchema } from './fullNameSchema'

/** Onboarding: name, alert lead days and the data policy, which must be accepted to continue. */
export const onboardingSchema = z.object({
  fullName: fullNameSchema,
  alertLeadDays: z.union(
    alertLeadDayOptions.map((days) => {
      return z.literal(days)
    }),
  ),
  // The button stays disabled until it is ticked; the API also refuses a profile without consent.
  hasAcceptedConsent: z.boolean().refine(
    (hasAccepted) => {
      return hasAccepted
    },
    { error: 'consentRequired' },
  ),
})

export type OnboardingFormValues = z.input<typeof onboardingSchema>
export type OnboardingValues = z.output<typeof onboardingSchema>
