import { useQuery } from '@tanstack/react-query'
import { getVehicleQuotas } from '../../apis/vehicleQuotaApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useVehicleQuotas(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.quotas(vehicleId),
    queryFn: ({ signal }) => {
      return getVehicleQuotas(vehicleId, signal)
    },
  })
}
