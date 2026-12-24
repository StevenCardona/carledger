import { useQuery } from '@tanstack/react-query'
import { getMaintenanceTypes } from '../../apis/maintenanceApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useMaintenanceTypes() {
  return useQuery({
    queryKey: vehicleQueryKeys.maintenanceTypes,
    queryFn: ({ signal }) => {
      return getMaintenanceTypes(signal)
    },
    staleTime: Infinity,
  })
}
