import type { UpcomingStatusFilter } from '@/shared/models/upcomingList'

/** The colour of each status of Pendientes, the same in the filter and in the list. */
export const upcomingStatusColours: Record<UpcomingStatusFilter, { dot: string; text: string; badge: string }> = {
  overdue: { dot: 'bg-destructive', text: 'text-destructive-text', badge: 'bg-destructive-soft text-destructive-text' },
  soon: { dot: 'bg-warning', text: 'text-warning-text', badge: 'bg-warning-soft text-warning-text' },
  ok: { dot: 'bg-success', text: 'text-success-text', badge: 'bg-success-soft text-success-text' },
}
