import { useQuery } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { getForecast } from '../apis/dashboardApi'

/** "Vas a necesitar": what to pay in the next 30 days. */
export function useForecast() {
  return useQuery({
    queryKey: dashboardQueryKeys.forecast,
    queryFn: ({ signal }) => {
      return getForecast(signal)
    },
  })
}
