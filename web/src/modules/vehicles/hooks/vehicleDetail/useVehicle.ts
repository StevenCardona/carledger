import { useQuery } from '@tanstack/react-query'
import { getVehicle } from '../../apis/vehicleDetailApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** One vehicle; nothing is asked while `vehicleId` is null. */
export function useVehicle(vehicleId: string | null) {
  return useQuery({
    queryKey: vehicleQueryKeys.detail(vehicleId ?? ''),
    queryFn: ({ signal }) => {
      return getVehicle(vehicleId ?? '', signal)
    },
    enabled: vehicleId !== null,
  })
}
