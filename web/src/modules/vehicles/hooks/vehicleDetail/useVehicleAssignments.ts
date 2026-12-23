import { useQuery } from '@tanstack/react-query'
import { getVehicleAssignments } from '../../apis/assignmentApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useVehicleAssignments(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.assignments(vehicleId),
    queryFn: ({ signal }) => {
      return getVehicleAssignments(vehicleId, signal)
    },
  })
}
