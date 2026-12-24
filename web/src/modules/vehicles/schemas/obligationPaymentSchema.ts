import { z } from 'zod'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'

const digitsPattern = /^\d+$/

/**
 * "Registrar pago": amount and date, and until when it is valid. The validity is required only when the rule
 * has no period (`periodMonths` null); otherwise the API works it out.
 */
export function createObligationPaymentSchema(needsValidUntil: boolean) {
  return z
    .object({
      amount: z.string().refine(
        (amount) => {
          return digitsPattern.test(amount) && Number(amount) > 0
        },
        { error: 'amountRequired' },
      ),
      paidOn: z.string().refine(
        (paidOn) => {
          const today = toBusinessDate(new Date().toISOString())
          return paidOn !== '' && paidOn <= today
        },
        { error: 'paidOnInvalid' },
      ),
      validUntil: z.string(),
    })
    .refine(
      (values) => {
        return !needsValidUntil || values.validUntil !== ''
      },
      { path: ['validUntil'], error: 'validUntilRequired' },
    )
    .refine(
      (values) => {
        return values.validUntil === '' || values.validUntil > values.paidOn
      },
      { path: ['validUntil'], error: 'validUntilBeforePaidOn' },
    )
}

export type ObligationPaymentValues = z.infer<ReturnType<typeof createObligationPaymentSchema>>
