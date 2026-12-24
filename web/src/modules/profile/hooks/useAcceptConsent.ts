import { useMutation, useQueryClient } from '@tanstack/react-query'
import { acceptConsent } from '../apis/profileApi'
import { consentVersion } from '../constants/consentVersion'
import { profileQueryKeys } from '@/shared/hooks/profileQueryKeys'

/** Accepts the current data policy (`consentVersion`). */
export function useAcceptConsent() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => {
      return acceptConsent(consentVersion)
    },
    onSuccess: (profile) => {
      queryClient.setQueryData(profileQueryKeys.profile, profile)
    },
  })
}
