import { useQuery } from '@tanstack/react-query'
import { getVehiclePhoto } from '../apis/vehicleApi'
import { vehicleQueryKeys } from './vehicleQueryKeys'

/** A vehicle photo as a picture (loaded with the token); nothing is asked when there is no photo. */
export function useVehiclePhoto(vehicleId: string, photoId: string | null) {
  return useQuery({
    queryKey: vehicleQueryKeys.photo(vehicleId, photoId ?? ''),
    queryFn: ({ signal }) => {
      return getVehiclePhoto(vehicleId, photoId ?? '', signal)
    },
    enabled: photoId !== null,
    staleTime: Infinity,
  })
}
