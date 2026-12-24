import { useQuery } from '@tanstack/react-query'
import { getObligations } from '../../apis/legalApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useObligations(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.obligations(vehicleId),
    queryFn: ({ signal }) => {
      return getObligations(vehicleId, signal)
    },
  })
}
