import { useQuery } from '@tanstack/react-query'
import { getTodayRestriction } from '../../apis/legalApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** Today's pico y placa for the vehicle. */
export function useTodayRestriction(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.restriction(vehicleId),
    queryFn: ({ signal }) => {
      return getTodayRestriction(vehicleId, signal)
    },
  })
}
