import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getUpcoming } from '@/shared/api/upcomingApi'
import type { UpcomingKindFilter, UpcomingStatusFilter } from '@/shared/models/upcomingList'
import { upcomingQueryKeys } from './upcomingQueryKeys'

/** Default filters of Pendientes (D-32): Vencido and Por vencer, every kind. */
export const defaultUpcomingStatuses: UpcomingStatusFilter[] = ['overdue', 'soon']

/** Pendientes with these filters; while a new filter loads, the previous list stays on screen. */
export function useUpcoming(statuses: UpcomingStatusFilter[], kinds: UpcomingKindFilter[]) {
  return useQuery({
    queryKey: upcomingQueryKeys.list(statuses, kinds),
    queryFn: ({ signal }) => {
      return getUpcoming(statuses, kinds, signal)
    },
    placeholderData: keepPreviousData,
  })
}

/** The menu badge: Vencido + Por vencer of everything (0 while it loads). */
export function useUpcomingBadge(): number {
  const upcomingQuery = useUpcoming(defaultUpcomingStatuses, [])
  return upcomingQuery.data?.badge ?? 0
}
