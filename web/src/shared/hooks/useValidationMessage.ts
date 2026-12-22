import { useTranslations } from 'next-intl'
import { limits } from '@/shared/constants/limits'
import { formatKm } from '@/shared/utils/formatKm'
import messages from '../../../messages/es.json'

type ValidationKey = keyof typeof messages.validation

function isValidationKey(key: string): key is ValidationKey {
  return key in messages.validation
}

/** Translates the `validation` key a zod schema put in a field error; undefined when the field has no error. */
export function useValidationMessage(): (key: string | undefined) => string | undefined {
  const t = useTranslations('validation')

  return (key: string | undefined) => {
    if (key === undefined) {
      return undefined
    }
    if (!isValidationKey(key)) {
      return key
    }
    return t(key, {
      max: limits.fullNameMaxLength,
      maxKm: formatKm(limits.odometerMaxKm),
      maxReason: limits.odometerReasonMaxLength,
    })
  }
}
