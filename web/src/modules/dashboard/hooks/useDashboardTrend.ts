import { useQuery } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { getDashboardTrend } from '../apis/dashboardApi'

const trendMonthCount = 6

/** "Lo que entra y lo que sale" of every vehicle, the last six months. */
export function useDashboardTrend() {
  return useQuery({
    queryKey: dashboardQueryKeys.trend,
    queryFn: ({ signal }) => {
      return getDashboardTrend(trendMonthCount, signal)
    },
  })
}
