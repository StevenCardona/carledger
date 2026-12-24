import { z } from 'zod'
import { amountField, movementDateField, optionalKmField } from './movementFields'

/** "Registrar gasto": concept and amount; "Otro gasto" also needs what it was. */
export function createExpenseSchema(conceptIdsNeedingDescription: string[]) {
  return z
    .object({
      conceptId: z.string().min(1, { error: 'conceptRequired' }),
      amount: amountField,
      date: movementDateField,
      km: optionalKmField,
      provider: z.string().max(120, { error: 'textTooLong' }),
      description: z.string().max(500, { error: 'textTooLong' }),
      personId: z.string(),
    })
    .refine(
      (values) => {
        return !conceptIdsNeedingDescription.includes(values.conceptId) || values.description.trim() !== ''
      },
      { path: ['description'], error: 'descriptionRequired' },
    )
}

export type ExpenseValues = z.infer<ReturnType<typeof createExpenseSchema>>
