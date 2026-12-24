import type { MaintenancePlanItem } from '../models/maintenance'

/** How much of the interval is used (0–100), for the bar; null when it cannot be known. */
export function readPlanProgress(item: MaintenancePlanItem): number | null {
  if (item.intervalKm === null || item.remainingKm === null || item.intervalKm <= 0) {
    return null
  }
  const used = item.intervalKm - item.remainingKm
  const percent = Math.round((used / item.intervalKm) * 100)
  return Math.min(100, Math.max(0, percent))
}
