import { useMutation, useQueryClient } from '@tanstack/react-query'
import { addOdometerReading } from '../../apis/vehicleDetailApi'
import type { NewOdometerReading } from '../../models/odometerReading'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** "Actualizar kilometraje": a new reading, or a correction when the dashboard was changed. */
export function useAddOdometerReading(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (reading: NewOdometerReading) => {
      return addOdometerReading(vehicleId, reading)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
