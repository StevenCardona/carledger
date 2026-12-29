import type { BadgeTone } from '@/shared/components/Badge'
import type { UpcomingStatusFilter } from '@/shared/models/upcomingList'

/** The colour of each status of Pendientes, the same in the filter and in the list. */
export const upcomingStatusColours: Record<UpcomingStatusFilter, { dot: string; text: string; badge: BadgeTone }> = {
  overdue: { dot: 'bg-destructive', text: 'text-destructive-text', badge: 'destructive' },
  soon: { dot: 'bg-warning', text: 'text-warning-text', badge: 'warning' },
  ok: { dot: 'bg-success', text: 'text-success-text', badge: 'success' },
}
