import { useMutation, useQueryClient } from '@tanstack/react-query'
import { replaceRegistrationCard } from '../../apis/vehicleDetailApi'
import type { RegistrationCardReplacement } from '../../models/vehicleDetail'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

interface CardReplacementRequest {
  vehicleId: string
  replacement: RegistrationCardReplacement
}

/** Saves a new registration card; the vehicle, its card history and the list are loaded again. */
export function useReplaceRegistrationCard() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CardReplacementRequest) => {
      return replaceRegistrationCard(request.vehicleId, request.replacement)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
