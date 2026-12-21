import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createVehicle } from '../../apis/vehicleApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** Creates the vehicle; Mis vehículos is loaded again afterwards. */
export function useCreateVehicle() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: createVehicle,
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
