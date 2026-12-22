import { z } from 'zod'
import { limits } from '@/shared/constants/limits'

const digitsPattern = /^\d+$/

/** "¿Cuántos km tiene hoy?": a lower km than the last one is saved only as a correction with its reason. */
export const odometerSchema = z
  .object({
    km: z
      .string()
      .refine(
        (km) => {
          return digitsPattern.test(km.trim())
        },
        { error: 'kmRequired' },
      )
      .refine(
        (km) => {
          return Number(km) <= limits.odometerMaxKm
        },
        { error: 'kmTooHigh' },
      ),
    isCorrection: z.boolean(),
    reason: z.string().max(limits.odometerReasonMaxLength, { error: 'reasonTooLong' }),
  })
  .refine(
    (values) => {
      return !values.isCorrection || values.reason.trim() !== ''
    },
    { path: ['reason'], error: 'reasonRequired' },
  )

export type OdometerValues = z.infer<typeof odometerSchema>
