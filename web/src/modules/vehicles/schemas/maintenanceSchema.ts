import { z } from 'zod'
import { amountField, movementDateField, optionalKmField } from './movementFields'

const digitsPattern = /^\d+$/
const hoursPattern = /^\d+([.,]\d)?$/

const optionalPesos = z.string().refine(
  (amount) => {
    return amount === '' || digitsPattern.test(amount)
  },
  { error: 'wholeNumberInvalid' },
)

/** "Registrar mantenimiento": what was done, total and km; workshop, costs, time and receipt are folded. */
export function createMaintenanceSchema(typeIdsNeedingDescription: string[]) {
  return z
    .object({
      typeIds: z
        .array(z.string())
        .min(1, { error: 'maintenanceTypeRequired' })
        .max(10, { error: 'maintenanceTooMany' }),
      otherDescription: z.string().max(200, { error: 'textTooLong' }),
      totalCost: amountField,
      km: optionalKmField,
      date: movementDateField,
      workshopName: z.string().max(150, { error: 'textTooLong' }),
      partsCost: optionalPesos,
      laborCost: optionalPesos,
      durationHours: z.string().refine(
        (hours) => {
          return hours === '' || hoursPattern.test(hours)
        },
        { error: 'hoursInvalid' },
      ),
      isCorrective: z.boolean(),
      note: z.string().max(500, { error: 'textTooLong' }),
    })
    .refine(
      (values) => {
        const needsDescription = values.typeIds.some((typeId) => {
          return typeIdsNeedingDescription.includes(typeId)
        })
        return !needsDescription || values.otherDescription.trim() !== ''
      },
      { path: ['otherDescription'], error: 'descriptionRequired' },
    )
}

export type MaintenanceValues = z.infer<ReturnType<typeof createMaintenanceSchema>>
