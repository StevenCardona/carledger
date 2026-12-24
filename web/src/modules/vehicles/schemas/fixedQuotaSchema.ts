import { z } from 'zod'
import { amountField } from './movementFields'

const digitsPattern = /^\d+$/

/** "Nueva cuota fija" (wireframe 11): who, how much and how often; the rest is folded. */
export const fixedQuotaSchema = z
  .object({
    direction: z.enum(['Incoming', 'Outgoing']),
    personId: z.string(),
    counterpartyName: z.string().max(150, { error: 'textTooLong' }),
    expenseConceptId: z.string(),
    amount: amountField,
    frequency: z.enum(['Daily', 'Weekly', 'Biweekly', 'Monthly']),
    applicableDays: z.array(z.string()),
    startDate: z.string(),
    endDate: z.string(),
    totalQuotas: z.string().refine(
      (totalQuotas) => {
        return (
          totalQuotas === '' ||
          (digitsPattern.test(totalQuotas) && Number(totalQuotas) >= 1 && Number(totalQuotas) <= 1000)
        )
      },
      { error: 'totalQuotasInvalid' },
    ),
  })
  .refine(
    (values) => {
      return values.direction === 'Outgoing' || values.personId !== ''
    },
    { path: ['personId'], error: 'quotaPersonRequired' },
  )
  .refine(
    (values) => {
      return values.direction === 'Incoming' || values.personId !== '' || values.counterpartyName.trim() !== ''
    },
    { path: ['counterpartyName'], error: 'counterpartyRequired' },
  )
  .refine(
    (values) => {
      return values.direction === 'Incoming' || values.expenseConceptId !== ''
    },
    { path: ['expenseConceptId'], error: 'conceptRequired' },
  )
  .refine(
    (values) => {
      return values.frequency !== 'Daily' || values.applicableDays.length > 0
    },
    { path: ['applicableDays'], error: 'daysRequired' },
  )
  .refine(
    (values) => {
      return values.endDate === '' || values.startDate === '' || values.endDate >= values.startDate
    },
    { path: ['endDate'], error: 'endBeforeStart' },
  )

export type FixedQuotaValues = z.infer<typeof fixedQuotaSchema>
