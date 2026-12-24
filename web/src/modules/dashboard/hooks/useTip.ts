import { useQuery } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { getTip } from '../apis/tipApi'

/** The one tip to show, or null. */
export function useTip() {
  return useQuery({
    queryKey: dashboardQueryKeys.tip,
    queryFn: ({ signal }) => {
      return getTip(signal)
    },
  })
}
