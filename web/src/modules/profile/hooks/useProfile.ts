import { useQuery } from '@tanstack/react-query'
import { getProfile } from '../apis/profileApi'
import { profileQueryKeys } from '@/shared/hooks/profileQueryKeys'

/** The signed-in user's profile (`GET /api/profile`). */
export function useProfile() {
  return useQuery({
    queryKey: profileQueryKeys.profile,
    queryFn: ({ signal }) => {
      return getProfile(signal)
    },
  })
}
