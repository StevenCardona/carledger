import { z } from 'zod'
import { amountField, movementDateField, optionalKmField } from './movementFields'

/** "Registrar ingreso": amount and what it was; a rental also says from when to when. */
export const incomeSchema = z
  .object({
    amount: amountField,
    type: z.enum(['Takings', 'TripOrFreight', 'Rental', 'Other']),
    date: movementDateField,
    rentedFrom: z.string(),
    rentedTo: z.string(),
    personId: z.string(),
    km: optionalKmField,
    note: z.string().max(500, { error: 'textTooLong' }),
  })
  .refine(
    (values) => {
      return values.rentedFrom === '' || values.rentedTo === '' || values.rentedTo >= values.rentedFrom
    },
    { path: ['rentedTo'], error: 'rentalDatesInvalid' },
  )

export type IncomeValues = z.infer<typeof incomeSchema>
