import { useQuery } from '@tanstack/react-query'
import { getExpenseConcepts } from '../../apis/movementApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useExpenseConcepts() {
  return useQuery({
    queryKey: vehicleQueryKeys.expenseConcepts,
    queryFn: ({ signal }) => {
      return getExpenseConcepts(signal)
    },
    staleTime: Infinity,
  })
}
