import { httpClient } from '@/shared/api/httpClient'
import type { UpcomingKindFilter, UpcomingList, UpcomingStatusFilter } from '@/shared/models/upcomingList'

/** What is overdue, due soon or up to date across every vehicle and person, most urgent first. */
export async function getUpcoming(
  statuses: UpcomingStatusFilter[],
  kinds: UpcomingKindFilter[],
  signal?: AbortSignal,
): Promise<UpcomingList> {
  const params: Record<string, string> = { status: statuses.join(',') }
  if (kinds.length > 0) {
    params.kind = kinds.join(',')
  }
  const upcomingList = await httpClient.get<UpcomingList>('/upcoming', { params, signal })
  return upcomingList
}
