import { useQuery } from '@tanstack/react-query'
import { getProfile } from '@/shared/api/profileApi'
import { profileQueryKeys } from './profileQueryKeys'

/** The signed-in user's profile (`GET /api/profile`). */
export function useProfile() {
  return useQuery({
    queryKey: profileQueryKeys.profile,
    queryFn: ({ signal }) => {
      return getProfile(signal)
    },
  })
}
