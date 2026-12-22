import { z } from 'zod'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { optionalWholeNumber } from './optionalWholeNumber'

/** An optional business date (`YYYY-MM-DD`) that is not after today in Bogotá. */
const optionalPastDate = z.string().refine(
  (date) => {
    const today = toBusinessDate(new Date().toISOString())
    return date === '' || date <= today
  },
  { error: 'futureDate' },
)

/** "Editar datos del vehículo" (wireframe 06): only what is not on the card (D-34). */
export const editVehicleSchema = z.object({
  modality: z.string().refine(
    (modality) => {
      return modality !== ''
    },
    { error: 'modalityRequired' },
  ),
  /** From when the new modality applies; empty is today. */
  since: optionalPastDate,
  platforms: z.string(),
  company: z.string(),
  internalNumber: z.string(),
  operationCardNumber: z.string(),
  route: z.string(),
  clients: z.string(),
  purchaseDate: optionalPastDate,
  purchasePrice: optionalWholeNumber,
  taxAppraisal: optionalWholeNumber,
})

export type EditVehicleValues = z.infer<typeof editVehicleSchema>
