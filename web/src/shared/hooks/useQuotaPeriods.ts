import { useQuery } from '@tanstack/react-query'
import { getQuotaPeriods } from '@/shared/api/fixedQuotaApi'
import { quotaQueryKeys } from './quotaQueryKeys'

/** The quotas due since `from` and what happened with them. */
export function useQuotaPeriods(quotaId: string, from: string) {
  return useQuery({
    queryKey: quotaQueryKeys.periods(quotaId, from),
    queryFn: ({ signal }) => {
      return getQuotaPeriods(quotaId, from, signal)
    },
  })
}
