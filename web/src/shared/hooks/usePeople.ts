import { useInfiniteQuery } from '@tanstack/react-query'
import { getPeople } from '@/shared/api/peopleApi'
import type { PersonStatus } from '@/shared/models/personListItem'
import { peopleQueryKeys } from './peopleQueryKeys'

const peoplePageSize = 50

/** The account's people of one status, a page at a time ("Ver más"). */
export function usePeople(status: PersonStatus) {
  return useInfiniteQuery({
    queryKey: peopleQueryKeys.list(status),
    queryFn: ({ pageParam, signal }) => {
      return getPeople({ status, page: pageParam, pageSize: peoplePageSize }, signal)
    },
    initialPageParam: 1,
    getNextPageParam: (lastPage) => {
      const loadedCount = lastPage.page * lastPage.pageSize
      if (loadedCount >= lastPage.total) {
        return undefined
      }
      return lastPage.page + 1
    },
  })
}
