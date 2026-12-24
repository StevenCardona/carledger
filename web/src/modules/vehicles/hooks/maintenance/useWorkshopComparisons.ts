import { useQuery } from '@tanstack/react-query'
import { getWorkshopComparisons } from '../../apis/maintenanceApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useWorkshopComparisons(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.workshopComparisons(vehicleId),
    queryFn: ({ signal }) => {
      return getWorkshopComparisons(vehicleId, signal)
    },
  })
}
