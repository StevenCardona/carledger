import type { HistoryItem } from '../models/vehicleHistory'

export interface MaintenanceFacts {
  spentThisYear: number
  /** The workshop with most visits among the records; null without workshops. */
  trustedWorkshop: { name: string; visits: number } | null
}

/** "Datos clave" of the Mantenimiento tab, from the maintenance history items. */
export function summarizeMaintenance(items: HistoryItem[], year: number): MaintenanceFacts {
  const yearPrefix = `${year}-`
  const spentThisYear = items
    .filter((item) => {
      return item.date.startsWith(yearPrefix)
    })
    .reduce((total, item) => {
      return total + item.amount
    }, 0)
  const visits = new Map<string, number>()
  for (const item of items) {
    const workshopName = item.maintenance?.workshopName
    if (workshopName !== null && workshopName !== undefined) {
      visits.set(workshopName, (visits.get(workshopName) ?? 0) + 1)
    }
  }
  let trustedWorkshop: MaintenanceFacts['trustedWorkshop'] = null
  for (const [name, count] of visits) {
    if (trustedWorkshop === null || count > trustedWorkshop.visits) {
      trustedWorkshop = { name, visits: count }
    }
  }
  return { spentThisYear, trustedWorkshop }
}
