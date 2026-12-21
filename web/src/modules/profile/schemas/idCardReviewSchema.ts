import { z } from 'zod'

/** An optional text field: blank becomes null, as the API stores "not printed". */
const optionalText = z
  .string()
  .trim()
  .transform((text) => {
    if (text.length === 0) {
      return null
    }
    return text
  })

/** The cédula fields as the user checks them; only the number is required (`document.number_required`). */
export const idCardReviewSchema = z.object({
  documentNumber: z.string().trim().min(1, { error: 'documentNumberRequired' }),
  lastNames: optionalText,
  firstNames: optionalText,
  birthDate: optionalText,
})

export type IdCardReviewFormValues = z.input<typeof idCardReviewSchema>
export type IdCardReviewValues = z.output<typeof idCardReviewSchema>
