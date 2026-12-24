import { useQuery } from '@tanstack/react-query'
import { getVehicleCatalog } from '../apis/catalogApi'
import { vehicleQueryKeys } from './vehicleQueryKeys'

/** Vehicle types and modalities; they only change with a new API version, so they are kept for the session. */
export function useVehicleCatalog() {
  return useQuery({
    queryKey: vehicleQueryKeys.catalog,
    queryFn: ({ signal }) => {
      return getVehicleCatalog(signal)
    },
    staleTime: Infinity,
  })
}
