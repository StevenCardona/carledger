import { useMutation, useQueryClient } from '@tanstack/react-query'
import { updatePlanItem } from '../../apis/maintenanceApi'
import type { PlanItemChange } from '../../models/maintenance'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

interface PlanItemRequest {
  maintenanceTypeId: string
  change: PlanItemChange
}

export function useUpdatePlanItem(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: PlanItemRequest) => {
      return updatePlanItem(vehicleId, request.maintenanceTypeId, request.change)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
