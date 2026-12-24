import type { UpcomingKindCounts, UpcomingKindFilter, UpcomingStatusFilter } from '@/shared/models/upcomingList'

/** The type chips of Pendientes (wireframe 08). */
export type UpcomingKindChip = 'all' | 'documents' | 'maintenance' | 'drivers' | 'money'

export const upcomingKindChips: UpcomingKindChip[] = ['all', 'documents', 'maintenance', 'drivers', 'money']

const statusOrder: UpcomingStatusFilter[] = ['overdue', 'soon', 'ok']

const chipKinds: Record<UpcomingKindChip, UpcomingKindFilter[]> = {
  all: [],
  documents: ['obligation', 'usefulLife'],
  maintenance: ['maintenance'],
  drivers: ['licence'],
  money: ['quota'],
}

/** The `kind` filter of a chip; "Todos los tipos" sends none. */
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

/** Turns a status tile on or off, in a stable order; the last one on stays on. */
export function toggleUpcomingStatus(
  statuses: UpcomingStatusFilter[],
  status: UpcomingStatusFilter,
): UpcomingStatusFilter[] {
  const isOn = statuses.includes(status)
  if (isOn && statuses.length === 1) {
    return statuses
  }
  return statusOrder.filter((orderedStatus) => {
    if (orderedStatus === status) {
      return !isOn
    }
    return statuses.includes(orderedStatus)
  })
}
