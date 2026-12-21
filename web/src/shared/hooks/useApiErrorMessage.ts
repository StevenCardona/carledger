import { useTranslations } from 'next-intl'
import { ApiError } from '@/shared/api/ApiError'

/**
 * Turns any request error into a message for the user: the API's Spanish `detail` when there is one,
 * the connection text when the server could not be reached, the wait text on 429, a friendly default otherwise.
 */
export function useApiErrorMessage(): (error: unknown) => string {
  const t = useTranslations('errors')

  return (error: unknown) => {
    if (!(error instanceof ApiError)) {
      return t('unexpected')
    }
    if (error.status === 0) {
      return t('unreachable')
    }
    if (error.status === 429) {
      return t('rateLimited', { seconds: error.retryAfterSeconds ?? 60 })
    }
    if (error.detail !== undefined) {
      return error.detail
    }
    return t('unexpected')
  }
}
