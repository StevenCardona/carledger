import { z } from 'zod'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'

const digitsPattern = /^\d+$/

/** Whole pesos above 0. */
export const amountField = z.string().refine(
  (amount) => {
    return digitsPattern.test(amount) && Number(amount) > 0
  },
  { error: 'amountRequired' },
)

/** A date that is not in the future (empty = today). */
export const movementDateField = z.string().refine(
  (date) => {
    const today = toBusinessDate(new Date().toISOString())
    return date === '' || date <= today
  },
  { error: 'futureDate' },
)

/** Optional km: empty or digits. */
export const optionalKmField = z.string().refine(
  (km) => {
    return km === '' || digitsPattern.test(km)
  },
  { error: 'kmInvalid' },
)
