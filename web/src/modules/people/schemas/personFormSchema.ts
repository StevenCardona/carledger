import { z } from 'zod'
import { limits } from '@/shared/constants/limits'

/** "Agregar persona" / "Editar datos": name and role are required; everything else is optional details. */
export const personFormSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(1, { error: 'personNameRequired' })
    .max(limits.fullNameMaxLength, { error: 'nameTooLong' }),
  role: z.enum(['Driver', 'Helper']),
  phone: z.string(),
  documentType: z.enum(['CitizenshipCard', 'ForeignerCard', 'Passport', 'TaxId', '']),
  documentNumber: z.string(),
  licenceNumber: z.string(),
  licenceCategories: z.array(z.object({ category: z.string(), expiryDate: z.string() })),
  note: z.string(),
})

export type PersonFormValues = z.infer<typeof personFormSchema>
