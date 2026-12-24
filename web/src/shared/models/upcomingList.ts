import type { UpcomingItem } from './monthFigures'

/** `status` of `GET /api/upcoming`: Vencido, Por vencer and Al día. */
export type UpcomingStatusFilter = 'overdue' | 'soon' | 'ok'

/** `kind` of `GET /api/upcoming`; an empty list means every kind. */
export type UpcomingKindFilter = 'obligation' | 'usefulLife' | 'maintenance' | 'licence' | 'quota'

/** `GET /api/upcoming` (api-reference, BC-12): the items, their counts and the menu badge. */
export interface UpcomingList {
  items: UpcomingItem[]
  byStatus: UpcomingStatusCounts
  byKind: UpcomingKindCounts
  /** Vencido + Por vencer of everything: the number next to "Pendientes" in the menu. */
  badge: number
}

/** Counted with the kind filter. */
export interface UpcomingStatusCounts {
  overdue: number
  dueSoon: number
  upToDate: number
}

/** Counted with the status filter. */
export interface UpcomingKindCounts {
  obligation: number
  maintenance: number
  licence: number
  usefulLife: number
  quota: number
}
