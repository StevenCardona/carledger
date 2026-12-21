import { useQuery } from '@tanstack/react-query'
import { getIdCards } from '../apis/idCardApi'
import { profileQueryKeys } from './profileQueryKeys'

/** The user's current cédula and its history (`GET /api/profile/id-card`). */
export function useIdCards() {
  return useQuery({
    queryKey: profileQueryKeys.idCards,
    queryFn: ({ signal }) => {
      return getIdCards(signal)
    },
  })
}
