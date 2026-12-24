import type { UpcomingKindFilter, UpcomingStatusFilter } from '@/shared/models/upcomingList'

/** React Query keys of Pendientes; every saved change refreshes them (ApiProvider). */
export const upcomingQueryKeys = {
  all: ['upcoming'] as const,
  list: (statuses: UpcomingStatusFilter[], kinds: UpcomingKindFilter[]) => {
    return ['upcoming', statuses.join(','), kinds.join(',')] as const
  },
}
