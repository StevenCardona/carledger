import { useQuery } from '@tanstack/react-query'
import { getVehicleTrend } from '../../apis/vehicleDetailApi'
import { trendMonthCount } from '../../constants/trendMonthCount'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** "Lo que entra y lo que sale" of the last six months. */
export function useVehicleTrend(vehicleId: string) {
  return useQuery({
    queryKey: vehicleQueryKeys.trend(vehicleId),
    queryFn: ({ signal }) => {
      return getVehicleTrend(vehicleId, trendMonthCount, signal)
    },
  })
}
