import { z } from 'zod'
import { parseQuantity } from '../utils/parseQuantity'
import { amountField, movementDateField } from './movementFields'

const digitsPattern = /^\d+$/

/** "Registrar tanqueo": amount, quantity and km; the rest is folded. */
export const fuelLogSchema = z.object({
  amount: amountField,
  quantity: z.string().refine(
    (quantity) => {
      return parseQuantity(quantity) !== null
    },
    { error: 'quantityRequired' },
  ),
  unit: z.enum(['Gallon', 'CubicMeter', 'KilowattHour']),
  km: z.string().refine(
    (km) => {
      return digitsPattern.test(km)
    },
    { error: 'kmRequired' },
  ),
  isFullTank: z.boolean(),
  date: movementDateField,
  station: z.string().max(120, { error: 'textTooLong' }),
  personId: z.string(),
})

export type FuelLogValues = z.infer<typeof fuelLogSchema>
