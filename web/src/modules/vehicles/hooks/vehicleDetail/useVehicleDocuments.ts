import { useQuery } from '@tanstack/react-query'
import { getVehicleDocuments } from '../../apis/vehicleDetailApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** Every confirmed registration card of the vehicle, newest first. */
export function useVehicleDocuments(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.documents(vehicleId),
    queryFn: ({ signal }) => {
      return getVehicleDocuments(vehicleId, signal)
    },
  })
}
