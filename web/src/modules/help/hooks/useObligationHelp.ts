import { useQuery } from '@tanstack/react-query'
import { getObligationHelp } from '../apis/helpApi'

/** The rules only change with a deploy, so they are read once. */
export function useObligationHelp() {
  return useQuery({
    queryKey: ['catalog', 'obligation-help'],
    queryFn: ({ signal }) => {
      return getObligationHelp(signal)
    },
    staleTime: Infinity,
  })
}
