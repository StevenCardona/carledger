import { useMutation, useQueryClient } from '@tanstack/react-query'
import { confirmIdCard } from '../apis/idCardApi'
import type { IdCardConfirmation } from '../models/idCard'
import { profileQueryKeys } from './profileQueryKeys'

interface IdCardConfirmationRequest {
  documentId: string
  confirmation: IdCardConfirmation
}

/** Confirms the checked cédula; the profile (which may take its name) and the cédula list are read again. */
export function useConfirmIdCard() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: IdCardConfirmationRequest) => {
      return confirmIdCard(request.documentId, request.confirmation)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: profileQueryKeys.profile })
    },
  })
}
