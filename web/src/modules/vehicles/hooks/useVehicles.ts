import { useInfiniteQuery } from '@tanstack/react-query'
import { getVehicles } from '../apis/vehicleApi'
import { vehicleListPageSize } from '../constants/vehicleListPageSize'
import { vehicleQueryKeys } from './vehicleQueryKeys'

/** The user's vehicles of one type (null: all), a page at a time ("Ver más"). */
export function useVehicles(type: string | null) {
  return useInfiniteQuery({
    queryKey: vehicleQueryKeys.list(type),
    queryFn: ({ pageParam, signal }) => {
      return getVehicles({ type, page: pageParam, pageSize: vehicleListPageSize }, signal)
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
