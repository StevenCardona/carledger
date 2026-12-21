import { useMutation, useQueryClient } from '@tanstack/react-query'
import { updateProfile } from '../apis/profileApi'
import type { ProfileUpdate } from '../models/profileUpdate'
import { profileQueryKeys } from '@/shared/hooks/profileQueryKeys'

/** Saves name and alert lead days; the cached profile takes the API's answer, so the page updates without reloading. */
export function useSaveProfile() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (profileUpdate: ProfileUpdate) => {
      return updateProfile(profileUpdate)
    },
    onSuccess: (profile) => {
      queryClient.setQueryData(profileQueryKeys.profile, profile)
    },
  })
}
