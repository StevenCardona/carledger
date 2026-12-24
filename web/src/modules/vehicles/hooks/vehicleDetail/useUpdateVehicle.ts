import { useMutation, useQueryClient } from '@tanstack/react-query'
import { changeModality, updateVehicle } from '../../apis/vehicleDetailApi'
import type { ModalityChange, VehicleChanges } from '../../models/vehicleDetail'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

interface VehicleUpdate {
  changes: VehicleChanges
  /** Null when what the vehicle does stays the same. */
  modalityChange: ModalityChange | null
}

/** "Editar datos": purchase and appraisal, and what it does when it changed. */
export function useUpdateVehicle(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: async (update: VehicleUpdate) => {
      if (update.modalityChange !== null) {
        await changeModality(vehicleId, update.modalityChange)
      }
      const vehicle = await updateVehicle(vehicleId, update.changes)
      return vehicle
    },
    onSettled: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
