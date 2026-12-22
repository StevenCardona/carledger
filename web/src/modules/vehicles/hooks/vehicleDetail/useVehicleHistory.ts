import { useInfiniteQuery } from '@tanstack/react-query'
import { getVehicleHistory } from '../../apis/vehicleDetailApi'
import type { HistoryFilter } from '../../models/vehicleHistory'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** The vehicle's movements of one type, newest first, a page at a time ("Ver más"). */
export function useVehicleHistory(vehicleId: string, filter: HistoryFilter, pageSize: number) {
  return useInfiniteQuery({
    queryKey: [...vehicleQueryKeys.history(vehicleId, filter), pageSize],
    queryFn: ({ pageParam, signal }) => {
      return getVehicleHistory(vehicleId, { type: filter, page: pageParam, pageSize }, signal)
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
