import { z } from 'zod'
import { limits } from '@/shared/constants/limits'

const digitsPattern = /^\d+$/

/** An optional whole number typed in a text field: empty, or only digits. */
const optionalWholeNumber = z.string().refine(
  (text) => {
    return text.trim() === '' || digitsPattern.test(text.trim())
  },
  { error: 'wholeNumberInvalid' },
)

/**
 * Datos del vehículo (wireframe 05b). Numbers stay as the typed text and become numbers in `toNewVehicle`.
 * Card fields the AI read are locked in the form; the API checks them against the card again.
 */
export const vehicleFormSchema = z.object({
  plate: z.string(),
  vehicleClass: z.string(),
  service: z.enum(['Private', 'Public']).nullable(),
  brand: z.string(),
  line: z.string(),
  year: optionalWholeNumber,
  displacementCc: optionalWholeNumber,
  fuel: z.enum(['Gasoline', 'Diesel', 'NaturalGas', 'Electric', 'Hybrid', 'GasolineNaturalGas']).nullable(),
  type: z
    .string()
    .nullable()
    .refine(
      (type) => {
        return type !== null
      },
      { error: 'typeRequired' },
    ),
  municipalityId: z
    .string()
    .nullable()
    .refine(
      (municipalityId) => {
        return municipalityId !== null
      },
      { error: 'municipalityRequired' },
    ),
  municipalityName: z.string(),
  km: z
    .string()
    .refine(
      (text) => {
        return digitsPattern.test(text.trim())
      },
      { error: 'kmRequired' },
    )
    .refine(
      (text) => {
        return Number(text.trim()) <= limits.odometerMaxKm
      },
      { error: 'kmTooHigh' },
    ),
  modality: z
    .string()
    .nullable()
    .refine(
      (modality) => {
        return modality !== null
      },
      { error: 'modalityRequired' },
    ),
  /** Comma separated, as the user types them ("Uber, DiDi"). */
  platforms: z.string(),
  company: z.string(),
  internalNumber: z.string(),
  operationCardNumber: z.string(),
  route: z.string(),
  /** Comma separated. */
  clients: z.string(),
  purchaseDate: z.string(),
  purchasePrice: optionalWholeNumber,
  taxAppraisal: optionalWholeNumber,
  axles: optionalWholeNumber,
})

/** The form as typed; `CheckedVehicleFormValues` once the schema passed (type, city and modality chosen). */
export type VehicleFormValues = z.input<typeof vehicleFormSchema>
export type CheckedVehicleFormValues = z.output<typeof vehicleFormSchema>
