import { useMutation, useQueryClient } from '@tanstack/react-query'
import { confirmIdCard } from '@/shared/api/idCardApi'
import type { IdCardConfirmation } from '@/shared/models/idCard'
import { profileQueryKeys } from '@/shared/hooks/profileQueryKeys'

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
