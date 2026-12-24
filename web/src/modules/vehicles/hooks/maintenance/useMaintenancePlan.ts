import { useQuery } from '@tanstack/react-query'
import { getMaintenancePlan } from '../../apis/maintenanceApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useMaintenancePlan(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.maintenancePlan(vehicleId),
    queryFn: ({ signal }) => {
      return getMaintenancePlan(vehicleId, signal)
    },
  })
}
