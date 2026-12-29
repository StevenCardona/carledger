import type { UpcomingItem } from '@/shared/models/monthFigures'
import type { UpcomingKindCounts, UpcomingKindFilter, UpcomingStatusFilter } from '@/shared/models/upcomingList'

/** The type chips of Pendientes (D-42). */
export type UpcomingKindChip = 'all' | 'documents' | 'maintenance' | 'drivers' | 'money'

export const upcomingKindChips: UpcomingKindChip[] = ['all', 'documents', 'maintenance', 'drivers', 'money']

/** Most urgent first, as the API orders the items. */
export const upcomingStatusOrder: UpcomingStatusFilter[] = ['overdue', 'soon', 'ok']

const itemStatusByFilter: Record<UpcomingStatusFilter, UpcomingItem['status']> = {
  overdue: 'Overdue',
  soon: 'DueSoon',
  ok: 'UpToDate',
}

export interface UpcomingStatusGroup {
  status: UpcomingStatusFilter
  items: UpcomingItem[]
}

const chipKinds: Record<UpcomingKindChip, UpcomingKindFilter[]> = {
  all: [],
  documents: ['obligation', 'usefulLife'],
  maintenance: ['maintenance'],
  drivers: ['licence'],
  money: ['quota'],
}

/** The `kind` filter of a chip; "Todos" sends none. */
export function readUpcomingKinds(chip: UpcomingKindChip): UpcomingKindFilter[] {
  return chipKinds[chip]
}

/** How many items a chip has with the current status filter. */
export function countUpcomingKind(chip: UpcomingKindChip, byKind: UpcomingKindCounts): number {
  if (chip === 'all') {
    return byKind.obligation + byKind.usefulLife + byKind.maintenance + byKind.licence + byKind.quota
  }
  return chipKinds[chip].reduce((sum, kind) => {
    return sum + byKind[kind]
  }, 0)
}

/** The items under each status, most urgent first; a status without items is left out. */
export function groupUpcomingByStatus(items: UpcomingItem[]): UpcomingStatusGroup[] {
  const groups = upcomingStatusOrder.map((status) => {
    const statusItems = items.filter((item) => {
      return item.status === itemStatusByFilter[status]
    })
    return { status, items: statusItems }
  })
  return groups.filter((group) => {
    return group.items.length > 0
  })
}

/** Turns a status on or off, in a stable order; the last one on stays on. */
export function toggleUpcomingStatus(
  statuses: UpcomingStatusFilter[],
  status: UpcomingStatusFilter,
): UpcomingStatusFilter[] {
  const isOn = statuses.includes(status)
  if (isOn && statuses.length === 1) {
    return statuses
  }
  return upcomingStatusOrder.filter((orderedStatus) => {
    if (orderedStatus === status) {
      return !isOn
    }
    return statuses.includes(orderedStatus)
  })
}
