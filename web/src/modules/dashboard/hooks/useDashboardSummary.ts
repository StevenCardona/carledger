import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { getDashboardSummary } from '../apis/dashboardApi'

/** The month of every vehicle; while another month loads, the previous one stays on screen. */
export function useDashboardSummary(month: string) {
  return useQuery({
    queryKey: dashboardQueryKeys.summary(month),
    queryFn: ({ signal }) => {
      return getDashboardSummary(month, signal)
    },
    placeholderData: keepPreviousData,
  })
}
