import { useQuery } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { getPerson } from '../apis/personApi'

export function usePerson(personId: string) {
  return useQuery({
    queryKey: peopleQueryKeys.detail(personId),
    queryFn: ({ signal }) => {
      return getPerson(personId, signal)
    },
  })
}
