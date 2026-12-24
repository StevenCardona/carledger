import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createMaintenance, uploadMaintenanceReceipt } from '../../apis/maintenanceApi'
import type { NewMaintenance } from '../../models/maintenance'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

interface MaintenanceRequest {
  maintenance: NewMaintenance
  receipt: File | null
}

/** "Guardar mantenimiento": the record, then the receipt if there is one; a failed receipt never loses the record. */
export function useRecordMaintenance(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: async (request: MaintenanceRequest): Promise<{ receiptFailed: boolean }> => {
      const recordId = await createMaintenance(vehicleId, request.maintenance)
      if (request.receipt === null) {
        return { receiptFailed: false }
      }
      try {
        await uploadMaintenanceReceipt(vehicleId, recordId, request.receipt)
        return { receiptFailed: false }
      } catch {
        return { receiptFailed: true }
      }
    },
    onSettled: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
