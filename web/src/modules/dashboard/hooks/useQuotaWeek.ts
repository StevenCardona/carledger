import { useQuery } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { getQuotaWeek } from '../apis/dashboardApi'

/** "Entregas de esta semana". */
export function useQuotaWeek() {
  return useQuery({
    queryKey: dashboardQueryKeys.quotaWeek,
    queryFn: ({ signal }) => {
      return getQuotaWeek(signal)
    },
  })
}
