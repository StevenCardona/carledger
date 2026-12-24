import { useQuery } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { getPersonSummary } from '../apis/personSummaryApi'

export function usePersonSummary(personId: string) {
  return useQuery({
    queryKey: peopleQueryKeys.summary(personId),
    queryFn: ({ signal }) => {
      return getPersonSummary(personId, signal)
    },
  })
}
