import { useQuery } from '@tanstack/react-query'
import { getVehicleSummary } from '../../apis/vehicleDetailApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** This month's figures, pending items and "Tenerlo y usarlo" of one vehicle. */
export function useVehicleSummary(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.summary(vehicleId),
    queryFn: ({ signal }) => {
      return getVehicleSummary(vehicleId, signal)
    },
  })
}
