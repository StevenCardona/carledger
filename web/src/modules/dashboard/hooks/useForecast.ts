import { useQuery } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { getForecast } from '../apis/dashboardApi'

/** "Lo que te toca pagar": what to pay in the next 30 days. */
export function useForecast() {
  return useQuery({
    queryKey: dashboardQueryKeys.forecast,
    queryFn: ({ signal }) => {
      return getForecast(signal)
    },
  })
}
